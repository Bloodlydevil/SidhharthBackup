using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ImageSelectionNewSpawner : MonoBehaviour
{
    [SerializeField] GameObject itemPrefab;
    [SerializeField] Transform itemsParent;

    public void SpawnOptions(ImageSelectionNewLessonItemSO.ImageOptionData[] options)
    {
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

        for (int i = 0; i < indices.Count; i++)
        {
            int optionIndex = indices[i];

            GameObject obj = Instantiate(itemPrefab, itemsParent);

            var img = obj.GetComponent<Image>();
            img.sprite = options[optionIndex].optionSprite;

            var item = obj.GetComponent<ImageSelectionNewItem>();
            item.Init(optionIndex, options[optionIndex].imageDescription);
        }
    }
}
