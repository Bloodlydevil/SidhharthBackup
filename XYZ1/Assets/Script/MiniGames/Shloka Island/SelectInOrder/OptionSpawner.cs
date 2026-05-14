using UnityEngine;
using MyThings.ExtendableClass;
using System.Collections.Generic;
using System.Collections;

public class OptionSpawner : Singleton<OptionSpawner>
{
    [Header("References")]
    public GameObject optionPrefab;
    public Transform layoutParent;

    private List<SelectInOrderItem> spawnedOptions = new List<SelectInOrderItem>();
    private int currentIndex = 0;

    public void SpawnOptions(SelectInOrderLessonItemSO lesson)
    {
        StartCoroutine(SpawnRoutine(lesson));
    }

    private IEnumerator SpawnRoutine(SelectInOrderLessonItemSO lesson)
    {
        for (int i = 0; i < lesson.options.Length; i++)
        {
            GameObject go = Instantiate(optionPrefab, layoutParent);
            SelectInOrderItem item = go.GetComponent<SelectInOrderItem>();
            item.Initialize(lesson.options[i], i,lesson.flashAudio);
            spawnedOptions.Add(item);

            yield return new WaitForSeconds(0.1f);
        }

        // Start the first one flashing
        if (spawnedOptions.Count > 0)
            spawnedOptions[0].SetHighLight(true);
    }

    public void OnOptionSelected(int index)
    {
        spawnedOptions[currentIndex].SetHighLight(false);
        currentIndex++;

        if (currentIndex < spawnedOptions.Count)
        {
            // Activate the next one in line
            spawnedOptions[currentIndex].SetHighLight(true);
        }
        else
        {
            // Game Complete!
            SelectInOrderGameManager.Instance.CompleteGame();
        }
    }
}