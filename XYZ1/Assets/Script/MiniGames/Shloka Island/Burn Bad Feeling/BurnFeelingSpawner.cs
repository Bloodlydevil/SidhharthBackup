using UnityEngine;

public class BurnFeelingSpawner : MonoBehaviour
{
    BurnFeelingLessonItemSO lesson;

    [SerializeField] BurnFeelingItem itemPrefab;

    [Header("Spawn Points")]
    [SerializeField] Transform[] spawnPoints;

    void Start()
    {
        lesson = BurnFeelingGameManager.Instance.Lesson;
        SpawnItems();
    }

    void SpawnItems()
    {
        ShuffleSpawnPoints();

        int count = Mathf.Min(spawnPoints.Length, lesson.feelings.Length);

        for (int i = 0; i < count; i++)
        {
            BurnFeelingItem item =
                Instantiate(itemPrefab, spawnPoints[i].position, Quaternion.identity, transform);

            item.Setup(lesson.feelings[i]);
        }
    }

    void ShuffleSpawnPoints()
    {
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            int randomIndex = Random.Range(i, spawnPoints.Length);

            Transform temp = spawnPoints[i];
            spawnPoints[i] = spawnPoints[randomIndex];
            spawnPoints[randomIndex] = temp;
        }
    }
}
