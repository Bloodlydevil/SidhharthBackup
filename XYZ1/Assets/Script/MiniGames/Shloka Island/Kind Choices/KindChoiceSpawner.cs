using UnityEngine;
using System.Collections.Generic;

public class KindChoiceSpawner : MonoBehaviour
{
    [Header("Spawn Setup")]
    [SerializeField] GameObject optionPrefab;   // Option prefab to spawn
    [SerializeField] Transform[] spawnPoints;   // Positions where options appear

    // Spawns option items for the current question
    // The number of spawned options is limited by spawn points
    public void SpawnOptions(KindChoiceLessonItemSO.OptionData[] options)
    {
        // Remove any options from the previous question
        ClearSpawnPoints();

        // Create a temporary list so SO order is not modified
        List<KindChoiceLessonItemSO.OptionData> optionList =
            new List<KindChoiceLessonItemSO.OptionData>(options);

        // Randomize option order
        Shuffle(optionList);

        // Spawn only as many options as there are spawn points
        int count = Mathf.Min(spawnPoints.Length, optionList.Count);

        for (int i = 0; i < count; i++)
        {
            // Instantiate option prefab under the spawn point
            GameObject obj = Instantiate(optionPrefab, spawnPoints[i]);
            obj.transform.localPosition = Vector3.zero;

            // Initialize option item with its data
            KindChoiceOptionItem item =
                obj.GetComponent<KindChoiceOptionItem>();

            item.Init(optionList[i]);
        }
    }

    // Destroys all previously spawned option objects
    void ClearSpawnPoints()
    {
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            if (spawnPoints[i].childCount > 0)
            {
                Destroy(spawnPoints[i].GetChild(0).gameObject);
            }
        }
    }

    // Shuffles the option list to randomize display order
    void Shuffle(List<KindChoiceLessonItemSO.OptionData> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int rnd = Random.Range(i, list.Count);

            var temp = list[i];
            list[i] = list[rnd];
            list[rnd] = temp;
        }
    }
}
