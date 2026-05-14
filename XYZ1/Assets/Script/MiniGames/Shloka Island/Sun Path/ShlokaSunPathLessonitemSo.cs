using UnityEngine;
using TMPro;
using NUnit.Framework;

[CreateAssetMenu(
    fileName = "ShlokaSunPathLessonItemSO",
    menuName = "ScriptableObjects/ShlokaLesson/SunPathLessonItemSO"
)]
public class ShlokaSunPathLessonItemSO : LessonItemSO
{
    public override SceneType SceneToLoad => SceneType.FollowPath;
    [Header("Backgrounds")]
    public SunPathData[] sunPathData;

    [Header("UI")]
    public Sprite dialogueBoxBackground;
    public Sprite mascotIdleSprite;
    public Sprite mascotCompleteSprite;
    public Sprite startBackground;
    public Sprite sunSprite;


    [Header("Texts")]
    public string headingText;
    public string startDialogue;
    public string completeDialogue;
    public TMP_FontAsset headingFont;
    public TMP_FontAsset dialogueFont;

    [Header("Audio")]
    public AudioClip questionAudio;
    public AudioClip completeAudio;
    public AudioClip BackGroundAudio;

    [Header("Scenes to skip")]
    public int backwardSkip; // How many scenes need to be jumped backward
    public bool isPlatformer = false;
    public int sceneToLoad = 1;
    
    [System.Serializable]
    public class SunPathData
    {
        public Sprite background;

        [UnityEngine.Range(0f, 1f)]
        public float backgroundThreshold;
    }
}
