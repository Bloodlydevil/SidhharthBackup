using MyThings.Extension;
using UnityEngine;

[CreateAssetMenu(fileName = "New Lesson", menuName = "ScriptableObjects/Lesson")]
public class LessonSO : ScriptableObject
{

    [SerializeField] private int m_currentIndex = 0;

    [Header("Festival Lock")]
    [SerializeField] private bool useFestivalLock;
    [SerializeField] private string festivalId;

    private bool? m_completed;

    public string LessonName; // Name of the lesson

    public SceneType OnAllLessonFinisedScene;

    public LessonItemSO[] LessonItems;

    public LessonItemSO CurrenItem => LessonItems[m_currentIndex];
    public bool UseFestivalLock => useFestivalLock;
    public string FestivalId => festivalId;

    public bool Completed
    {
        get
        {
            if (!m_completed.HasValue)
                m_completed = PlayerPrefs.GetInt(LessonName, 0) == 1;
            return m_completed.Value;
        }
        set 
        {
            // Update the memory variable
            m_completed = value; 
            
            // Update the save file
            PlayerPrefs.SetInt(LessonName, value ? 1 : 0);
            PlayerPrefs.Save(); //Force save immediately
        }
    }
    public void LoadLesson()
    {
        ResetLesson();
        LessonItems[m_currentIndex].LoadThisLevel(LessonItems[m_currentIndex].transiton);
    }
    public void ResetLesson()
    {
        m_currentIndex = 0;
    }
    public LessonItemSO GetNextItem(int offset=0)
    {
        int nextIndex = m_currentIndex + LessonItems[m_currentIndex].NextLessonOffset + offset;
        if (nextIndex >= 0 && nextIndex < LessonItems.Length)
        {
            return LessonItems[nextIndex];
        }
        return null; // No more items or invalid index
    }
    public void LoadNextItem(int offset=0,TransitionType transition=TransitionType.NULL)
    {
        var oldLesson = LessonItems[m_currentIndex];
        m_currentIndex += LessonItems[m_currentIndex].NextLessonOffset + offset;
        oldLesson.End();
        if (m_currentIndex < LessonItems.Length && m_currentIndex > -1)
        {
            if (transition == TransitionType.NULL)
                LessonItems[m_currentIndex].LoadThisLevel(LessonItems[m_currentIndex].transiton);
            else
                LessonItems[m_currentIndex].LoadThisLevel(transition);
        }
        else
        {
            LessonManager.Instance.NextLesson();
        }
    }
    public int GetIndex(LessonItemSO item)
    {
        for (int i = 0; i < LessonItems.Length; i++)
        {
            if (LessonItems[i] == item)
            {
                return i;
            }
        }
        Debug.LogError("LessonItem not found in LessonItems array.");
        return -1; // Or throw an exception based on your error handling strategy
    }
    public int GetDifference(LessonItemSO Current,LessonItemSO Target)
    {
        int currentIndex = GetIndex(Current);
        int targetIndex = GetIndex(Target);
        if(currentIndex==-1||targetIndex==-1)
        {
            Debug.LogError("Current or Target LessonItem not found in LessonItems array.");
            return 0; // Or throw an exception based on your error handling strategy
        }
        return targetIndex - currentIndex;
    }
}
