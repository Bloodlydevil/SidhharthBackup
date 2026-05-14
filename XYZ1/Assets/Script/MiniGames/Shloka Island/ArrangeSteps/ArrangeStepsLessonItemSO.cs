using UnityEngine;


[CreateAssetMenu(fileName = "ArrangeStepsLessonItem", menuName = "ScriptableObjects/ShlokaLesson/ArrangeSteps")]
public class ArrangeStepsLessonItemSO : LessonItemSO
{
    public override SceneType SceneToLoad => SceneType.ArrangeSteps;

    [Header("UI")]
    public Sprite background;
    public string headingTitle;

    [Header("Audio")]
    public AudioClip backGroundAudio;
    public AudioClip sucessAudio;
    public AudioClip failAudio;
    public AudioClip gameCompleteAudio;
    public AudioClip questionAudio;

    [Header("Steps Data")]
    public StepsData[] steps;

    [Header("Scenes")]
    public int backwardSkip; // How many scenes need to be jumped backward
    public bool isPlatformer = false;
    public int sceneToLoad = 1;
}

[System.Serializable]
public class StepsData
{
    public Sprite stepSprite;
    public string stepName;
    public int stepNumber;
}
