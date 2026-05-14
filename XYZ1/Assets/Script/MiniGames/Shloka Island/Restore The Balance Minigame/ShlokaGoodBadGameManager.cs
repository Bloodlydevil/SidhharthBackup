using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MyThings.Timer;
using MyThings.ExtendableClass;
using IndieStudio.EnglishTracingBook.Game;

public class ShlokaGoodBadGameManager : Singleton<ShlokaGoodBadGameManager>
{
    ShlokaGoodBadLessonItemSO lesson;
    [SerializeField] ShlokaGoodBadSpawner spawner;

    [Header("UI References")]
    [SerializeField] TextMeshProUGUI headingText;
    // [SerializeField] Image mascotImage;
    [SerializeField] Image backgroundImage;

    [Header("Buttons")]
    [SerializeField] Button nextButton;
    [SerializeField] Button backButton;

    bool isSkipping = false;

    int totalCorrectCards;
    int correctPlaced;

    protected override void Awake()
    {
        _instance = null;
        base.Awake();
    }

    // Scene entry
    void Start()
    {
        lesson = LessonManager.Instance.CurrentLesson.CurrenItem as ShlokaGoodBadLessonItemSO;

        if (lesson.backgroundAudio != null )
        {
            AudioSources.instance.PlayBackgroundMusic(lesson.backgroundAudio);
        }
        if (lesson.questionAudio != null)
        {
            AudioSources.instance.PlayAudioClip(lesson.questionAudio);
        }
            

        // Setup the Game
        SetupUI();
        SetupGame();
    }

    // Setup UI elements
    void SetupUI()
    {
        // Set up background
        backgroundImage.sprite = lesson.background;

        // Set up Heading Text
        headingText.text = lesson.headingText;
        if (lesson.headingFont != null) 
        {
            headingText.font = lesson.headingFont;
        }

        // Set up Buttons
        nextButton.onClick.AddListener(Skip);
        backButton.onClick.AddListener(Back);

        nextButton.gameObject.SetActive(false);
        if (lesson.isPlatformer) backButton.gameObject.SetActive(false);
    }

    // Initialize gameplay values
    void SetupGame()
    {
        totalCorrectCards = lesson.cardsPerSide * 2;
        correctPlaced = 0;

        spawner.SpawnCards(lesson);
    }

    // Called by card when correct placement happens
    public void OnCorrectCardPlaced()
    {
        correctPlaced++;

        if (correctPlaced >= totalCorrectCards)
        {
            OnAllCardsPlaced();
        }
    }

    // Called when wrong card dropped
    public void OnWrongDrop()
    {
        if (lesson.wrongAudio != null)
            AudioSources.instance.PlayAudioClip(lesson.wrongAudio);
    }

    // All correct cards placed
    void OnAllCardsPlaced()
    {
        // Play final completion audio instead of changing mascot
        if (lesson.correctAudio != null)
        {
            AudioSources.instance.PlayAudioClip(lesson.correctAudio);
        }

        TimerManager.Create(2f, () =>
        {
            nextButton.gameObject.SetActive(true);

            TimerManager.Create(3f, () =>
            {
                Skip();
            }).Start();

        }).Start();
    }

    // Set background image
    void SetBackground()
    {
        backgroundImage.sprite = lesson.background;

        var rt = backgroundImage.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    // Move to next lesson item
    void Skip()
    {
        if (isSkipping) return;

        isSkipping = true;

        nextButton.interactable = false;

        TimerManager.Create(1.5f, () =>
        {
            LessonManager.Instance.CurrentLesson.LoadNextItem();
        }).Start();
    }

    // Go back to previous scene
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

    public ShlokaGoodBadLessonItemSO Lesson => lesson;
}