using TMPro;
using UnityEngine;

[CreateAssetMenu(
    fileName = "ShlokaGrowPlantLessonItemSO",
    menuName = "ScriptableObjects/ShlokaLesson/GrowPlantLessonItemSO"
)]
public class ShlokaGrowPlantLessonItemSO : LessonItemSO
{
    // Enum to define the type of tool we are dealing with
    public enum GrowToolType
    {
        Water,
        Fertilizer,
        Sun,
        Milk, 
        Food,
        Steps,
        Flag,
        Fire,
    }

    
    public override SceneType SceneToLoad => SceneType.ShlokaGrowPlant;
    
    [Header("Ground")]
    public bool isGroundNeeded;

    [Header("Timing")]
    public float holdDuration;

    [Header("UI Sprites")]
    public GrowToolVisual[] toolVisuals;
    public Sprite background;
    public Sprite dialogueBoxBackground;

    [Header("Side Mascot Sprites")]
    public Sprite mascotQuestion;
    public Sprite mascotCorrect;

    [Header("Texts")]
    public string headingText;
    public string instructionText;
    public string correctText;

    [Header("Audio")]
    public AudioClip instructionAudio;
    public AudioClip correctAudio;
    public AudioClip wrongAudio;
    public AudioClip BackGroundAudio;
    
    [Header("Text Styling")]
    public TMP_FontAsset headingFont;
    public TMP_FontAsset dialogueFont;

    [Header("Scenes to skip")]
    public int backwardSkip; // How many scenes need to be jumped backward

    [Header("Growth Steps")]
    public GrowStepData[] steps;


    [Header("Progress Mode")]
    public bool useProgressMode;
    public Sprite progressBarBackground;
    public int totalStages;

    public bool isPlatformer = false;
    public int sceneToLoad = 0;

    [System.Serializable]
    public class GrowStepData
    {
        [Header("Required Tool")]
        public GrowToolType requiredTool;

        [Header("Growth Sprites")]
        public Sprite currentSprite;
        public Sprite nextSprite;
        public Vector2 imageSize;

        [Header("Particles")]
        public ParticleSystem particlePrefab; // null for Sun

        [Header("Feedback Audio")]
        public AudioClip loopFeedbackAudio; // Holding Sound
        public AudioClip taskCompleteFeedbackAudio; // Growth Complete Sound
    }

    [System.Serializable]
    public class GrowToolVisual
    {
        public GrowToolType toolType;
        public Sprite toolSprite;
        public Sprite whiteSilhouette;
    }
}
