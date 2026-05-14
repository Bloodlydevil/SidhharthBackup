
using UnityEngine;

public interface ITracingHelper
{

    /// <summary>
    /// The shape scale factor in the preview/album scene.
    /// </summary>
    public float albumShapeScaleFactor();

    /// <summary>
    /// Line width factor for shapes/compound shapes in
    /// the Album/Game scenes
    /// </summary>
    public float AlbumShapeLineWidth();
    public float GameShapeLineWidth();
    public float AlbumCompoundShapeLineWidth();
    public float GameCompoundShapeLineWidth();
    public void Init();
    public void FailedTracing();
    public Gradient GetGradiant();
    public TracingState GetTracingState();
    public CharacterSO GetCharacter();
    public void TracingFinished();
    public void Application_Quit();
}