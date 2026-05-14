using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MyThings.Timer;
using MyThings.ExtendableClass;
using System.Collections.Generic;
using IndieStudio.EnglishTracingBook.Game;

public class ShlokaImageSelectionGameManager : Singleton<ShlokaImageSelectionGameManager>
{
    [SerializeField] ShlokaImageSelectionLessonItemSO lesson;
    [SerializeField] ShlokaImageSelectionSpawner spawner;

    [Header("UI References")]
    // [SerializeField] TextMeshProUGUI headingText;
    [SerializeField] TextMeshProUGUI dialogueText;
    [SerializeField] Image mascotImage;
    [SerializeField] Image secondaryCharacterImage;
    // [SerializeField] Image dialogueBox;
    [SerializeField] Image backgroundImage;

    [Header("Buttons")]
    [SerializeField] Button nextButton;
    [SerializeField] Button backButton;

    bool isSkipping = false;
    HashSet<int> remainingCorrectIndices;
    int currentQuestionIndex = 0;

    protected override void Awake()
    {
        _instance = null;       // force allow recreation on scene reload
        base.Awake();
    }

    // Entry point of the scene
    void Start()
    {
        lesson = LessonManager.Instance.CurrentLesson.CurrenItem as ShlokaImageSelectionLessonItemSO;
        if(lesson.BackGroundAudio != null) AudioSources.instance.PlayBackgroundMusic(lesson.BackGroundAudio);
        
        SetBackground();
        nextButton.onClick.AddListener(Skip);
        backButton.onClick.AddListener(Back);
        
        LoadQuestion(0);
    }

    void LoadQuestion(int index)
    {
        currentQuestionIndex = index;
        var currentQuestion = lesson.questions[currentQuestionIndex];

        nextButton.gameObject.SetActive(false);
        mascotImage.sprite = lesson.mascotQuestion;
        
        SetDialogue(currentQuestion.questionDialogue, currentQuestion.dialogueQuestionAudio);
        
        if (lesson.headingFont != null) dialogueText.font = lesson.headingFont;

        if (secondaryCharacterImage != null)
        {
            secondaryCharacterImage.gameObject.SetActive(lesson.isSecondImageRequired);
            secondaryCharacterImage.sprite = currentQuestion.secondQuestionMascot;
        }

        // Setup Correct Indices
        remainingCorrectIndices = new HashSet<int>();
        for (int i = 0; i < currentQuestion.options.Length; i++)
        {
            if (currentQuestion.options[i].isCorrect)
                remainingCorrectIndices.Add(i);
        }

        spawner.SpawnOptions(currentQuestion.options);
    }

    // Called by an image item when the kid taps it
    public void OnItemTapped(int tappedIndex, ShlokaImageSelectionItem item)
    {
        var currentQuestion = lesson.questions[currentQuestionIndex];
        var optionData = currentQuestion.options[tappedIndex];

        // Play option specific dialogue and audio
        SetDialogue(optionData.feedbackDialogue, optionData.feedbackAudio);

        // second character reaction
        if (lesson.isSecondImageRequired && secondaryCharacterImage != null && optionData.secondarySprite != null)
        {
            secondaryCharacterImage.sprite = optionData.secondarySprite;
        }

        // If tapped image is wrong
        if (!optionData.isCorrect || !remainingCorrectIndices.Contains(tappedIndex))
        {
            item.ShowWrong();
            item.DisableItem();
            return;
        }

        // Correct image tapped
        remainingCorrectIndices.Remove(tappedIndex);
        item.ShowCorrect();

        // If all correct images are tapped
        if (remainingCorrectIndices.Count == 0)
        {
            spawner.DisableAllItems();
            mascotImage.sprite = lesson.mascotCorrect;

            // Wait for the feedback audio to finish before deciding what to do next
            float waitTime = optionData.feedbackAudio != null ? optionData.feedbackAudio.length : 1.5f;

            TimerManager.Create(waitTime, () =>
            {
                if (currentQuestionIndex < lesson.questions.Length - 1)
                {
                    spawner.ClearExistingItems();
                    LoadQuestion(currentQuestionIndex + 1);
                }
                else
                {
                    nextButton.gameObject.SetActive(true);
                    TimerManager.Create(3.0f, () => { Skip(); }).Start();
                }
            }).Start();
        }
    }

    // Assigns the background sprite and stretches it to fill the screen
    void SetBackground()
    {
        backgroundImage.sprite = lesson.background;

        var rt = backgroundImage.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    // Sets up all static UI elements for the scene
    // void SetUI()
    // {
    //     // headingText.text = lesson.headingText;
    //     mascotImage.sprite = lesson.mascotQuestion;
    //     SetDialogue(lesson.questionDialogue, lesson.dialogueQuestionAudio);
    //     if (lesson.headingFont != null) dialogueText.font = lesson.headingFont;
    //     // dialogueBox.sprite = lesson.dialogueBoxBackground;

    //     if (secondaryCharacterImage != null)
    //     {
    //         secondaryCharacterImage.gameObject.SetActive(lesson.isSecondImageRequired);
    //         secondaryCharacterImage.sprite = lesson.secondMascot;
    //     }
    // }

    void SetDialogue(string text, AudioClip voice)
    {
        dialogueText.text = text;

        if (voice != null)
        {
            AudioSources.instance.PlayAudioClip(voice);
        }
    }


    public ShlokaImageSelectionLessonItemSO Lesson => lesson;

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
                LessonManager.Instance.CurrentLesson.LoadNextItem(-lesson.backwardSkip - 1,TransitionType.None);
            }).Start();
    }
}
