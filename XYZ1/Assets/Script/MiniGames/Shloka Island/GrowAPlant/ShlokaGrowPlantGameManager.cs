using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MyThings.ExtendableClass;
using MyThings.Timer;
using IndieStudio.EnglishTracingBook.Game;

public class ShlokaGrowPlantGameManager : Singleton<ShlokaGrowPlantGameManager>
{
    ShlokaGrowPlantLessonItemSO lesson;

    [Header("UI")]
    [SerializeField] Image background;
    [SerializeField] Image dialogueBox;
    [SerializeField] Image mascot;
    [SerializeField] Image ground;
    [SerializeField] TextMeshProUGUI headingText;
    [SerializeField] TextMeshProUGUI instructionText;
    [SerializeField] ShlokaGrowPlantSpawner spawner;
    
    [Header("Buttons")]
    [SerializeField] Button nextButton;
    [SerializeField] Button backButton;

    int totalStages;
    int holdToken;              // To ensure the old timer is completed instead of making a new timer
    int currentStepIndex;
    bool isHolding;
    bool isSkipping = false;

    void Start()
    {
        // Fetch lesson
        lesson = LessonManager.Instance.CurrentLesson.CurrenItem as ShlokaGrowPlantLessonItemSO;

        if(lesson.BackGroundAudio != null) AudioSources.instance.PlayBackgroundMusic(lesson.BackGroundAudio);
        if(lesson.isPlatformer) backButton.gameObject.SetActive(false);
        
        
        if(lesson.isGroundNeeded) ground.gameObject.SetActive(true);
        SetupUI();

        if (lesson.useProgressMode)
        {
            totalStages = lesson.totalStages > 0
                ? lesson.totalStages
                : lesson.steps.Length;
        }

        StartCurrentStep();
    }

    // Starts visuals for the current step
    public void StartCurrentStep()
    {
        mascot.sprite = lesson.mascotQuestion;

        spawner.SetGrowthVisual(
            CurrentStep.currentSprite,
            CurrentStep.imageSize
        );

        if (lesson.useProgressMode)
        {
            spawner.SpawnSingleTool(CurrentStep);
            spawner.SpawnProgressBar();
        }
        else
        {
            spawner.EnableOnly(CurrentStep.requiredTool);
        }
    }

    // Called by Item when correct tool is held on middle area
    public void OnCorrectToolEnter()
    {
        if (isHolding)
            return;

        isHolding = true;
        holdToken++;

        // Loops the feedbackAudio
        if (CurrentStep.loopFeedbackAudio != null)
        {
            AudioSources.instance.PlayLoopingSFX(
                CurrentStep.loopFeedbackAudio
            );
        }

        int token = holdToken;

        TimerManager.Create(lesson.holdDuration, () =>
        {
            if (!isHolding || token != holdToken)
                return;

            CompleteCurrentStep();
        }).Start();
    }

    // Called by Item when tool leaves the middle area
    public void OnCorrectToolExit()
    {
        // Do not instantly cancel holding
        isHolding = false;
        holdToken++;

        AudioSources.instance.SFXSource.Stop(); // Stops the SFX
    }

    // Completes current growth step
    void CompleteCurrentStep()
    {
        isHolding = false;
        holdToken++;

        // stop holding sound first
        AudioSources.instance.StopLoopingSFX();
        AudioSources.instance?.VoiceSource.Stop();

        // play growth complete sound
        if (CurrentStep.taskCompleteFeedbackAudio != null)
        {
            AudioSources.instance.PlayAudioClip(
                CurrentStep.taskCompleteFeedbackAudio
            );
        }


        var step = CurrentStep;

        spawner.DestroyTool(step.requiredTool);
        mascot.sprite = lesson.mascotCorrect;
        spawner.SetGrowthVisual(step.nextSprite, step.imageSize);

        currentStepIndex++;

        // For Progress Bar mode
        if (lesson.useProgressMode)
        {
            float progress = (float)currentStepIndex / totalStages;
            spawner.SetProgress(progress);
        }

        // For when all steps are done
        if (currentStepIndex >= lesson.steps.Length)
        {
            mascot.sprite = lesson.mascotCorrect;
            instructionText.text = lesson.correctText;

            PlayFeedback(lesson.correctText, lesson.correctAudio);
            spawner.HideToolUI();
            TimerManager.Create(lesson.correctAudio.length, () =>
            {
                nextButton.gameObject.SetActive(true);

                TimerManager.Create(3.0f, () =>
                {
                    Skip();
                }).Start();
            }).Start();
            return;
        }

        // Delay before the next step
        TimerManager.Create(1.0f, StartCurrentStep).Start();
    }

    // Returns current step data for Spawner / Item
    public ShlokaGrowPlantLessonItemSO.GrowStepData CurrentStep => lesson.steps[currentStepIndex];

    // Sets up static UI from lesson SO
    void SetupUI()
    {
        nextButton.onClick.AddListener(Skip);
        backButton.onClick.AddListener(Back);
        nextButton.gameObject.SetActive(false);

        background.sprite = lesson.background;
        dialogueBox.sprite = lesson.dialogueBoxBackground;
        mascot.sprite = lesson.mascotQuestion;

        headingText.text = lesson.headingText;
        PlayFeedback(lesson.instructionText, lesson.instructionAudio);

        if (lesson.headingFont != null)
        {
            headingText.font = lesson.headingFont;
            instructionText.font = lesson.dialogueFont;
        }
    }

    void Skip()
    {
        if (isSkipping) return; // Exit if we are already in the process of skipping
        isSkipping = true;

        nextButton.interactable = false;
        if (!lesson.isPlatformer)
        {
            TimerManager.Create(1.5f, () =>
            {
                LessonManager.Instance.CurrentLesson.LoadNextItem();
            }).Start();
        }
        else
        {
            LessonManager.Instance.CurrentLesson.LoadNextItem();
        }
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

    void PlayFeedback(string text, AudioClip audio)
    {
        instructionText.text = text;

        if (audio == null) return;

        AudioSources.instance.PlayAudioClip(audio);
    }

    public ShlokaGrowPlantLessonItemSO Lesson => lesson;
}