using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShlokaImageSelectionSpawner : MonoBehaviour
{
    [SerializeField] GameObject itemPrefab;
    [SerializeField] Transform itemsParent;   // Parent with GridLayoutGroup
    ShlokaImageSelectionLessonItemSO lesson;

    void Start()
    {
        lesson = ShlokaImageSelectionGameManager.Instance.Lesson;
    }

    // Called by GameManager once when the scene starts
    public void SpawnOptions(ShlokaImageSelectionLessonItemSO.ImageOptionReactionData[] options)
    {
        // Create a shuffled index list
        List<int> indices = new List<int>();
        for (int i = 0; i < options.Length; i++)
            indices.Add(i);

        for (int i = 0; i < indices.Count; i++)
        {
            int randomIndex = Random.Range(i, indices.Count);
            int temp = indices[i];
            indices[i] = indices[randomIndex];
            indices[randomIndex] = temp;
        }

        // Spawn using shuffled order
        for (int i = 0; i < indices.Count; i++)
        {
            int optionIndex = indices[i];
            SpawnItem(options[optionIndex], optionIndex);
        }
    }

    // Spawns a single selectable image item
    void SpawnItem(ShlokaImageSelectionLessonItemSO.ImageOptionReactionData data, int index)
    {
        // Instantiate prefab under the grid parent
        GameObject obj = Instantiate(itemPrefab, itemsParent);
        
        // Assign the image sprite
        var img = obj.GetComponent<Image>();
        img.sprite = data.optionSprite;

        // Initialize the item with its index
        var item = obj.GetComponent<ShlokaImageSelectionItem>();
        item.Init(index, data.Imagedescription);
    }

    public void DisableAllItems()
    {
        var items = itemsParent.GetComponentsInChildren<ShlokaImageSelectionItem>();

        for (int i = 0; i < items.Length; i++)
        {
            items[i].DisableItem();
        }
    }

    public void ClearExistingItems()
    {
        foreach (Transform child in itemsParent)
        {
            Destroy(child.gameObject);
        }
    }
}
