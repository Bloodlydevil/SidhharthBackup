using MyThings.Data;
using UnityEngine;

[CreateAssetMenu(fileName ="Character",menuName = "Game/CharacterSO")]
public class CharacterSO : ScriptableObject
{
    [HideInInspector]
    public Tracing_data TracingData; // The tracing data for the character
    public string NameID; // The name of the character

    /// <summary>
    /// Whether to show the contents/shapes (used for Editor).
    /// </summary>
    public bool showContents = true;

    /// <summary>
    /// The prefab of the shape used in Album/Game scenes.
    /// </summary>
    public GameObject prefab;

    /// <summary>
    /// The ID of the shape.
    /// </summary>
    [HideInInspector]
    public int ID = -1;

    /// <summary>
    /// Whether the shape is locked or not.
    /// </summary>
    [HideInInspector]
    public bool isLocked = true;

    /// <summary>
    /// The ID selected/current shape.
    /// </summary>
    public static int selectedShapeID;

    public void Reset()
    {
        if (ID == 0)
        {
            isLocked = false;
        }
        else
        {
            isLocked = true;
        }
    }
}
