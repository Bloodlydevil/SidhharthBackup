using MyThings.Job_System;
using System;
using UnityEngine;

public class SyncPlayer : MonoBehaviour
{
    public AudioSource audioSource;

    private SyncAudio m_SyncAudio;

    private IJob m_UpdateJob;

    private int m_TextID;

    public event Action<string> OnAudioPlayed;
    public event Action OnAudioFinished;

    private void Start()
    {
        m_UpdateJob = JobSystem.CreateJob(Upt, true);
    }

    public void Play(SyncAudio SyncAudio)
    {
        m_SyncAudio = SyncAudio;

        audioSource.clip = m_SyncAudio.AudioClip;

        audioSource.Play();

        m_UpdateJob.Start();

        m_TextID = 0;
    }

    private void Upt(float time)
    {
        if (audioSource.time >= m_SyncAudio.SyncTexts[m_TextID].TimeStamp)
        {
            OnAudioPlayed?.Invoke(m_SyncAudio.SyncTexts[m_TextID++].Text);
        }
        if (m_TextID >= m_SyncAudio.SyncTexts.Length)
        {
            m_UpdateJob.Stop();
            OnAudioFinished?.Invoke();
            return;
        }
    }
}
