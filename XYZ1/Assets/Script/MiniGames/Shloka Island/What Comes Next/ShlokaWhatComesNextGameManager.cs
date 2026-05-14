using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MyThings.ExtendableClass;
using MyThings.Timer;
using IndieStudio.EnglishTracingBook.Game;

public class ShlokaWhatComesNextGameManager : Singleton<ShlokaWhatComesNextGameManager>
{
    ShlokaWhatComesNextLessonItemSO lesson;
    [SerializeField] ShlokaWhatComesNextSpawner spawner;

    [Header("UI")]
    [SerializeField] Image background;
    [SerializeField] Image dialogueBox;
    [SerializeField] Image mascot;
    [SerializeField] TextMeshProUGUI headingText;
    [SerializeField] TextMeshProUGUI dialogueText;

    [Header("Buttons")]
    [SerializeField] Button nextButton;
    [SerializeField] Button backButton;
    bool isSkipping = false;
    int currentQuestionIndex;
    bool isAnswered;

    void Start()
    {
        // Fetch lesson
        lesson = LessonManager.Instance.CurrentLesson.CurrenItem as ShlokaWhatComesNextLessonItemSO;

        if(lesson.BackGroundAudio != null) AudioSources.instance.PlayBackgroundMusic(lesson.BackGroundAudio);

        nextButton.onClick.AddListener(Skip);
        backButton.onClick.AddListener(Back);
        nextButton.gameObject.SetActive(false);

        SetupUI();
        StartQuestion();
    }

    // Sets up static UI elements from lesson SO
    void SetupUI()
    {
        background.sprite = lesson.background;
        dialogueBox.sprite = lesson.dialogueBoxBackground;
        mascot.sprite = lesson.mascotQuestion;
        SetDialogue(lesson.questionDialogue, lesson.questionAudio);
        headingText.text = lesson.headingText;

        if (lesson.headingFont != null)
        {
            headingText.font = lesson.headingFont;
            dialogueText.font = lesson.dialogueFont;
        }

        SetDialogue("What comes next?", lesson.questionAudio);
    }

    // Starts the current question
    void StartQuestion()
    {
        isAnswered = false;

        var question = lesson.questions[currentQuestionIndex];

        // Per question heading
        if (!string.IsNullOrEmpty(question.headingText))
            headingText.text = question.headingText;

        spawner.SpawnQuestion(question);
    }

    // Called by item when a card is dropped into the slot
    public void OnCardPlaced(ShlokaWhatComesNextLessonItemSO.SequenceStepData data, ShlokaWhatComesNextItem item)
    {
        if (isAnswered)
            return;

        var question = lesson.questions[currentQuestionIndex];
        var correctData = question.sequence[question.missingIndex];

        // Wrong answer
        if (data != correctData)
        {
            SetDialogue(lesson.wrongDialogue, lesson.wrongAnswerAudio);
            item.ResetPosition();
            return;
        }

        // Correct answer
        isAnswered = true;

        SetDialogue(lesson.correctDialogue, lesson.correctAnswerAudio);
        mascot.sprite = lesson.mascotCorrect;
        HandleCorrectCard(data, item);
        TimerManager.Create(1.5f, MoveToNextQuestion).Start();
    }

    // Moves to next question or completes lesson
    void MoveToNextQuestion()
    {
        currentQuestionIndex++;

        if (currentQuestionIndex >= lesson.questions.Length)
        {
            TimerManager.Create(1f, () =>
            {
                nextButton.gameObject.SetActive(true);

                TimerManager.Create(3.0f, () =>
                {
                    Skip();
                }).Start();
            }).Start();
            return;
        }

        mascot.sprite = lesson.mascotQuestion;
        SetDialogue("What comes next?", lesson.questionAudio);

        StartQuestion();
    }
    
    // Instead of Parenting the correct card to position we change sprite and description text of the question prefab itself
    void HandleCorrectCard(ShlokaWhatComesNextLessonItemSO.SequenceStepData data, ShlokaWhatComesNextItem item)
    {
        var slot = spawner.GetCurrentSlot();
        if (slot == null) return;

        var slotImage = slot.GetComponentInChildren<Image>();
        if (slotImage == null) return;

        var slotText = slot.GetComponentInChildren<TextMeshProUGUI>();
        if (slotText == null) return;

        slotImage.sprite = data.cardSprite;
        slotImage.color = Color.white;

        slotText.text = data.cardName;
        slotText.gameObject.SetActive(true);

        Destroy(item.gameObject);
    }
    // Sets dialogue text and plays audio
    void SetDialogue(string text, AudioClip audio)
    {
        dialogueText.text = text;

        if (audio == null)
            return;

        AudioSources.instance.PlayAudioClip(audio);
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

    // Exposed lesson for spawner
    public ShlokaWhatComesNextLessonItemSO Lesson => lesson;
}
