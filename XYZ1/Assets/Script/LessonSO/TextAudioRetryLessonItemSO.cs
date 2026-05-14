using TMPro;
using UnityEngine;

[CreateAssetMenu(fileName = "TextAudioRetryItem", menuName = "ScriptableObjects/LessonItems/TextAudioRetryLessonItemSO", order = 1)]
public class TextAudioRetryLessonItemSO : LessonItemSO
{
    public override SceneType SceneToLoad => SceneType.AudioTextRetry;

    public Sprite Sprite;

    public Sprite Background;

    public string DisplayName;

    public string TellText;

    public AudioClip SpeechClip;

    public AudioClip BackGroundAudio;

    [Header("Text Styling")]
    public TMP_FontAsset displayFont;

    [Header("Mascot Position")]
    public Vector2 mascotPos;

    [Header("Scenes to skip")]
    public int backwardSkip; // How many scenes need to be jumped backward
    public bool isPlatformer = false;
}
