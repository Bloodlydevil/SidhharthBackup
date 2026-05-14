using UnityEngine;

[CreateAssetMenu(fileName = "TracingLessonItem", menuName = "ScriptableObjects/LessonItems/TracingLessonItem", order = 1)]
public class TracingLessonItemSO : LessonItemSO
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

    /// <summary>
    /// Whether to enable shape boundary/bounds limit or not.
    /// (If enabled, then leaveing shape's boundary/bounds will be wrong)
    /// Shape's Collider gameobject used to define the boundary
    /// </summary>
    public const bool enableTracingLimit = true;


    /// <summary>
    /// The last selected group.
    /// </summary>
    [HideInInspector]
    public int lastSelectedGroup;

    public override SceneType SceneToLoad => SceneType.Tracing;

    public GameObject ThemePreFab;

    public CharacterSO Character;

    /// <summary>
    /// The picture of the shape.
    /// </summary>
    public Sprite picture;

    public Gradient Color; // Color used for tracing

    public TracingState tracingState;

    public AudioClip AudioClip; // Audio clip to play when the lesson is Finished

    public AudioClip BackGroundAudio;

    public string ShowText;
}
