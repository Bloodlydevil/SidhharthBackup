using MyThings.Timer;
using UnityEngine;

public class LessonEndMascot : MonoBehaviour
{
    [SerializeField] private Animation m_MascotAnimation;
    [SerializeField] private AnimationClip m_StartAnimation;
    [SerializeField] private AnimationClip m_EndAnimation;

    ITimer m_AnimationTimer;

    private void Awake()
    {
        m_AnimationTimer = TimerManager.Create(1f, () =>
        {
            gameObject.SetActive(false);
        });

        // Add clips to the Animation component
        if (!m_MascotAnimation.GetClip(m_StartAnimation.name))
            m_MascotAnimation.AddClip(m_StartAnimation, m_StartAnimation.name);

        if (!m_MascotAnimation.GetClip(m_EndAnimation.name))
            m_MascotAnimation.AddClip(m_EndAnimation, m_EndAnimation.name);
    }
    public void PlayStartAnimation()
    {
        gameObject.SetActive(true);
        m_MascotAnimation.clip = m_StartAnimation;
        m_MascotAnimation.Play();
    }
    public void PlayEndAnimation()
    {
        m_MascotAnimation.clip = m_EndAnimation;
        m_MascotAnimation.Play();
        m_AnimationTimer?.Start();
    }
}
