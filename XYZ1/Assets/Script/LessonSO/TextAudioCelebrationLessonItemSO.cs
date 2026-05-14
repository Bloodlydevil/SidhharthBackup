using TMPro;
using UnityEngine;

[CreateAssetMenu(fileName = "TextAudioCelebrationItem", menuName = "ScriptableObjects/LessonItems/TextAudioCelebrationLessonItemSO", order = 1)]
public class TextAudioCelebrationLessonItemSO : LessonItemSO
{
    public override SceneType SceneToLoad => SceneType.AudioTextCelebration;
    public Sprite Sprite;
    public Sprite Background;
    public string DisplayName;
    public AudioClip BackGroundAudio;
    public float CelebrationDuration = 3f;

    [Header("Mascot Position")]
    public Vector2 mascotAnchoredPosition;
    public Vector2 mascotSize;

    [Header("Text Styling")]
    public TMP_FontAsset displayFont;

    [Header("Scenes to skip")]
    public int backwardSkip; // How many scenes need to be jumped backward
    public bool isPlatformer = false;
}
