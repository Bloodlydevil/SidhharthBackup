using TMPro;
using UnityEngine;
using UnityEngine.Video;

[CreateAssetMenu(
    fileName = "ShlokaVideoLessonItemSO",
    menuName = "ScriptableObjects/ShlokaLesson/VideoLessonItemSO"
)]
public class ShlokaVideoLessonItemSO : LessonItemSO
{
    public override SceneType SceneToLoad => SceneType.ShlokaVideo;

    [Header("Video")]
    public VideoClip videoClip;

    [Header("Settings")]
    public bool allowSkip = true;

    [Header("Control Icons")]
    public Sprite playIcon;
    public Sprite pauseIcon;
    public Sprite replayIcon;

    [Header("UI")]
    public Sprite BackgroundImage;

    [Header("Scenes to skip")]
    public int backwardSkip; // How many scenes need to be jumped backward

    [Header("Text Styling")]
    public TMP_FontAsset displayFont;

    [Header("Video Starting")]
    public float videoLoadTime = 0.5f; // Till how many seconds the video should wait to start after the scene start

}
