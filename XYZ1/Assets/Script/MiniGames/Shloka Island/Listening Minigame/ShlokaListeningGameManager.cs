using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MyThings.Timer;
using MyThings.ExtendableClass;
using System.Collections.Generic;
using IndieStudio.EnglishTracingBook.Game;

public class ShlokaListeningGameManager : Singleton<ShlokaListeningGameManager>
{
    ShlokaListeningLessonItemSO lesson;
    [SerializeField] ShlokaListeningSpawner spawner;

    [Header("UI References")]
    // [SerializeField] TextMeshProUGUI headingText;
    [SerializeField] TextMeshProUGUI dialogueText;
    [SerializeField] Image mascotImage;
    // [SerializeField] Image dialogueBox;
    [SerializeField] Image backgroundImage;

    [Header("Buttons")]
    [SerializeField] Button nextButton;
    [SerializeField] Button backButton;

    List<int> pendingWordIndices = new List<int>();
    int currentWordIndex = -1;
    bool hasPlayedQuestion = false;
    bool isSkipping = false;

    void Start()
    {
        lesson = LessonManager.Instance.CurrentLesson.CurrenItem as ShlokaListeningLessonItemSO;
        if(lesson.BackGroundAudio != null) AudioSources.instance.PlayBackgroundMusic(lesson.BackGroundAudio);
        
        SetUI();
        SetBackground();
        SetupWordOrder();

        nextButton.onClick.AddListener(Skip);
        backButton.onClick.AddListener(Back);
        nextButton.gameObject.SetActive(false);
        
        spawner.SpawnWords(lesson.sentenceWords);
        PlayNextWord();
    }

    // Creates a list of all word indices from the lesson and then shuffle them
    void SetupWordOrder()
    {
        pendingWordIndices.Clear();

        for (int i = 0; i < lesson.sentenceWords.Length; i++)
            pendingWordIndices.Add(i);

        Shuffle(pendingWordIndices);
    }

    // Checks if all words are already completed
    void PlayNextWord()
    {
        if (pendingWordIndices.Count == 0)
        {
            TimerManager.Create(1f, () => SetDialogue(lesson.correctDialogue, lesson.correctAudio)).Start();
            mascotImage.sprite = lesson.mascotCorrect;

            TimerManager.Create(1.5f, () =>
            {
                nextButton.gameObject.SetActive(true);
                TimerManager.Create(3.0f, () =>
                {
                    Skip();
                }).Start();
            }).Start();
            return;
        }

        currentWordIndex = pendingWordIndices[0];
        
        AudioSources.instance.PlayAudioClip(lesson.sentenceWords[currentWordIndex].wordVoice);
        
        mascotImage.sprite = lesson.mascotQuestion;
        
        
        if (!hasPlayedQuestion)
        {
            hasPlayedQuestion = true;
            TimerManager.Create(lesson.dialogueQuestionAudio.length, () => SetDialogue(lesson.questionDialogue, lesson.dialogueQuestionAudio)).Start();
        }
    }

    // Called by a word item when the kid taps it
    public void OnWordTapped(int tappedIndex, ShlokaListeningItem item)
    {
        if (tappedIndex != currentWordIndex)
        {
            SetDialogue(lesson.wrongDialogue, lesson.wrongAudio);
            return;
        }
     
        // correct
        item.ShowCorrect();
        pendingWordIndices.Remove(currentWordIndex);
        SetDialogue(lesson.correctDialogue, lesson.correctAudio);
        PlayNextWord();

    }

    void SetBackground()
    {
        backgroundImage.sprite = lesson.background;
        var rt = backgroundImage.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    void SetUI()
    {
        // headingText.text = lesson.headingText;
        // dialogueBox.sprite = lesson.dialogueBoxBackground;
        SetDialogue(lesson.questionDialogue, lesson.dialogueQuestionAudio);
        mascotImage.sprite = lesson.mascotQuestion;
        if(lesson.headingFont != null) dialogueText.font = lesson.headingFont;
    }

    // Randomizes the order of indices in the list and ensures each word is played once
    void Shuffle(List<int> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int random = Random.Range(i, list.Count);
            int temp = list[random];
            list[random] = list[i];
            list[i] = temp;
        }
    }

    void SetDialogue(string text, AudioClip voice)
    {
        dialogueText.text = text;

        if (voice != null)
        {
            AudioSources.instance.PlayAudioClip(voice);
        }
    }


    void Skip()
    {
        if (isSkipping) return; // Exit if we are already in the process of skipping
        isSkipping = true;

        nextButton.interactable = false;
        TimerManager.Create(1.5f, () =>
            {
                LessonManager.Instance.CurrentLesson.LoadNextItem();
            }).Start();
    }

    void Back()
    {
        backButton.interactable = false;
        if (AudioSources.instance != null)
            AudioSources.instance.VoiceSource.Stop();
        TimerManager.Create(1.5f, () =>
            {
                LessonManager.Instance.CurrentLesson.LoadNextItem(-lesson.backwardSkip - 1, TransitionType.None);
            }).Start();
    }

    public ShlokaListeningLessonItemSO Lesson => lesson;
}
