using TMPro;
using UnityEngine;

[CreateAssetMenu(
    fileName = "DressUpLessonItemSO",
    menuName = "ScriptableObjects/ShlokaLesson/DressUpLessonItemSO"
)]
public class DressUpLessonItemSO : LessonItemSO
{
    public enum DressItemType
    {
        Hair,
        Face,
        Top,
        Bottom,
        Feet
    }

    public override SceneType SceneToLoad => SceneType.DressUp;

    [Header("UI Sprites")]
    public Sprite background;
    public Sprite dialogueBoxBackground;

    [Header("Side Mascot Sprites")]
    public Sprite mascotQuestion;
    public Sprite mascotCorrect;

    [Header("Texts")]
    public string headingText;
    public string instructionText;
    public string correctText;

    [Header("Font")]
    public TMP_FontAsset headingFont;
    public TMP_FontAsset dialogueFont;

    [Header("Audio")]
    public AudioClip instructionAudio;
    public AudioClip correctAudio;
    public AudioClip wrongAudio;
    public AudioClip backgroundAudio;

    [Header("Scenes")]
    public int backwardSkip; // How many scenes need to be jumped backward
    public bool isPlatformer = false;
    public int sceneToLoad = 1;

    [Header("Dress Items")]
    public DressItemData[] dressItems;
    public Sprite characterSprite; // The base sprite of the character/object

    [System.Serializable]
    public class DressItemData
    {
        public DressItemType itemType;

        [Header("Right Grid")]
        public Sprite rightGridSprite;

        [Header("Character Visual")]
        public Sprite characterSprite;
    }
}
