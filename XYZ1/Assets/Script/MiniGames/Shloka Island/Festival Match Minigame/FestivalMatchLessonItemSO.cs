using TMPro;
using UnityEngine;

[CreateAssetMenu(
    fileName = "FestivalMatchLessonItemSO",
    menuName = "ScriptableObjects/ShlokaLesson/FestivalMatchLessonItemSO"
)]
public class FestivalMatchLessonItemSO : LessonItemSO
{
    public override SceneType SceneToLoad => SceneType.FestivalMatch;
    [Header("Cards")]
    public FestivalCardData[] cards;

    [Header("UI")]
    public Sprite background;
    public Sprite dialogueBoxBackground;
    public Sprite mascotIdle;
    public Sprite mascotCorrect;

    [Header("Texts")]
    public string headingText;
    public string questionDialogueText;
    public string correctDialogue;
    public string wrongDialogue;
    public TMP_FontAsset headingFont;
    public TMP_FontAsset dialogueFont;

    [Header("Audio")]
    public AudioClip questionDialogueAudio;
    public AudioClip correctDialogueAudio;
    public AudioClip wrongDialogueAudio;
    public AudioClip BackGroundAudio;

    [Header("Scenes")]
    public int backwardSkip; // How many scenes need to be jumped backward
    public bool isPlatformer = false;
    public int sceneToLoad = 1;
}

[System.Serializable]
public class FestivalCardData
{
    public Sprite cardSprite;
    public bool isCorrect;
}
