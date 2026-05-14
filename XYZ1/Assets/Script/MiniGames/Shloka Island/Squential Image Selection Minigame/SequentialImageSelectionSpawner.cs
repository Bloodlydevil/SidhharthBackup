using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SequentialImageSelectionSpawner : MonoBehaviour
{
    [SerializeField] GameObject itemPrefab;
    [SerializeField] Transform itemsParent;   // Parent with GridLayoutGroup
    
    List<SequentialImageSelectionItem> spawnedItems = new List<SequentialImageSelectionItem>();

    // Called by GameManager to shuffle and spawn the grid
    public void ShuffleOptions(SequentialImageSelectionLessonItemSO.ImageOptionReactionData[] options)
    {
        spawnedItems.Clear();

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
    void SpawnItem(SequentialImageSelectionLessonItemSO.ImageOptionReactionData data, int index)
    {
        // Instantiate prefab under the grid parent
        GameObject obj = Instantiate(itemPrefab, itemsParent);
        
        // Assign the image sprite
        var img = obj.GetComponent<Image>();
        img.sprite = data.optionSprite;

        // Initialize the item with its index and description
        var item = obj.GetComponent<SequentialImageSelectionItem>();
        item.Init(index, data.ImageDescription);

        // Add to our tracking list
        spawnedItems.Add(item);
    }

    public void DisableAllItems()
    {
        foreach (var item in spawnedItems)
        {
            item.DisableItem();
        }
    }

    // Called by the GameManager when the sequence is fully completed
    public void RemoveIncorrectItems(SequentialImageSelectionLessonItemSO.QuestionData currentQuestion)
    {
        foreach (var item in spawnedItems)
        {
            // item.Index refers to the original unshuffled array index
            if (!currentQuestion.options[item.Index].isCorrect)
            {
                item.gameObject.SetActive(false);
            }
        }
    }

    // Cleans up the board before loading the next question
    public void ClearExistingItems()
    {
        foreach (Transform child in itemsParent)
        {
            Destroy(child.gameObject);
        }
        spawnedItems.Clear();
    }

    public void HideAllItems()
    {
        foreach (var item in spawnedItems)
        {
            item.gameObject.SetActive(false);
        }
    }
}