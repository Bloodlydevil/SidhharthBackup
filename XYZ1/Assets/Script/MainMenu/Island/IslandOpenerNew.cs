using UnityEngine;

public class IslandOpenerNew : MonoBehaviour, IIsland
{
    [SerializeField] private LessonSO[] m_lessonSOs;

    public LessonSO[] Lessons => m_lessonSOs;

    public void Perform()
    {
        if (m_lessonSOs == null || m_lessonSOs.Length == 0)
            return;

        for (int i = 0; i < m_lessonSOs.Length; i++)
        {
            m_lessonSOs[i].ResetLesson();
        }

        int resumeIndex = 0;
        bool allCompleted = true;

        // Resume from first unfinished lesson
        for (int i = 0; i < m_lessonSOs.Length; i++)
        {
            if (!m_lessonSOs[i].Completed)
            {
                resumeIndex = i;
                allCompleted = false;
                break;
            }
        }

        // If all lessons completed, restart from beginning
        if (allCompleted)
            resumeIndex = 0;

        LessonManager.Instance.SetLessons(m_lessonSOs, resumeIndex);
    }

    public int lessonItem => m_lessonSOs.Length;
}
