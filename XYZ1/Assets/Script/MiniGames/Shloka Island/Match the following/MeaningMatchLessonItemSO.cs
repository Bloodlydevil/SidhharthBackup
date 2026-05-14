using UnityEngine;
using TMPro;

[CreateAssetMenu(
    fileName = "MeaningMatchLessonItem",
    menuName = "ScriptableObjects/ShlokaLesson/MeaningMatchLessonItemSO"
)]
public class MeaningMatchLessonItemSO : LessonItemSO
{
    public override SceneType SceneToLoad => SceneType.MeaningMatch;

    [Header("Match Data")]
    public MeaningMatchData[] matchData;

    [Header("UI")]
    public Sprite background;
    public Sprite dialogueBoxBackground;
    public Sprite mascotNormal;
    public Sprite mascotCorrect;
    public Sprite mascotWrong;

    [Header("Text")]
    public string headingText;
    public string questionDialogue;
    public string correctDialogue;
    public string wrongDialogue;

    public TMP_FontAsset headingFont;
    public TMP_FontAsset dialogueFont;

    [Header("Audio")]
    public AudioClip questionAudio;
    public AudioClip correctAudio;
    public AudioClip wrongAudio;
    public AudioClip backgroundAudio;

    [Header("Scenes to skip")]
    public int backwardSkip;

    public bool isPlatformer = false;
    public int sceneToLoad = 0;

    [System.Serializable]
    public class MeaningMatchData
    {
        [Header("Matching")]
        public int matchId;

        [Header("Left Side")]
        public Sprite leftSprite;

        [Header("Right Side")]
        public Sprite rightSprite;
    }
}
