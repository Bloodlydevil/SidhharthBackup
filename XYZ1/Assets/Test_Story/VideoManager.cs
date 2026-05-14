using IndieStudio.EnglishTracingBook.Game;
using MyThings.Timer;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class VideoManager : MonoBehaviour
{
    [SerializeField] private VideoPlayer m_videoPlayer;
    [SerializeField] private Button m_RetryButton;
    [SerializeField] private Button m_NextButton;


    private VideoLessonItemSO currentVideoLessonItemSO;
    private ITimer m_VideoFinishedTimer;

    private void Start()
    {
        currentVideoLessonItemSO =(VideoLessonItemSO) LessonManager.Instance.CurrentLesson.CurrenItem;

        m_RetryButton.onClick.AddListener(Retry);
        m_NextButton.onClick.AddListener(GoToNextItem);

        m_VideoFinishedTimer = TimerManager.Create(10f, GoToNextItem);

        m_videoPlayer.clip = currentVideoLessonItemSO.Mp4File;
        m_videoPlayer.loopPointReached += context => VideoFinished();
        m_videoPlayer.SetTargetAudioSource(0, AudioSources.instance.VoiceSource);

        m_videoPlayer.targetTexture.Release();

        TimerManager.Create(5, () =>
        {
            m_videoPlayer.Play();
        }).Start();

        
    }
    private void VideoFinished()
    {
        m_VideoFinishedTimer.Start();
    }
    private void GoToNextItem()
    {
        LessonManager.Instance.CurrentLesson.LoadNextItem();
    }
    private void Retry()
    {
        m_videoPlayer.Stop();
        m_videoPlayer.Play();
        m_VideoFinishedTimer.Stop();
    }

}
