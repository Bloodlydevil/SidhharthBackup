using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PreTracingIslandOpener : MonoBehaviour , IIsland
{
    [SerializeField] private LessonSO[] m_lessonSOs;
    [SerializeField] private TextAsset festivalJson;
    private Button m_islandButton;

    private void Awake()
    {
        m_islandButton = GetComponent<Button>();
    }
    private void OnEnable()
    {
        StartCoroutine(WaitAndCheckLock());
    }

    private IEnumerator WaitAndCheckLock()
    {
        yield return new WaitForEndOfFrame();
        CheckIslandLockStatus();
    }
    
    private void CheckIslandLockStatus()
    {
        if (m_islandButton == null || m_lessonSOs.Length == 0) return;
        if (!FestivalLogic.HasInstance) return;

        LessonSO firstLesson = m_lessonSOs[0];

        if (firstLesson.UseFestivalLock)
        {
            // Disables the click if the date hasn't arrived
            m_islandButton.interactable = FestivalLogic.Instance.HasFestivalStarted(firstLesson.FestivalId);
        }
    }

    public void Perform()
    {
        LessonManager.Instance.SetLessons(m_lessonSOs,0);
    }
    
    public LessonSO[] Lessons => m_lessonSOs;
    public int lessonItem => m_lessonSOs.Length;
}
