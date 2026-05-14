using UnityEngine;

/// <summary>
/// This Is The Base Lesson Item That All The Lesson Item Must Derive To Work Properly
/// </summary>
public class LessonItemSO : ScriptableObject
{
    private TransitionType StoredtransitionType;

    public virtual SceneType SceneToLoad { get; }

    public TransitionType transiton;

    [HideInInspector] public int NextLessonOffset = 1; // How many lesson item to skip to get the next lesson item, default is 1 (the next one)

    private void Awake()
    {
        StoredtransitionType = transiton;
    }


    public void AddToNextLessonOffset(int LessonOffset)
    {
        NextLessonOffset += LessonOffset;
    }

    public void LoadThisLevel(TransitionType type)
    {
        SceneHandler.Instance.LoadLevel((int)SceneToLoad, type);
    }
    public void End()
    {
        NextLessonOffset = 1;
        transiton = StoredtransitionType;
    }
}
