using UnityEngine;
using System.Collections.Generic;

public class FromLandToWaterSpawner : MonoBehaviour
{
    [SerializeField] GameObject arrowPrefab;
    [SerializeField] Transform[] spawnPoints;

    FromLandToWaterLessonItemSO lesson;

    void Start()
    {
        // Fetch lesson reference from the Manager
        lesson = FromLandToWaterGameManager.Instance.Lesson;

        SpawnArrows();
    }

    void SpawnArrows()
    {
        // Loop through the data
        foreach (var pathData in lesson.paths)
        {
            // Make sure the index exists in the scene
            if (pathData.spawnPointIndex < 0 || pathData.spawnPointIndex >= spawnPoints.Length) continue;

            // Get the specific spawn point requested by the SO
            Transform targetPoint = spawnPoints[pathData.spawnPointIndex];

            // Instantiate
            GameObject obj = Instantiate(arrowPrefab, targetPoint);
            
            // Reset position to center of that spawn point
            obj.transform.localPosition = Vector3.zero;

            // Initialize
            var item = obj.GetComponent<FromLandToWaterItem>();
            item.Init(pathData, lesson);
        }
    }

    public void DisableAllArrows()
    {
        foreach (Transform point in spawnPoints)
        {
            // This finds the spawned arrow under each point
            foreach (Transform child in point)
            {
                child.gameObject.SetActive(false); 
            }
        }
    }
}