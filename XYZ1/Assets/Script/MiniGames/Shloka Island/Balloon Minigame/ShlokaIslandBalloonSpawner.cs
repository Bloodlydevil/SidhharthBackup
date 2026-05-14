using UnityEngine;
using System.Collections.Generic;

public class ShlokaIslandBalloonSpawner : MonoBehaviour
{
    [SerializeField] GameObject balloonPrefab;
    [SerializeField] Transform[] spawnPoints;

    ShlokaIslandBalloonLessonItemSO lesson;

    void Start()
    {
        lesson = ShlokaIslandBalloonGameManager.Instance.Lesson;

        SpawnBalloons();
    }

    void SpawnBalloons()
    {
        List<ShlokaIslandBalloonLessonItemSO.BalloonData> balloonList = new List<ShlokaIslandBalloonLessonItemSO.BalloonData>(lesson.balloons);

        Shuffle(balloonList);

        int count = Mathf.Min(spawnPoints.Length, balloonList.Count);

        for (int i = 0; i < count; i++)
        {
            GameObject obj = Instantiate(balloonPrefab, spawnPoints[i]);
            obj.transform.localPosition = Vector3.zero;

            var item = obj.GetComponent<ShlokaIslandBalloonItem>();
            item.Init(balloonList[i]);
        }
    }

    void Shuffle(List<ShlokaIslandBalloonLessonItemSO.BalloonData> list)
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
