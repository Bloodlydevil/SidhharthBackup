using UnityEngine;
using TMPro;

[CreateAssetMenu(fileName = "BalanceMinigameLessonitem", menuName = "Scriptable Objects/BalanceMinigameLessonitem")]
public class BalanceMinigameLessonitem : LessonItemSO
{
    public override SceneType SceneToLoad => SceneType.BalanceMinigame;


    [Header("UI")]
    public Sprite background;
    public Sprite imageToBalance;
    public Sprite buttonImage;

    [Header("Text")]
    public string headingText;
    public TMP_FontAsset headingFont;

    [Header("Audio")]
    public AudioClip BackGroundAudio;
    public AudioClip lessonAudio;
    public AudioClip sucessAudio;
    public AudioClip failAudio;
 
    [Header("Scenes")]
    public int backwardSkip; // How many scenes need to be jumped backward
    public bool isPlatformer = false;
    public int sceneToLoad = 1;
}
