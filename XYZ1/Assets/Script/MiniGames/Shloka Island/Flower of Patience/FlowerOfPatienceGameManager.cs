using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MyThings.ExtendableClass;
using MyThings.Timer;
using IndieStudio.EnglishTracingBook.Game;
using System.Collections;

public class FlowerOfPatienceGameManager : Singleton<FlowerOfPatienceGameManager>
{
    FlowerOfPatienceLessonItemSO lesson;

    [Header("UI")]
    [SerializeField] Image background;
    [SerializeField] CanvasGroup backgroundGroup;
    [SerializeField] TextMeshProUGUI headingText;

    [Header("Middle")]
    [SerializeField] Button stopButton;
    [SerializeField] Button restartButton;

    [Header("Buttons")]
    [SerializeField] Button nextButton;

    int tapCount;
    int stageIndex;
    float stageTime;

    bool isPaused;
    bool isGameOver;
    bool isSkipping = false;

    protected override void Awake()
    {
        _instance = null;       // force allow recreation on scene reload
        base.Awake();
    }
    void Start()
    {
        lesson = LessonManager.Instance.CurrentLesson.CurrenItem as FlowerOfPatienceLessonItemSO;
        stageTime = lesson.totalGrowthTime / lesson.backgroundStages.Length;

        SetupUI();
        StartGrowth();
    }

    // Static UI from lesson
    void SetupUI()
    {
        headingText.text = lesson.headingText;

        if (lesson.headingFont != null)
            headingText.font = lesson.headingFont;

        // Assign center visuals from lesson
        stopButton.GetComponent<Image>().sprite = lesson.stopSymbol;

        restartButton.GetComponent<Image>().sprite = lesson.restartSymbol;

        
        stopButton.gameObject.SetActive(false);
        restartButton.gameObject.SetActive(false);
        nextButton.gameObject.SetActive(false);

        background.sprite = lesson.backgroundStages[0];
        backgroundGroup.alpha = 1f;

        PlayVoice(lesson.waitAudio);

        // Background music
        if (lesson.backgroundAudio != null)
            AudioSources.instance.PlayBackgroundMusic(
                lesson.backgroundAudio
            );
    }

    void StartGrowth()
    {
        tapCount = 0;
        stageIndex = 0;
        isPaused = false;
        isGameOver = false;

        ScheduleNextStage();
    }

    void ScheduleNextStage()
    {
        TimerManager.Create(stageTime, () =>
        {
            if (isPaused || isGameOver)
                return;

            NextStage();
        }).Start();
    }

    void NextStage()
    {
        stageIndex++;

        if (stageIndex >= lesson.backgroundStages.Length)
        {
            Win();
            return;
        }

        FadeBackground(lesson.backgroundStages[stageIndex]);
        ScheduleNextStage();
    }

    void FadeBackground(Sprite next)
    {
        // Start the coroutine to handle the smooth transition
        StartCoroutine(FadeRoutine(next));
    }

    IEnumerator FadeRoutine(Sprite next)
    {
        float duration = 0.5f; // Time for half the transition
        float minAlpha = 0.5f;
        float t = 0f;

        // Fade Out
        while (t < duration)
        {
            t += Time.deltaTime;
            backgroundGroup.alpha = Mathf.Lerp(1f, minAlpha, t / duration);
            yield return null;
        }

        // Ensure it is fully invisible before swapping
        backgroundGroup.alpha = 0f;
        background.sprite = next;

        // Fade In
        t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            backgroundGroup.alpha = Mathf.Lerp(minAlpha, 1f, t / duration);
            yield return null;
        }

        // Ensure it ends fully visible
        backgroundGroup.alpha = 1f;
    }

    // Called from tap catcher
    public void OnScreenTapped()
    {
        if (isPaused || isGameOver)
            return;

        tapCount++;

        if (tapCount < lesson.maxTapsAllowed)
        {
            isPaused = true;

            stopButton.gameObject.SetActive(true);
            stopButton.onClick.AddListener(OnStopTapped);

            headingText.text = lesson.dontTapText;
            PlayVoice(lesson.dontTapAudio);

            return;
        }

        Lose();
    }

    // Stop button pressed
    public void OnStopTapped()
    {
        if (isGameOver)
            return;

        isPaused = false;
        stopButton.gameObject.SetActive(false);

        ScheduleNextStage();
    }

    // Failed, Restart Lessonitem
    void Lose()
    {
        isGameOver = true;

        stopButton.gameObject.SetActive(false);
        restartButton.gameObject.SetActive(true);
        restartButton.onClick.AddListener(OnRestartTapped);

        headingText.text = lesson.loseText;
        PlayVoice(lesson.loseAudio);
    }

    // Restart button pressed
    public void OnRestartTapped()
    {
        if (isSkipping) return;
        isSkipping = true;
        restartButton.interactable = false;
        LessonManager.Instance.CurrentLesson.LoadNextItem(-1, TransitionType.None);
    }

    // Win
    void Win()
    {
        isGameOver = true;

        headingText.text = lesson.winText;
        PlayVoice(lesson.winAudio);

        TimerManager.Create(1.2f, () =>
        {
            nextButton.gameObject.SetActive(true);
        }).Start();
    }

    public void Next()
    {
        if (isSkipping) return; // Exit if we are already in the process of skipping
        isSkipping = true;

        nextButton.interactable = false;
        if (AudioSources.instance != null)
            AudioSources.instance.VoiceSource.Stop();
        TimerManager.Create(1.5f, () =>
        {
            LessonManager.Instance.CurrentLesson.LoadNextItem();
        }).Start();
    }

    // Text and voice helper
    void PlayVoice(AudioClip clip)
    {
        if (clip == null) return;
        AudioSources.instance.PlayAudioClip(clip);
    }
}
