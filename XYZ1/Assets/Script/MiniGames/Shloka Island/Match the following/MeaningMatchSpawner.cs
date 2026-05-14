using UnityEngine;
using System.Collections.Generic;

public class MeaningMatchSpawner : MonoBehaviour
{
    [SerializeField] MeaningMatchItem itemPrefab;
    [SerializeField] Transform leftParent;
    [SerializeField] Transform rightParent;

    MeaningMatchLessonItemSO lesson;
    void Start()
    {
        lesson = MeaningMatchGameManager.Instance.Lesson;
        if (lesson == null || lesson.matchData == null) return;
        SpawnItems();
    }

    void SpawnItems()
    {
        int count = lesson.matchData.Length;
        
        // Create indices
        List<int> leftIndices = new List<int>(count);
        List<int> rightIndices = new List<int>(count);
        for(int i=0; i<count; i++) { leftIndices.Add(i); rightIndices.Add(i); }

        // Shuffle
        ShuffleList(leftIndices);
        ShuffleList(rightIndices);

        // Spawn
        for (int i = 0; i < count; i++)
        {
            Spawn(lesson.matchData[leftIndices[i]], leftParent, MeaningMatchItem.MatchSide.Left);
            Spawn(lesson.matchData[rightIndices[i]], rightParent, MeaningMatchItem.MatchSide.Right);
        }
    }

    void Spawn(MeaningMatchLessonItemSO.MeaningMatchData data, Transform parent, MeaningMatchItem.MatchSide side)
    {
        var item = Instantiate(itemPrefab, parent);
        item.SetData(data.matchId, (side == MeaningMatchItem.MatchSide.Left) ? data.leftSprite : data.rightSprite, side);
    }

    // Generic shuffle for Lists
    void ShuffleList(List<int> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int r = Random.Range(i, list.Count);
            (list[i], list[r]) = (list[r], list[i]);
        }
    }
}