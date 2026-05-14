using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using MyThings.ExtendableClass;
using MyThings.Timer;
using IndieStudio.EnglishTracingBook.Game;

public class ShlokaVideoGameManager : Singleton<ShlokaVideoGameManager>
{
    ShlokaVideoLessonItemSO lesson;

    [Header("References")]
    [SerializeField] VideoPlayer videoPlayer;
    [SerializeField] Button skipButton;
    [SerializeField] Button backButton;

    [Header("UI")]
    [SerializeField] Image backgroundImage;
    bool isSkipping = false;

    void Start()
    {
        lesson = LessonManager.Instance.CurrentLesson.CurrenItem as ShlokaVideoLessonItemSO;
        backgroundImage.sprite = lesson.BackgroundImage;
        backButton.onClick.AddListener(Back);
        TimerManager.Create(lesson.videoLoadTime, () => SetupVideo()).Start();
        SetupSkip();
    }

    void SetupVideo()
    {

        if (AudioSources.instance != null)
        {
            var musicSource = AudioSources.instance.MusicSource;
            musicSource.Stop();
            musicSource.clip = null; 
        }

        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        videoPlayer.source = VideoSource.VideoClip;
        videoPlayer.clip = lesson.videoClip;
        videoPlayer.loopPointReached += OnVideoFinished;
        videoPlayer.Play();
    }

    void ResetSleepTimeout()
    {
        Screen.sleepTimeout = SleepTimeout.SystemSetting;
    }

    void SetupSkip()
    {
        skipButton.gameObject.SetActive(lesson.allowSkip);
        skipButton.onClick.AddListener(SkipVideo);
    }

    void SkipVideo()
    {
        ResetSleepTimeout();
        videoPlayer.Stop();
        LoadNext();
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        ResetSleepTimeout();
        LoadNext();
    }

    void LoadNext()
    {
        if (isSkipping) return; // Exit if we are already in the process of skipping
        isSkipping = true;
        TimerManager.Create(1.5f, () => LessonManager.Instance.CurrentLesson.LoadNextItem()).Start();
    }

    void Back()
    {
        backButton.interactable = false;
        TimerManager.Create(1.5f, () =>
            {
                LessonManager.Instance.CurrentLesson.LoadNextItem(-lesson.backwardSkip - 1, TransitionType.None);
            }).Start();
    }   

    private void OnDestroy()
    {
        ResetSleepTimeout();
    }

    public VideoPlayer VideoPlayer => videoPlayer;
    public ShlokaVideoLessonItemSO Lesson => lesson;
}
