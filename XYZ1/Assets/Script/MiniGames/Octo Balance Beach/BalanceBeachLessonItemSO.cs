using TMPro;
using UnityEngine;

[CreateAssetMenu(
    fileName = "BalanceBeachLessonItemSO",
    menuName = "ScriptableObjects/ShlokaLesson/BalanceBeachLessonItemSO"
)]
public class BalanceBeachLessonItemSO : LessonItemSO
{
    public override SceneType SceneToLoad => SceneType.BalanceBeach;

    [Header("Math Setup")]
    public int totalQuestions = 5;
    public int minStartObjects = 1;
    public int maxStartObjects = 6;
    public int maxPerSide = 10;

    [Header("Balance Physics")]
    public float anglePerObject = 5f;
    public float maxAngle = 20f;

    [Header("UI Sprites")]
    public Sprite background;
    public Sprite answerBarBackground;
    public Sprite mascotBubbleSprite;
    public Sprite scaleStandSprite;
    public Sprite scaleBarSprite;
    public Sprite leftPanSprite;
    public Sprite rightPanSprite;

    [Header("Left Side")]
    public Sprite leftItemSprite;
    public AudioClip leftDropSFX;

    [Header("Right Side")]
    public Sprite rightItemSprite;
    public AudioClip rightDropSFX;

    [Header("Buttons")]
    public Sprite leftButtonSprite;
    public Sprite rightButtonSprite;

    [Header("Mascot")]
    public Sprite mascotNormal;
    public Sprite mascotCorrect;
    public AudioClip questionAudio;
    public AudioClip correctAudio;
    public AudioClip backgroundAudio;

    [Header("Texts")]
    public string headingText;
    public string octoQuestion;
    public string octoCorrectAnswer;

    [Header("Fonts")]
    public TMP_FontAsset headingFont;
    public TMP_FontAsset dialogueFont;

    [Header("Scene Control")]
    public int backwardSkip;
    public bool isPlatformer = false;
}