using TMPro;
using UnityEngine;

[CreateAssetMenu(
    fileName = "ShlokaStoryLessonItemSO",
    menuName = "ScriptableObjects/ShlokaLesson/StoryLessonItemSO"
)]
public class ShlokaStoryLessonItemSO : LessonItemSO
{
    public override SceneType SceneToLoad => SceneType.ShlokaStory;

    [Header("Story Steps")]
    public StoryStepData[] steps;

    [Header("UI Sprites")]
    public Sprite background;
    public Sprite dialogueBoxBackground;
    public Sprite sideMascot;         // Side mascot

    [Header("Texts")]
    public string headingText;
    public TMP_FontAsset headingFont;
    public TMP_FontAsset dialogueFont;

    [Header("Scenes to skip")]
    public int backwardSkip; // How many scenes need to be jumped backward

    [Header("Shake Interaction")]
    public bool isShakeEnabled;
    public float shakeIntensity = 2.5f;

    public AudioClip BackGroundAudio;

    
    [System.Serializable]
    public class StoryStepData
    {
        public Sprite storySprite;        // middle character
        public string dialogueText;
        public AudioClip dialogueAudio;
    }
}
