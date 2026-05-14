using TMPro;
using UnityEngine;

[CreateAssetMenu(
    fileName = "BurnFeelingLessonItemSO",
    menuName = "ScriptableObjects/ShlokaLesson/BurnFeelingLessonItemSO"
)]
public class BurnFeelingLessonItemSO : LessonItemSO
{
    public override SceneType SceneToLoad => SceneType.BurnFeeling;

    [Header("Feelings")]
    public FeelingData[] feelings;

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
    public AudioClip BackGroundAudio;

    [Header("Scenes")]
    public int backwardSkip;
    public bool isPlatformer = false;
    public int sceneToLoad = 1;

    [System.Serializable]
    public class FeelingData
    {
        public Sprite bubbleSprite;
        public bool isCorrect;

        [Header("Feedback")]
        public AudioClip feedbackAudio;
    }
}
