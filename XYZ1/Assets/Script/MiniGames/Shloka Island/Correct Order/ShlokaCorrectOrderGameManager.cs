using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MyThings.Timer;
using MyThings.ExtendableClass;
using IndieStudio.EnglishTracingBook.Game;

public class ShlokaCorrectOrderGameManager : Singleton<ShlokaCorrectOrderGameManager>
{
    ShlokaCorrectOrderLessonItemSO lesson;
    [SerializeField] ShlokaCorrectOrderSpawner spawner;

    [Header("UI References")]
    // [SerializeField] TextMeshProUGUI headingText;
    [SerializeField] TextMeshProUGUI dialogueText;
    [SerializeField] Image mascotImage;
    // [SerializeField] Image dialogueBox;
    [SerializeField] Image backgroundImage;
    [SerializeField] Image dragContainerBackground;

    [Header("Buttons")]
    [SerializeField] Button nextButton;
    [SerializeField] Button backButton;

    bool isSkipping = false;

    // Called when the scene starts
    void Start()
    {
        lesson = LessonManager.Instance.CurrentLesson.CurrenItem as ShlokaCorrectOrderLessonItemSO;
        if(lesson.BackGroundAudio != null) AudioSources.instance.PlayBackgroundMusic(lesson.BackGroundAudio);
        
        nextButton.onClick.AddListener(Skip);
        backButton.onClick.AddListener(Back);
        nextButton.gameObject.SetActive(false);
        SetBackground();
        SetUI();

        // Ask spawner to spawn all words in random order
        spawner.SpawnWords(lesson.word);
    }

    // Called by spawner when all words are placed in the answer container
    public void OnSentenceCompleted()
    {
        // Validate only when sentence is fully placed
        if (IsOrderCorrect())
        {
            // Correct order
            SetDialogue(lesson.correctAudio, lesson.correctDialogue);
            mascotImage.sprite = lesson.mascotCorrect;

            if (lesson.correctAudio != null)
            {
                AudioSources.instance.PlayAudioClip(lesson.correctAudio);
            }
            // Move to next screen after delay
            TimerManager.Create(1f, () =>
            {
                nextButton.gameObject.SetActive(true);

                TimerManager.Create(3.0f, () =>
                {
                    Skip();
                }).Start();
            }).Start();
        }
        else
        {
            // Wrong order
            SetDialogue(lesson.wrongAudio, lesson.wrongDialogue);

            if (lesson.wrongAudio != null)
            {
                AudioSources.instance.PlayAudioClip(lesson.wrongAudio);
            }


            // Reset all words back to spawn container
            spawner.ResetAllWords();
        }
    }

    // Checks if the order of words in answer container matches lesson order
    bool IsOrderCorrect()
    {
        if (spawner.AnswerContainer.childCount != lesson.word.Length)
        {
            return false;
        }

        for (int i = 0; i < spawner.AnswerContainer.childCount; i++)
        {
            var item = spawner.AnswerContainer.GetChild(i).GetComponent<ShlokaCorrectOrderItem>();

            if (item.SentenceIndex != i)
                return false;
        }

        return true;
    }

    // Sets and stretches the background image
    void SetBackground()
    {
        backgroundImage.sprite = lesson.background;

        var rt = backgroundImage.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    // Sets initial UI state
    void SetUI()
    {
        // headingText.text = lesson.headingText;
        SetDialogue(lesson.dialogueQuestionAudio, lesson.questionDialogue);
        if(lesson.headingFont != null) dialogueText.font = lesson.headingFont;

        // dialogueBox.sprite = lesson.dialogueBoxBackground;
        mascotImage.sprite = lesson.mascotQuestion;
        dragContainerBackground.sprite = lesson.dragContainerBackground;
    }

    // Sets the dialogue and Audio for the mascot
    void SetDialogue(AudioClip voice, string text = "Put the Shloka in Correct Order")
    {
        if (text != null) dialogueText.text = text;

        if (voice != null)
        {
            AudioSources.instance.PlayAudioClip(voice);
        }
    }

    public void OnWordPlaced(ShlokaCorrectOrderItem item)
    {
        var audio = lesson.word[item.SentenceIndex].wordAudio;

        if (audio == null) return;

        AudioSources.instance.PlaySFXClip(audio, true);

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
}
