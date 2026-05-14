using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MyThings.ExtendableClass;
using MyThings.Timer;
using IndieStudio.EnglishTracingBook.Game;

public class ShlokaStoryGameManager : Singleton<ShlokaStoryGameManager>
{
    ShlokaStoryLessonItemSO lesson;

    [Header("UI")]
    [SerializeField] Image background;
    [SerializeField] Image sideMascot;
    [SerializeField] Image storyImage;
    [SerializeField] Image dialogueBox;
    [SerializeField] TextMeshProUGUI headingText;
    [SerializeField] TextMeshProUGUI dialogueText;

    [Header("Fade")]
    [SerializeField] CanvasGroup storyGroup;
    [SerializeField] float fadeDuration = 5f;

    [Header("Buttons")]
    [SerializeField] Button nextButton;
    [SerializeField] Button backButton;

    [Header("Shake Interaction")]
    [SerializeField] float shakeCooldown = 0.75f;

    int currentIndex;
    bool isTransitioning;
    bool isFading;
    float targetAlpha;
    float lastShakeTime;
    bool isExiting;

    // Called when the scene starts and prepares initial state
    void Start()
    {
        lesson = LessonManager.Instance.CurrentLesson.CurrenItem as ShlokaStoryLessonItemSO;

        if(lesson.BackGroundAudio != null) AudioSources.instance.PlayBackgroundMusic(lesson.BackGroundAudio);

        currentIndex = 0;
        isTransitioning = false;
        isFading = false;
        isExiting = false;

        SetupUI();

        nextButton.onClick.AddListener(Skip);
        nextButton.gameObject.SetActive(false);
        backButton.onClick.AddListener(Back);

        ShowStep();
    }

    // Runs every frame and smoothly fades story group alpha
    void Update()
    {
        HandleFade();

        if (lesson.isShakeEnabled)
            DetectShake();
    }

    // Handles tap input and moves story forward
    public void OnTap()
    {
        if (isExiting) return;
        if (isTransitioning) return;
        if (currentIndex >= lesson.steps.Length - 1)
            return;

        currentIndex++;
        PlayFade();
    }

    // Applies current step data to visuals and audio
    void ShowStep()
    {
        var step = lesson.steps[currentIndex];

        storyImage.sprite = step.storySprite;
        dialogueText.text = step.dialogueText;

        if (step.dialogueAudio != null)
            AudioSources.instance.PlayAudioClip(step.dialogueAudio);
    }

    // Starts the fade out process before changing step
    void PlayFade()
    {
        isTransitioning = true;
        StartFadeOut();
    }

    // Begins fading the story visuals out
    void StartFadeOut()
    {
        targetAlpha = 0f;
        isFading = true;
    }

    // Begins fading the story visuals in
    void StartFadeIn()
    {
        targetAlpha = 1f;
        isFading = true;
    }

    // Called when a fade finishes and decides next action
    void OnFadeComplete()
    {
        if (storyGroup.alpha == 0f)
        {
            ShowStep();
            StartFadeIn();
            return;
        }

        isTransitioning = false;

        if (currentIndex >= lesson.steps.Length - 1)
        {
            nextButton.gameObject.SetActive(true);

            TimerManager.Create(3.0f, () =>
            {
                Skip();
            }).Start();
        }
    }

    // Handles the fading animation of the gameObjects
    void HandleFade()
    {
        if (!isFading) return;

        storyGroup.alpha = Mathf.Lerp(
            storyGroup.alpha,
            targetAlpha,
            Time.deltaTime * fadeDuration
        );

        if (Mathf.Abs(storyGroup.alpha - targetAlpha) < 0.01f)
        {
            storyGroup.alpha = targetAlpha;
            isFading = false;
            OnFadeComplete();
        }
    }

    // Detects the Shaking of the device
    void DetectShake()
    {
        if (isTransitioning) return;
        if (currentIndex >= lesson.steps.Length - 1) return;

        if (Time.time - lastShakeTime < shakeCooldown)
            return;

        float magnitude = Input.acceleration.sqrMagnitude;

        if (magnitude >= lesson.shakeIntensity)
        {
            lastShakeTime = Time.time;
            currentIndex++;
            PlayFade();
        }
    }

    // Sets up static ui elements from lesson data
    void SetupUI()
    {
        background.sprite = lesson.background;
        dialogueBox.sprite = lesson.dialogueBoxBackground;
        sideMascot.sprite = lesson.sideMascot;
        headingText.text = lesson.headingText;
        if (lesson.dialogueFont != null)
        {
            headingText.font = lesson.headingFont;
            dialogueText.font = lesson.dialogueFont;
        }
        storyGroup.alpha = 1f;
    }

    void Skip()
    {
        if (isExiting) return; 
        isExiting = true;
        
        nextButton.interactable = false;
        TimerManager.Create(1.5f, () =>
            {
                LessonManager.Instance.CurrentLesson.LoadNextItem();
            }).Start();
    }

    void Back()
    {
        isExiting = true;
        backButton.interactable = false;
        if (AudioSources.instance != null)
            AudioSources.instance.VoiceSource.Stop();
        TimerManager.Create(1.5f, () =>
            {
                LessonManager.Instance.CurrentLesson.LoadNextItem(-lesson.backwardSkip - 1, TransitionType.None);
            }).Start();
    }
}
