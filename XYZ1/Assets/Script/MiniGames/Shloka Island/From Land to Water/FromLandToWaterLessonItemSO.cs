using UnityEngine;
using TMPro;

[CreateAssetMenu(
    fileName = "FromLandToWaterLessonItemSO",
    menuName = "ScriptableObjects/ShlokaLesson/FromLandToWaterLessonItemSO"
)]
public class FromLandToWaterLessonItemSO : LessonItemSO
{
    public override SceneType SceneToLoad => SceneType.FromLandToWater;
    [Header("Path Data")]
    public PathData[] paths;

    [Header("UI")]
    public Sprite background;
    public Sprite correctBackground;
    public Sprite dialogueBoxBackground;
    public Sprite mascotNormal;
    public Sprite mascotCorrect;
    public Sprite mascotWrong;
    public Sprite arrowSprite;

    [Header("Character Sprites")]
    public Sprite initialCharacterSprite;
    public Sprite correctCharacterSprite;
    public bool isCharacterRequired = true;

    [Header("Text")]
    public string headingText;
    public string dialogueText;
    public TMP_FontAsset headingFont;
    public TMP_FontAsset dialogueFont;

    [Header("Audio")]
    public AudioClip questionAudio;
    public AudioClip correctAudio;
    public AudioClip wrongAudio;
    public AudioClip BackGroundAudio;

    public bool isPlatformer = false;
    public int sceneToLoad = 1;

    [System.Serializable]
    public class PathData
    {
        public int spawnPointIndex;
        public float arrowRotationZ;
        public bool isCorrect;

        [Header("Feedback")]
        public string feedbackDialogue;
        public AudioClip feedbackAudio;
    }
}