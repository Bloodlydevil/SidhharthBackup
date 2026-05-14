using TMPro;
using UnityEngine;

[CreateAssetMenu(
    fileName = "ShlokaListeningLessonItemSO",
    menuName = "ScriptableObjects/ShlokaLesson/ListeningLessonItemSO"
)]
public class ShlokaListeningLessonItemSO : LessonItemSO
{
    public override SceneType SceneToLoad => SceneType.ShlokaListeningLesson;

    [Header("Sentence Data")]
    public ListeningWordData[] sentenceWords;

    [Header("UI Sprites")]
    public Sprite background;
    public Sprite dialogueBoxBackground;
    public Sprite mascotQuestion;
    public Sprite mascotCorrect;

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
}

[System.Serializable]
public class ListeningWordData
{
    public Sprite wordSprite;
    public AudioClip wordVoice;
}
