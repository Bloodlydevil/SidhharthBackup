using UnityEngine;
using TMPro;

[CreateAssetMenu(
    fileName = "ShlokaIslandBalloonLessonItem",
    menuName = "ScriptableObjects/ShlokaLesson/ShlokaIslandBalloonLessonItemSO"
)]
public class ShlokaIslandBalloonLessonItemSO : LessonItemSO
{
    public override SceneType SceneToLoad => SceneType.ShlokaIslandBalloon;


    [Header("Balloon Data")]
    public BalloonData[] balloons;

    [Header("UI")]
    public Sprite background;
    public Sprite dialogueBoxBackground;
    public Sprite mascotNormal;
    public Sprite mascotCorrect;

    [Header("Text")]
    public string headingText;
    public string dialogueText;
    public TMP_FontAsset headingFont;
    public TMP_FontAsset dialogueFont;
    
    [Header("Audio")]
    public AudioClip QuestionAudio; 
    public AudioClip BackGroundAudio; 

    [Header("Scenes")]
    public int backwardSkip; // How many scenes need to be jumped backward
    public bool isPlatformer = false;
    public int sceneToLoad = 1;
    
    [System.Serializable]
    public class BalloonData
    {
        public Sprite balloonSprite;
        public bool isCorrect;

        [Header("Feedback")]
        public string feedbackDialogue;
        
        [Header("Feedback Audio")]
        public AudioClip feedbackAudio;
        public AudioClip balloonPop;
    }
}
