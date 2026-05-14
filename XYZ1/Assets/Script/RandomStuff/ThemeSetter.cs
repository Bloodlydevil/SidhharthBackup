using IndieStudio.EnglishTracingBook.Game;
using MyThings.Timer;
using UnityEngine;
using UnityEngine.UI;

public class ThemeSetter : MonoBehaviour
{
    [SerializeField] private Animation m_BoardAniamtion;
    [SerializeField] private AnimationClip m_BoardStartClip;
    [SerializeField] private AnimationClip m_BoardEndClip;
    [SerializeField] private Animation m_MascotAnimation;
    [SerializeField] private AnimationClip m_MascotStartClip;
    [SerializeField] private AnimationClip m_MascotEndClip;
    [SerializeField] private GameObject m_Mascot;
    [SerializeField] private GameObject m_Board;
    [SerializeField] private Image m_ObjectShowPlace;
    [SerializeField] private TextTyper m_Discription;
    [SerializeField] private AudioClip m_BGM;

    public MascotFaceHandler MascotFaceHandler;

    private void PlayMascot(AnimationClip clip)
    {
        m_MascotAnimation.clip = clip;
        m_MascotAnimation.Play();
    }

    private void PlayBoard(AnimationClip clip)
    {
        m_BoardAniamtion.clip = clip;
        m_BoardAniamtion.Play();
    }
    private void TraceEnd_Start()
    {
        if (SceneHandler.IsSceneChanging) return;

        PlayMascot(m_MascotStartClip);
        PlayBoard(m_BoardStartClip);
        TimerManager.Create(1, () =>
        {
            GuidedTraceEnd_Start();
        }).Start();
    }
    private void TraceEnd_End()
    {
        if (SceneHandler.IsSceneChanging) return;
        if (m_Discription == null || !m_Discription.gameObject) return;

        PlayMascot(m_MascotEndClip);
        PlayBoard(m_BoardEndClip);
        m_Discription.UnwriteText();
    }
    private void GuidedTraceEnd_Start()
    {
        if (SceneHandler.IsSceneChanging) return;

        var tracingItem = (TracingLessonItemSO)LessonManager.Instance.CurrentLesson.CurrenItem;
        m_ObjectShowPlace.sprite = tracingItem.picture;
        m_Discription.SetText(tracingItem.ShowText);
        m_Discription.TotalRevealTime = tracingItem.AudioClip.length - 2;
        m_ObjectShowPlace.enabled = true;
        AudioSources.instance.PlayAudioClip(tracingItem.AudioClip);
    }
    private void GuidedTraceEnd_End()
    {
        if (SceneHandler.IsSceneChanging) return;
        if (m_Discription == null || !m_Discription.gameObject) return;
        
        m_Discription.UnwriteText();
    }
    public void PlayBackground()
    {
        AudioSources.instance.PlayBackgroundMusic(m_BGM);
    }

    public void SetforQuiz()
    {
        m_Mascot.SetActive(false);
        m_Board.SetActive(false);
        PlayBackground();
    }
    
    public void TracingEnd(bool Guided)
    {
        if (SceneHandler.IsSceneChanging) return;

        if (Guided)
            GuidedTraceEnd_End();
        else
            TraceEnd_End();
    }
    public void TracingStart(bool Guided)
    {
        if (SceneHandler.IsSceneChanging) return;

        if (Guided)
        {
            MascotFaceHandler.GuidedTracingComplete();
            GuidedTraceEnd_Start();
        }
        else
        {
            MascotFaceHandler.UnGuidedTracingComplete();
            TraceEnd_Start();
        }
    }
}
