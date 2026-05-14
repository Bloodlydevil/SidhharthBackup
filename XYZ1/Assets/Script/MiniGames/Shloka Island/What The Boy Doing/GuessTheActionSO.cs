using UnityEngine;
using TMPro;

[CreateAssetMenu(
    fileName = "GuessTheActionLessonItem",
    menuName = "ScriptableObjects/ShlokaLesson/GuessTheActionLessonItemSO"
)]
public class GuessTheActionLessonItemSO : LessonItemSO
{
    public override SceneType SceneToLoad => SceneType.GuessTheAction;

    [Header("Questions")]
    public QuestionData[] questions;

    [Header("UI")]
    public Sprite background;

    [Header("Text")]
    public string headingText;
    public TMP_FontAsset headingFont;
    // public TMP_FontAsset dialogueFont;

    [Header("Audio")]
    public AudioClip questionAudio;
    public AudioClip correctAudio;
    public AudioClip wrongAudio;
    public AudioClip backGroundAudio;

    [Header("Scenes to skip")]
    public int backwardSkip;

    [System.Serializable]
    public class QuestionData
    {
        [Header("Action")]
        public Sprite actionSprite;

        [Header("Options")]
        public OptionData[] options;
    }

    [System.Serializable]
    public class OptionData
    {
        public Sprite optionSprite;
        public string optionText;
        public bool isCorrect;

        [Header("Feedback")]
        public string feedbackDialogue;

        [Header("Feedback Audio")]
        public AudioClip feedbackAudio;
    }
}
