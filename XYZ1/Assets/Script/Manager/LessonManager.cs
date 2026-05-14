using MyThings.ExtendableClass;
using UnityEngine;

public class LessonManager : Singleton_C<LessonManager>
{
    int m_CurrentLessonIndex = 0;

    [SerializeField] private LessonSO[] m_Lessons;

    [field:SerializeField]public LessonSO CurrentLesson { get; private set; }


    private void SetCurrentLesson(LessonSO lesson, bool changeScene = true)
    {
        CurrentLesson = lesson;

        if (!changeScene) return;

        CurrentLesson.LoadLesson();
    }

    public void SetLessons(LessonSO[] Lessons,int index)
    {
        m_Lessons = Lessons;
        m_CurrentLessonIndex = index;
        SetCurrentLesson(m_Lessons[m_CurrentLessonIndex]);
    }

    public void NextLesson()
    {
        var scene = m_Lessons[m_CurrentLessonIndex].OnAllLessonFinisedScene;
        m_Lessons[m_CurrentLessonIndex++].Completed = true;
        bool completedAll = false;
        if (m_CurrentLessonIndex >= m_Lessons.Length)
        {
            completedAll = true;
            m_CurrentLessonIndex = 0;
        }
        SetCurrentLesson(m_Lessons[m_CurrentLessonIndex],!completedAll);
        if(completedAll)
            SceneHandler.Instance.LoadLevel((int)scene,TransitionType.Bubble);
    }
    public void PreviousLesson()
    {
        var scene = m_Lessons[m_CurrentLessonIndex].OnAllLessonFinisedScene;
        m_CurrentLessonIndex--;
        if(m_CurrentLessonIndex < 0)
        {
            Debug.LogError("No Previous Lesson");
            SceneHandler.Instance.LoadLevel((int)scene, TransitionType.Bubble);
        }
        else
        {
            SetCurrentLesson(m_Lessons[m_CurrentLessonIndex]);
        }
    }
}