using TMPro;
using UnityEngine;

[CreateAssetMenu(
    fileName = "ShlokaImageSelectionLessonItemSO",
    menuName = "ScriptableObjects/ShlokaLesson/ImageSelectionLessonItemSO"
)]
public class ShlokaImageSelectionLessonItemSO : LessonItemSO
{
    public override SceneType SceneToLoad => SceneType.ShlokaImageSelection;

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
    public int backwardSkip; // How many scenes need to be jumped backward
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
        [Header("Option")]
        public Sprite optionSprite;
        public string Imagedescription;
        public bool isCorrect;

        [Header("Option Feedback")]
        public string feedbackDialogue;
        public AudioClip feedbackAudio;

        [Header("Secondary Character Reaction")]
        public Sprite secondarySprite;
    }
}
