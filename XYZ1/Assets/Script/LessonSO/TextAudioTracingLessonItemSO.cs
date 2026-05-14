using UnityEngine;

[CreateAssetMenu(fileName = "TextAudioTracingItem", menuName = "ScriptableObjects/LessonItems/TextAudioTracingLessonItemSO", order = 1)]
public class TextAudioTracingLessonItemSO : LessonItemSO
{

    /// <summary>
    /// The shape scale factor in the preview/album scene.
    /// </summary>
    public float albumShapeScaleFactor = 0.7f;

    /// <summary>
    /// Line width factor for shapes/compound shapes in
    /// the Album/Game scenes
    /// </summary>
    public float AlbumShapeLineWidth = 1.03f;
    public float GameShapeLineWidth = 1.31f;
    public float AlbumCompoundShapeLineWidth = 0.28f;
    public float GameCompoundShapeLineWidth = 0.28f;

    ///// <summary>
    ///// Whether to enable shape boundary/bounds limit or not.
    ///// (If enabled, then leaveing shape's boundary/bounds will be wrong)
    ///// Shape's Collider gameobject used to define the boundary
    ///// </summary>
    //public const bool enableTracingLimit = true;


    ///// <summary>
    ///// The last selected group.
    ///// </summary>
    //[HideInInspector]
    //public int lastSelectedGroup;

    public override SceneType SceneToLoad => SceneType.AudioTextTracing;

    public CharacterSO Character;

    public Gradient Color; // Color used for tracing

    public TracingState tracingState;

    public Sprite Background;

    public Sprite Mascot;

    public int TotalCount;

    public string DisplayText;

    public AudioClip BackGroundAudio;
}
