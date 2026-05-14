using TMPro;
using UnityEngine;

[CreateAssetMenu(
    fileName = "ImageSelectionNewLessonItemSO",
    menuName = "ScriptableObjects/ShlokaLesson/ImageSelectionNewLessonItemSO"
)]
public class ImageSelectionNewLessonItemSO : LessonItemSO
{
    public override SceneType SceneToLoad => SceneType.ImageSelectionNew;

    [Header("Options")]
    public ImageOptionData[] options;

    [Header("Background")]
    public Sprite normalBackground;

    [Header("Title")]
    public string titleText;
    [Header("Audio")]
    public AudioClip dialogueQuestionAudio;
    public AudioClip BackGroundAudio;

    [Header("Text Styling")]
    public TMP_FontAsset headingFont;
    public TMP_FontAsset dialogueFont;

    [Header("Scenes to skip")]
    public int backwardSkip;
    public bool isPlatformer;

    [System.Serializable]
    public class ImageOptionData
    {
        public Sprite optionSprite;
        public string imageDescription;
        public bool isCorrect;

        public Sprite feedbackBackground;
        public AudioClip feedbackAudio;
    }
}
