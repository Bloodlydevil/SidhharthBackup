using UnityEngine;

public class FestivalMatchSpawner : MonoBehaviour
{
    FestivalMatchLessonItemSO lesson;
    [SerializeField] FestivalMatchCard cardPrefab;

    [Header("Spawn Points")]
    [SerializeField] Transform[] cardSpawnPoints;

    // Spawns all cards at random spawn points
    void Start()
    {
        lesson = FestivalMatchGameManager.Instance.Lesson;
        SpawnCards();
    }

    // Spawns cards using shuffled spawn points
    void SpawnCards()
    {
        ShuffleSpawnPoints();

        int count = Mathf.Min(cardSpawnPoints.Length, lesson.cards.Length);

        for (int i = 0; i < count; i++)
        {
            FestivalMatchCard card =
                Instantiate(cardPrefab, cardSpawnPoints[i].position, Quaternion.identity, transform);

            card.Setup(lesson.cards[i]);
        }
    }

    // Randomizes the order of spawn points
    void ShuffleSpawnPoints()
    {
        for (int i = 0; i < cardSpawnPoints.Length; i++)
        {
            int randomIndex = Random.Range(i, cardSpawnPoints.Length);

            Transform temp = cardSpawnPoints[i];
            cardSpawnPoints[i] = cardSpawnPoints[randomIndex];
            cardSpawnPoints[randomIndex] = temp;
        }
    }
}
