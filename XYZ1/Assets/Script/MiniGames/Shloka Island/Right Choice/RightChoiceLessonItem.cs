using UnityEngine;
using TMPro;

[CreateAssetMenu(
    fileName = "RightChoiceItemSO",
    menuName = "ScriptableObjects/ShlokaLesson/RightChoice"
)]

public class RightChoiceLessonItem : LessonItemSO
{
    public override SceneType SceneToLoad => SceneType.RightChoice;

    [Header("Background")]
    public Sprite normalBackground;

    [Header("Title")]
    public string titleText;

    [Header("Text Styling")]
    public TMP_FontAsset headingFont;
    public TMP_FontAsset dialogueFont;

    [Header("Main Mascot Image")]
    public Sprite mainMascot;
 
    [Header("Audio")]
    public AudioClip dialogueQuestionAudio;
    public AudioClip BackGroundAudio;
    public AudioClip correctAudio;
    public AudioClip wrongAudio;

    [Header("Other Sprites")]
    public Sprite rightIcon;
    public Sprite wrongIcon;

    [Header("Choices Data")]
    public ImageChoicesData[] choicesData;

    [Header("Scenes to skip")]
    public int backwardSkip;
    public bool isPlatformer = false;
    public int sceneToLoad;

    [System.Serializable]
    public class ImageChoicesData
    {
        public Sprite optionSprite;
        public string imageDescription;
        public bool isCorrect;
        public Sprite feedbackMascot;
        public AudioClip feedbackAudio;
    }
}
