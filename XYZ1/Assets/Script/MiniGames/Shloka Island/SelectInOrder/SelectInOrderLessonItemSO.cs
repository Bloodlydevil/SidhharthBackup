using UnityEngine;
using TMPro;

[CreateAssetMenu(fileName = "SelectInOrderLessonItemSO", menuName = "ScriptableObjects/ShlokaLesson/SelectInOrderLessonItemSO")]
public class SelectInOrderLessonItemSO : LessonItemSO
{
    public override SceneType SceneToLoad => SceneType.SelectInOrder;

    [Header("Options Data")]
    public OptionsData[] options;

    [Header("UI")]
    public Sprite background;
    public Sprite mascotInitial;
    public Sprite mascotFinal;

    [Header("Text")]
    public string headingText;
    public TMP_FontAsset headingFont;

    [Header("Audio")]
    public AudioClip QuestionAudio;
    public AudioClip BackGroundAudio;
    public AudioClip flashAudio;

    [Header("Scenes")]
    public int backwardSkip; // How many scenes need to be jumped backward
    public bool isPlatformer = false;
    public int sceneToLoad = 1;

    [System.Serializable]
    public class OptionsData
    {
        public Sprite optionSprite;
        public bool isActive = false;

        [Header("Feedback")]
        public string feedbackDialogue;

        [Header("Feedback Audio")]
        public AudioClip feedbackAudio;
        public AudioClip optionTapAudio;
    }
}
