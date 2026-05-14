using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MyThings.ExtendableClass;
using MyThings.Timer;
using IndieStudio.EnglishTracingBook.Game;

public class GuessTheActionGameManager : Singleton<GuessTheActionGameManager>
{
    // Current lesson item fetched from LessonManager
    GuessTheActionLessonItemSO lesson;    
    [SerializeField] GuessTheActionSpawner spawner;

    [Header("UI")]
    [SerializeField] Image background;
    [SerializeField] Image actionImage;
    [SerializeField] TextMeshProUGUI headingText;
    // [SerializeField] TextMeshProUGUI dialogueText;

    [Header("Buttons")]
    [SerializeField] Button nextButton;
    [SerializeField] Button backButton;

    // Tracks which question is currently active
    int currentQuestionIndex;

    // Prevents multiple skip calls
    bool isSkipping;

    void Start()
    {
        // Fetch lesson from LessonManager
        lesson = LessonManager.Instance.CurrentLesson.CurrenItem  as GuessTheActionLessonItemSO;

        // Play background music if provided
        if (lesson.backGroundAudio != null)
            AudioSources.instance.PlayBackgroundMusic(lesson.backGroundAudio);

        // Button bindings
        nextButton.onClick.AddListener(Skip);
        backButton.onClick.AddListener(Back);

        nextButton.gameObject.SetActive(false);

        // Setup static UI elements
        SetupUI();

        // Load first question
        LoadQuestion(0);
    }

    // Sets up UI elements that do not change per question
    void SetupUI()
    {
        background.sprite = lesson.background;
        headingText.text = lesson.headingText;
        // dialogueText.text = string.Empty;

        // Apply fonts if provided
        if (lesson.headingFont != null)
        {
            headingText.font = lesson.headingFont;
            // dialogueText.font = lesson.dialogueFont;
        }

        // Play question intro audio
        if (lesson.questionAudio != null)
            AudioSources.instance.PlayAudioClip(lesson.questionAudio);
    }

    // Loads a question by index and triggers option spawning
    void LoadQuestion(int index)
    {
        currentQuestionIndex = index;
        
        PlayFeedback(lesson.headingText, lesson.questionAudio);
        var question = lesson.questions[currentQuestionIndex];

        // Display action sprite in the center
        actionImage.sprite = question.actionSprite;

        // Ask spawner to spawn options for this question
        spawner.SpawnOptions(question.options);
    }

    // Called by OptionItem when user selects an option
    public void OnOptionSelected (GuessTheActionLessonItemSO.OptionData data, GuessTheActionOptionItem item)
    {
        if (data.isCorrect)
        {
            item.ShowCorrect();
            HandleCorrect();
        }
        else
        {
            item.ShowWrong();
            HandleWrong();
        }

        PlayFeedback(data.feedbackDialogue, data.feedbackAudio);
    }

    // Handles correct option selection
    void HandleCorrect()
    {
        //AudioSources.instance.PlaySFXClip(lesson.correctAudio, false);
        // Move to next question or complete lesson
        TimerManager.Create(2.5f, () =>
        {
            if (currentQuestionIndex < lesson.questions.Length - 1)
            {
                LoadQuestion(currentQuestionIndex + 1);
            }
            else
            {
                nextButton.gameObject.SetActive(true);

                // Auto-skip after short delay
                TimerManager.Create(1.2f, Skip).Start();
            }
        }).Start();
    }

    // Handles wrong option selection
    void HandleWrong()
    {
        AudioSources.instance.PlaySFXClip(lesson.wrongAudio, false);
    }

    // Updates dialogue text and plays voice audio
    void PlayFeedback(string text, AudioClip audio)
    {
        headingText.text = text;

        if (audio != null)
            AudioSources.instance.PlayAudioClip(audio);
    }

    // Loads next lesson item
    void Skip()
    {
        if (isSkipping) return;
        isSkipping = true;

        nextButton.interactable = false;

        TimerManager.Create(1f, () =>
        {
            LessonManager.Instance.CurrentLesson.LoadNextItem();
        }).Start();
    }

    // Loads previous lesson item based on backward skip count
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
