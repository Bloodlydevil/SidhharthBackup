using TMPro;
using UnityEngine;

[CreateAssetMenu(fileName = "TextAudioItem", menuName = "ScriptableObjects/LessonItems/TextAudioLessonItemSO", order = 1)]
public class TextAudioLessonItemSO : LessonItemSO
{
    public override SceneType SceneToLoad => SceneType.AudioText;

    public Sprite Sprite;

    public Sprite Background;

    public string DisplayName;

    public string TextContent;

    public AudioClip AudioClip;

    public AudioClip BackGroundAudio;

    [Header("Boolean")]
    public bool isUsingBackButton;

    [Header("Text Styling")]
    public TMP_FontAsset displayFont;

    [Header("Scenes to skip")]
    public int backwardSkip; // How many scenes need to be jumped backward
}
