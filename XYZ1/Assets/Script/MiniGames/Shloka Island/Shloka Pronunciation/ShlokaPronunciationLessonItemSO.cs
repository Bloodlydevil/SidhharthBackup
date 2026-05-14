using TMPro;
using UnityEngine;

[CreateAssetMenu(
    fileName = "ShlokaPronunciationLessonItemSO",
    menuName = "ScriptableObjects/ShlokaLesson/PronunciationLessonItemSO"
)]
public class ShlokaPronunciationLessonItemSO : LessonItemSO
{
    public override SceneType SceneToLoad => SceneType.ShlokaPronunciation;

    [Header("Word Buttons")]
    public PronunciationWordData[] words;

    // [Header("Full Shloka Audio")]
    // public AudioClip slowPronunciation;
    // public AudioClip normalPronunciation;
    // public AudioClip singingPronunciation;

    [Header("UI Sprites")]
    public Sprite background;
    public Sprite shlokaPanelBackground;
    public Sprite mascotQuestion;
    public Sprite mascotCorrect;
    public Sprite dialogueBoxBackground;

    // [Header("Pronunciation Buttons")]
    // public Sprite slowButtonIcon;
    // public Sprite normalButtonIcon;
    // public Sprite singingButtonIcon;

    [Header("Texts")]
    public string headingText;
    public string mascotDialogue;
    public string mascotCorrectDialogue;

    [Header("Audio")]
    public AudioClip dialogueQuestionAudio;
    public AudioClip correctAudio;
    public AudioClip wrongAudio;
    public AudioClip BackGroundAudio;

    [Header("Text Styling")]
    public TMP_FontAsset headingFont;
    public TMP_FontAsset dialogueFont;

    public bool isPlatformer = false;
}

[System.Serializable]
public class PronunciationWordData
{
    public Sprite wordSprite;
    public AudioClip wordAudio;
}
