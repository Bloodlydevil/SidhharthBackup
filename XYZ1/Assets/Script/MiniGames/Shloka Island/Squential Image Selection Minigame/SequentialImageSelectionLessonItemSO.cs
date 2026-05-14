using TMPro;
using UnityEngine;

[CreateAssetMenu(
    fileName = "SequentialImageSelectionLessonItemSO",
    menuName = "ScriptableObjects/ShlokaLesson/SequentialImageSelectionLessonItemSO"
)]
public class SequentialImageSelectionLessonItemSO : LessonItemSO
{
    public override SceneType SceneToLoad => SceneType.SequentialImageSelection;

    [Header("Mode")]
    public bool isSecondImageRequired;

    [Header("Question Sequence")]
    public QuestionData[] questions;

    [Header("UI Sprites")]
    public Sprite background;
    public Sprite dialogueBoxBackground;

    [Header("Side Mascot Sprites")]
    public Sprite mascotQuestion;
    public Sprite mascotCorrect;

    [Header("Texts")]
    public string headingText;

    [Header("Audio")]
    public AudioClip BackGroundAudio;

    [Header("Text Styling")]
    public TMP_FontAsset headingFont;
    public TMP_FontAsset dialogueFont;

    [Header("Scenes to skip")]
    public int backwardSkip;
    public bool isPlatformer = false;

    [System.Serializable]
    public class QuestionData
    {
        public string questionDialogue;
        public AudioClip dialogueQuestionAudio;
        public Sprite secondQuestionMascot;
        public ImageOptionReactionData[] options;
    }

    [System.Serializable]
    public class ImageOptionReactionData
    {
        [Header("Option Core")]
        public Sprite optionSprite;
        public string ImageDescription;
        public bool isCorrect;
        [Tooltip("1 for 1st, 2 for 2nd, etc. 0 if incorrect")]
        public int orderIndex; 

        [Header("Option Feedback")]
        public AudioClip feedbackAudio;

        [Header("Secondary Character")]
        public Sprite secondarySprite;
        [Tooltip("Target size for the secondary sprite when this option is correctly selected")]
        public Vector2 secondarySpriteSize = new Vector2(400, 400); 
    }
}