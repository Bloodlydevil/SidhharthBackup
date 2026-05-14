using UnityEngine;
using System.Collections;
using MyThings.Extension;

public class BalloonSpawner : MonoBehaviour
{
    [SerializeField] private GameObject balloonPrefab;
    [SerializeField] private Transform balloonParent; // Optional: Parent for spawned balloons
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private float minSpawnDelay = 0.8f;
    [SerializeField] private float maxSpawnDelay = 2f;

    [SerializeField] private ColorCatcherManager manager; // Assign in Inspector

    private bool isSpawning = true;

    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (isSpawning)
        {
            SpawnBalloon();
            float delay = Random.Range(minSpawnDelay, maxSpawnDelay);
            yield return new WaitForSeconds(delay);
        }
    }

    void SpawnBalloon()
    {
        int pointIndex = Random.Range(0, spawnPoints.Length);
        pointIndex.Print();
        Transform spawnPoint = spawnPoints[pointIndex];

        GameObject balloon = Instantiate(balloonPrefab, spawnPoint.position, Quaternion.identity, balloonParent);

        var behavior = balloon.GetComponent<Balloon>();
        if (behavior != null)
        {
            // Assign random color
            int count = System.Enum.GetValues(typeof(Balloon.BalloonColor)).Length;
            behavior.SetColor((Balloon.BalloonColor)Random.Range(0, count));

            // Assign the manager directly
            behavior.SetManager(manager);
        }
    }

    public void StopSpawning()
    {
        isSpawning = false;
    }
}
