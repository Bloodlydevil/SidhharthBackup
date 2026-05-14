using UnityEngine;
using System.Collections.Generic;
using MyThings.ExtendableClass;

public class GuessTheActionSpawner : MonoBehaviour

{
    [Header("Spawn Setup")]
    [SerializeField] GameObject optionPrefab;
    [SerializeField] Transform[] spawnPoints;

    // Clears old options and spawns new ones for the given question
    public void SpawnOptions(GuessTheActionLessonItemSO.OptionData[] options)
    {
        // Remove previously spawned option items
        ClearSpawnPoints();

        // Create a working list so original SO order is not modified
        List<GuessTheActionLessonItemSO.OptionData> optionList =
            new List<GuessTheActionLessonItemSO.OptionData>(options);

        // Randomize option order
        Shuffle(optionList);

        // Spawn options up to available spawn points
        int count = Mathf.Min(spawnPoints.Length, optionList.Count);

        for (int i = 0; i < count; i++)
        {
            GameObject obj = Instantiate(optionPrefab, spawnPoints[i]);
            obj.transform.localPosition = Vector3.zero;

            // Initialize option item with its data
            GuessTheActionOptionItem item =
                obj.GetComponent<GuessTheActionOptionItem>();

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

    // Shuffles option list to randomize display order
    void Shuffle(List<GuessTheActionLessonItemSO.OptionData> list)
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
