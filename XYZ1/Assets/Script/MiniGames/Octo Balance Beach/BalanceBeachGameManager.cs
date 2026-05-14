using UnityEngine;
using MyThings.ExtendableClass;
using MyThings.Timer;
using TMPro;
using UnityEngine.UI;
using IndieStudio.EnglishTracingBook.Game;

public class BalanceBeachGameManager : Singleton_C<BalanceBeachGameManager>
{
    [SerializeField] BalanceBeachLessonItemSO lesson;

    [Header("UI References")]
    [SerializeField] Image backgroundImage;
    [SerializeField] Image answerBarBackground;
    [SerializeField] Image mascotImage;
    [SerializeField] Image mascotBubble;
    [SerializeField] TextMeshProUGUI mascotText;
    [SerializeField] TextMeshProUGUI headingText;

    [Header("Buttons")]
    [SerializeField] Button leftButton;
    [SerializeField] Button rightButton;
    [SerializeField] Image leftButtonImage;
    [SerializeField] Image rightButtonImage;

    [Header("Scale References")]
    [SerializeField] RectTransform middleBar;
    [SerializeField] RectTransform leftGrid;
    [SerializeField] RectTransform rightGrid;

    [Header("Spawner")]
    [SerializeField] BalanceBeachSpawner spawner;

    [Header("Tilt")]
    [SerializeField] float tiltSpeed = 6f;
    [SerializeField] float tiltUpdateTime = 1.5f;
    // [SerializeField] Button backButton;

    bool isLocked;
    bool isDropping;


    int totalQuestions = 0;
    int currentQuestion = 0;

    int leftCount = 0;
    int rightCount = 0;
    float targetAngle = 0f;

    void Start()
    {
        // lesson = LessonManager.Instance.CurrentLesson.CurrenItem as BalanceBeachLessonItemSO;

        totalQuestions = lesson.totalQuestions;

        SetupUI();

        spawner.Setup(lesson, leftGrid, rightGrid);

        GenerateQuestion();
    }

    void Update()
    {
        Quaternion from = middleBar.localRotation;
        Quaternion to = Quaternion.Euler(0f, 0f, targetAngle);
        middleBar.localRotation = Quaternion.Lerp(from, to, Time.deltaTime * tiltSpeed);
    }

    void GenerateQuestion()
    {
        isLocked = false;

        // Chooses a random number to spawn
        leftCount = Random.Range(lesson.minStartObjects, lesson.maxStartObjects + 1);
        rightCount = Random.Range(lesson.minStartObjects, lesson.maxStartObjects + 1);
        
        // Ensure equal items doesnt spawn at the start
        while (leftCount == rightCount)
            rightCount = Random.Range(lesson.minStartObjects, lesson.maxStartObjects + 1);

        // Calls the spawner to spawn in the items using the random counts
        spawner.SpawnInitial(leftCount, rightCount);

        mascotImage.sprite = lesson.mascotNormal;
        mascotText.text = lesson.octoQuestion;

        if (lesson.questionAudio != null)
            AudioSources.instance.PlayAudioClip(lesson.questionAudio);

        // After spawning update the tilt
        UpdateTilt();
    }

    public void AddLeft()
    {
        if (isLocked || isDropping) return;
        isDropping = true;

        // Increase the count and clamping the value
        leftCount = Mathf.Clamp(leftCount + 1, 0, lesson.maxPerSide);

        if (lesson.leftDropSFX != null)
            AudioSources.instance.PlaySFXClip(lesson.leftDropSFX, false);

        spawner.SpawnLeft();
    }

    public void AddRight()
    {
        if (isLocked || isDropping) return;
        isDropping = true;
        
        // Increase the count and clamping the value
        rightCount = Mathf.Clamp(rightCount + 1, 0, lesson.maxPerSide);

        if (lesson.rightDropSFX != null)
            AudioSources.instance.PlaySFXClip(lesson.rightDropSFX, false);

        spawner.SpawnRight();
    }

    void UpdateTilt()
    {
        int diff = leftCount - rightCount;
        float raw = diff * lesson.anglePerObject;
        targetAngle = Mathf.Clamp(raw, -lesson.maxAngle, lesson.maxAngle);
    }

    // Calles when Item gets added into their respective side
    public void OnItemLanded()
    {
        UpdateTilt();
        isDropping = false;
        CheckBalanced();
    }

    // Checks the Balance and calls what to do next if correct
    void CheckBalanced()
    {
        if (leftCount == rightCount)
            OnBalanced();
        else
            OnUnbalanced();
    }

    // When Scale gets balanced moves to next scene or question
    void OnBalanced()
    {
        currentQuestion++;

        mascotImage.sprite = lesson.mascotCorrect;
        mascotText.text = lesson.octoCorrectAnswer;

        if (lesson.correctAudio != null)
            AudioSources.instance.PlayAudioClip(lesson.correctAudio);

        if (currentQuestion < totalQuestions)
            TimerManager.Create(1.5f, GenerateQuestion).Start();
        else
            TimerManager.Create(1.5f, () => LessonManager.Instance.CurrentLesson.LoadNextItem()).Start();
    }

    void OnUnbalanced()
    {
        mascotImage.sprite = lesson.mascotNormal;
        // mascotText.text = lesson.octoWrongAnswer;

        // if (lesson.wrongAudio != null)
        //     AudioSources.instance.PlayAudioClip(lesson.wrongAudio);
    }

    public int LeftCount => leftCount;
    public int RightCount => rightCount;

    void SetupUI()
    {
        mascotImage.sprite = lesson.mascotNormal;
        backgroundImage.sprite = lesson.background;
        answerBarBackground.sprite = lesson.answerBarBackground;
        mascotBubble.sprite = lesson.mascotBubbleSprite;
        headingText.text = lesson.headingText;
        mascotText.text = lesson.octoQuestion;

        headingText.font = lesson.headingFont;
        mascotText.font = lesson.dialogueFont;

        leftButtonImage.sprite = lesson.leftButtonSprite;
        rightButtonImage.sprite = lesson.rightButtonSprite;

        leftButton.onClick.AddListener(AddLeft);
        rightButton.onClick.AddListener(AddRight);

        // if (lesson.isPlatformer) backButton.gameObject.SetActive(false);
        if (lesson.backgroundAudio != null) AudioSources.instance.PlayBackgroundMusic(lesson.backgroundAudio);
        if (lesson.questionAudio != null) AudioSources.instance.PlayAudioClip(lesson.questionAudio);
    }

    // void Back()
    // {
    //     backButton.interactable = false;

    //     if (AudioSources.instance != null)
    //         AudioSources.instance.VoiceSource.Stop();

    //     TimerManager.Create(1.5f, () =>
    //     {
    //         LessonManager.Instance.CurrentLesson.LoadNextItem(
    //             -lesson.backwardSkip - 1,
    //             TransitionType.None
    //         );
    //     }).Start();
    // }
}