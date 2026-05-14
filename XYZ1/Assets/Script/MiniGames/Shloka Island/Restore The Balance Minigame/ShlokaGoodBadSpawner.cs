using UnityEngine;
using System.Collections.Generic;

public class ShlokaGoodBadSpawner : MonoBehaviour
{
    [Header("Card")]
    [SerializeField] ShlokaGoodBadItem cardPrefab;

    [Header("Spawn Points")]
    [SerializeField] Transform[] goodSideSpawns;
    [SerializeField] Transform[] badSideSpawns;

    ShlokaGoodBadLessonItemSO lesson => ShlokaGoodBadGameManager.Instance.Lesson;

    List<ShlokaGoodBadLessonItemSO.CardData> goodCards = new List<ShlokaGoodBadLessonItemSO.CardData>();
    List<ShlokaGoodBadLessonItemSO.CardData> badCards = new List<ShlokaGoodBadLessonItemSO.CardData>();


    public void SpawnCards(ShlokaGoodBadLessonItemSO lessonData)
    {
        ClearLists();
        SeparateCards(lessonData);

        SpawnGoodSide();
        SpawnBadSide();
    }


    void ClearLists()
    {
        goodCards.Clear();
        badCards.Clear();
    }


    void SeparateCards(ShlokaGoodBadLessonItemSO lessonData)
    {
        for (int i = 0; i < lessonData.cards.Length; i++)
        {
            var card = lessonData.cards[i];

            if (card.cardType == ShlokaGoodBadLessonItemSO.CardType.Good)
                goodCards.Add(card);
            else
                badCards.Add(card);
        }
    }


    void SpawnGoodSide()
    {
        int count = lesson.cardsPerSide;

        List<ShlokaGoodBadLessonItemSO.CardData> selected = new List<ShlokaGoodBadLessonItemSO.CardData>();

        // correct good
        selected.Add(GetRandomCard(goodCards));

        // remaining wrong
        for (int i = 1; i < count; i++)
            selected.Add(GetRandomCard(badCards));

        Shuffle(selected);

        for (int i = 0; i < selected.Count && i < goodSideSpawns.Length; i++)
        {
            SpawnCard(selected[i], goodSideSpawns[i]);
        }
    }


    void SpawnBadSide()
    {
        int count = lesson.cardsPerSide;

        List<ShlokaGoodBadLessonItemSO.CardData> selected = new List<ShlokaGoodBadLessonItemSO.CardData>();

        // correct bad
        selected.Add(GetRandomCard(badCards));

        // remaining wrong
        for (int i = 1; i < count; i++)
            selected.Add(GetRandomCard(goodCards));

        Shuffle(selected);

        for (int i = 0; i < selected.Count && i < badSideSpawns.Length; i++)
        {
            SpawnCard(selected[i], badSideSpawns[i]);
        }
    }


    void SpawnCard(ShlokaGoodBadLessonItemSO.CardData data, Transform spawnPoint)
    {
        var card = Instantiate(cardPrefab, spawnPoint.position, Quaternion.identity, spawnPoint);

        card.SetCard(data.cardType, data.cardSprite);
    }


    ShlokaGoodBadLessonItemSO.CardData GetRandomCard(List<ShlokaGoodBadLessonItemSO.CardData> list)
    {
        int index = Random.Range(0, list.Count);

        var card = list[index];

        list.RemoveAt(index);
        return card;
    }


    void Shuffle(List<ShlokaGoodBadLessonItemSO.CardData> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int random = Random.Range(i, list.Count);

            var temp = list[i];
            list[i] = list[random];
            list[random] = temp;
        }
    }
}