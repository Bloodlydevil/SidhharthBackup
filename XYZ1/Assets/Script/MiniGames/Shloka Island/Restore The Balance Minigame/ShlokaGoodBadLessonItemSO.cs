using TMPro;
using UnityEngine;

[CreateAssetMenu(
    fileName = "ShlokaGoodBadLessonItemSO",
    menuName = "ScriptableObjects/ShlokaLesson/GoodBadLessonItemSO"
)]
public class ShlokaGoodBadLessonItemSO : LessonItemSO
{
    public override SceneType SceneToLoad => SceneType.ShlokaGoodBad;

    public enum CardType
    {
        Good,
        Bad
    }

    [Header("Cards")]
    public CardData[] cards;

    [Header("Round Settings")]
    public int cardsPerSide;

    [Header("UI Sprites")]
    public Sprite background;
    public Sprite dialogueBoxBackground;

    // [Header("Side Mascot Sprites")]
    // public Sprite mascotQuestion;
    // // public Sprite mascotCorrect;

    [Header("Texts")]
    public string headingText;

    [Header("Audio")]
    public AudioClip correctAudio;
    public AudioClip wrongAudio;
    public AudioClip backgroundAudio;
    public AudioClip questionAudio;

    [Header("Text Styling")]
    public TMP_FontAsset headingFont;
    public TMP_FontAsset dialogueFont;

    [Header("Scenes to skip")]
    public int backwardSkip;
    public bool isPlatformer = false;

    [System.Serializable]
    public class CardData
    {
        public CardType cardType;
        public Sprite cardSprite;
    }
}