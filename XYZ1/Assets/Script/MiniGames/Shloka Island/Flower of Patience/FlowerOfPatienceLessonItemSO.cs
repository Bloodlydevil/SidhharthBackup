using TMPro;
using UnityEngine;

[CreateAssetMenu(
    fileName = "FlowerOfPatienceLessonItemSO",
    menuName = "ScriptableObjects/ShlokaLesson/FlowerOfPatienceLessonItemSO"
)]
public class FlowerOfPatienceLessonItemSO : LessonItemSO
{
    public override SceneType SceneToLoad => SceneType.FlowerOfPatience;

    [Header("Background Growth Stages")]
    public Sprite[] backgroundStages; // growth sprite

    [Header("Center Symbols")]
    public Sprite stopSymbol;
    public Sprite restartSymbol;

    [Header("Texts")]
    public string headingText;
    public string dontTapText;
    public string loseText;
    public string winText;

    [Header("Fonts")]
    public TMP_FontAsset headingFont;

    [Header("Audio")]
    public AudioClip waitAudio;
    public AudioClip dontTapAudio;
    public AudioClip loseAudio;
    public AudioClip winAudio;
    public AudioClip backgroundAudio;

    [Header("Rules")]
    public int maxTapsAllowed;
    public float totalGrowthTime;

    public bool isPlatformer = false;
    public int sceneToLoad = 1;
}
