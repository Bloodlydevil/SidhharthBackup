using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MyThings.Timer;
using MyThings.ExtendableClass;
using IndieStudio.EnglishTracingBook.Game;

public class KindChoiceGameManager : Singleton<KindChoiceGameManager>
{
    // Current lesson item fetched from LessonManager
    KindChoiceLessonItemSO lesson;

    [Header("UI")]
    [SerializeField] Image background;
    [SerializeField] Image dialogueBox;
    [SerializeField] Image mascot;
    [SerializeField] TextMeshProUGUI headingText;
    [SerializeField] TextMeshProUGUI dialogueText;
    // [SerializeField] Image resultIcon;

    [Header("Buttons")]
    [SerializeField] Button nextButton;
    [SerializeField] Button backButton;

    [Header("Spawner")]
    [SerializeField] KindChoiceSpawner spawner;

    int currentQuestionIndex;
    bool isSkipping;

    void Start()
    {
        // Fetch lesson item from LessonManager
        lesson = LessonManager.Instance.CurrentLesson.CurrenItem as KindChoiceLessonItemSO;

        // Bind navigation buttons
        nextButton.onClick.AddListener(Skip);
        backButton.onClick.AddListener(Back);

        // Hide buttons initially
        nextButton.gameObject.SetActive(false);

        // Setup static UI
        SetupUI();

        currentQuestionIndex = 0;
        spawner.SpawnOptions(lesson.questions[currentQuestionIndex].options);
    }

    // Initializes UI elements that do not change during gameplay
    void SetupUI()
    {
        background.sprite = lesson.background;
        dialogueBox.sprite = lesson.dialogueBoxBackground;
        mascot.sprite = lesson.mascotNormal;

        headingText.text = lesson.headingText;
        dialogueText.text = lesson.headingText;

        if(lesson.backGroundAudio != null) AudioSources.instance.PlayBackgroundMusic(lesson.backGroundAudio);
        AudioSources.instance.PlayAudioClip(lesson.questionAudio);
        // resultIcon.gameObject.SetActive(false);
    }

    // Called by OptionItem when an option is selected
    public void OnOptionSelected(KindChoiceLessonItemSO.OptionData data, KindChoiceOptionItem item)
    {
        dialogueText.text = data.feedbackDialogue;

        if (data.isCorrect)
        {
            item.ShowCorrect();
            HandleCorrect(data);
        }
        else
        {
            item.ShowWrong();
            HandleWrong(data);
        }
    }

    // Handles correct option selection
    void HandleCorrect(KindChoiceLessonItemSO.OptionData data)
    {
        mascot.sprite = lesson.mascotCorrect;
        
        if (data.feedbackAudio != null)
            AudioSources.instance.PlayAudioClip(data.feedbackAudio);

        TimerManager.Create(data.feedbackAudio.length + 1f, () =>
        {
            if (currentQuestionIndex < lesson.questions.Length - 1)
            {
                LoadQuestion(currentQuestionIndex + 1);
            }
            else
            {
                nextButton.gameObject.SetActive(true);

                TimerManager.Create(1f, Skip).Start();
            }
        }).Start();
    }

    void LoadQuestion(int index)
    {
        currentQuestionIndex = index;
        mascot.sprite = lesson.mascotNormal;

        spawner.SpawnOptions(
            lesson.questions[currentQuestionIndex].options
        );
    }

    // Handles wrong option selection
    void HandleWrong(KindChoiceLessonItemSO.OptionData data)
    {
        // resultIcon.sprite = lesson.wrongIcon;
        // resultIcon.gameObject.SetActive(true);
        if (data.feedbackAudio != null)
            AudioSources.instance.PlayAudioClip(data.feedbackAudio);
    }

    // Loads the next lesson item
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

    // Loads the previous lesson item
    void Back()
    {
        backButton.interactable = false;

        TimerManager.Create(1.5f, () =>
        {
            LessonManager.Instance.CurrentLesson.LoadNextItem(-lesson.backwardSkip - 1, TransitionType.None);
        }).Start();
    }
}
