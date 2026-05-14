using UnityEngine;

[CreateAssetMenu(fileName = "MemoryItem", menuName = "ScriptableObjects/LessonItems/MiniGameMemoryLessonItemSO", order = 1)]
public class MiniGameMemoryLessonItemSO : LessonItemSO
{
    private const int _minObjects = 2;
    private const int _maxObjects = 4;


    public override SceneType SceneToLoad => SceneType.MiniGameMemory;

    [Tooltip("Sprites used in the memory game (between 2 and 4).")]
    public Sprite[] sprites;
    public Sprite backSprite;
    public Sprite BackGround;

#if UNITY_EDITOR
    private void OnValidate()
    {

        if (sprites.Length < _minObjects)
        {
            System.Array.Resize(ref sprites, _minObjects);
            Debug.LogWarning($"{name}: Sprites array resized to minimum ({_minObjects}).");
        }


        if (sprites.Length > _maxObjects)
        {
            System.Array.Resize(ref sprites, _maxObjects);
            Debug.LogWarning($"{name}: Sprites array resized to maximum ({_maxObjects}).");
        }
    }
#endif
}
