using IndieStudio.EnglishTracingBook.Game;
using UnityEngine;

public class BaseTracingIslandOpener : MonoBehaviour, IIsland
{
    [SerializeField] private LessonSO[] m_CapitalLetters;
    [SerializeField] private AudioClip m_BGM;

    private void Start()
    {
        AudioSources.instance.PlayBackgroundMusic(m_BGM);
    }
    public void Perform()
    {
        int index = 0;

        for (int i = 0; i < m_CapitalLetters.Length; i++)
        {
            if (m_CapitalLetters[i].Completed)
                continue;
            index = i;
            
            LessonManager.Instance.SetLessons(m_CapitalLetters, index);
            return;
        }
        for (int i = 0; i < m_CapitalLetters.Length; i++)
        {
            m_CapitalLetters[i].Completed = false;
        }
        index = 0;
        LessonManager.Instance.SetLessons(m_CapitalLetters, index);
    }
}
