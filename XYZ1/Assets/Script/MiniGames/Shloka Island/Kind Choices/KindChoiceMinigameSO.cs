using UnityEngine;
using TMPro;

[CreateAssetMenu(
    fileName = "KindChoiceLessonItem",
    menuName = "ScriptableObjects/ShlokaLesson/KindChoiceLessonItemSO"
)]
public class KindChoiceLessonItemSO : LessonItemSO
{
    public override SceneType SceneToLoad => SceneType.KindChoice;

    [Header("Questions")]
    public QuestionData[] questions;

    [Header("UI")]
    public Sprite background;
    public Sprite dialogueBoxBackground;
    public Sprite mascotNormal;
    public Sprite mascotCorrect;
    public Sprite correctIcon;
    public Sprite wrongIcon;

    [Header("Text")]
    public string headingText;
    public TMP_FontAsset headingFont;
    public TMP_FontAsset dialogueFont;

    [Header("Audio")]
    public AudioClip questionAudio;
    public AudioClip backGroundAudio;

    [Header("Scenes to skip")]
    public int backwardSkip; // How many scenes need to be jumped backward

    [System.Serializable]
    public class QuestionData
    {
        [Header("Options")]
        public OptionData[] options;
    }

    [System.Serializable]
    public class OptionData
    {
        public Sprite displaySprite;
        public bool isCorrect;

        [Header("Feedback")]
        public string feedbackDialogue;
        public AudioClip feedbackAudio;
    }
}
