using TMPro;
using UnityEngine;

[CreateAssetMenu(
    fileName = "ShlokaCorrectOrderLessonItemSO",
    menuName = "ScriptableObjects/ShlokaLesson/CorrectOrderLessonItemSO"
)]
public class ShlokaCorrectOrderLessonItemSO : LessonItemSO
{
    public override SceneType SceneToLoad => SceneType.ShlokaCorrectOrder;

    [Header("Sentence Data")]
    public WordData[] word;   // Correct order is the array order

    [Header("UI Sprites")]
    public Sprite background;
    public Sprite dialogueBoxBackground;
    public Sprite mascotQuestion;
    public Sprite mascotCorrect;
    public Sprite dragContainerBackground;

    [Header("Texts")]
    public string headingText;
    public string questionDialogue;
    public string correctDialogue;
    public string wrongDialogue;

    [Header("Audio")]
    public AudioClip dialogueQuestionAudio;
    public AudioClip correctAudio;
    public AudioClip wrongAudio;
    public AudioClip BackGroundAudio;

    [Header("Text Styling")]
    public TMP_FontAsset headingFont;
    public TMP_FontAsset dialogueFont;

    [Header("Scenes to skip")]
    public int backwardSkip; // How many scenes need to be jumped backward
    public bool isPlatformer = false;

    [System.Serializable]
    public class WordData
    {
        public Sprite wordSprite;
        public AudioClip wordAudio;
    }
}
