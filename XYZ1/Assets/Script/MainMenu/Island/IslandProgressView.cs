using UnityEngine;
using UnityEngine.UI;

public class IslandProgressView : MonoBehaviour
{

    [Header("Visuals")]
    [SerializeField] private Image blackOverlay; 
    // Island sprite black, Image Type = Filled

    PreTracingIslandOpener opener;
    private LessonSO[] lessons;
    private const int MAX_STAGE = 4;

    private void OnEnable()
    {
        opener = GetComponent<PreTracingIslandOpener>();
        blackOverlay.fillAmount = 1f;
        Refresh();
    }

    public void Refresh()
    {
        lessons = opener.Lessons;
        if (lessons == null || lessons.Length == 0 || blackOverlay == null)
            return;

        int completedCount = 0;

        for (int i = 0; i < lessons.Length; i++)
        {
            if (lessons[i] == null)
                continue;

            bool completed = PlayerPrefs.GetInt(lessons[i].LessonName, 0) == 1;

            if (completed)
                completedCount++;
        }

        float progress = (float)completedCount / lessons.Length;

        blackOverlay.fillAmount = 1f - progress;
    }
}
