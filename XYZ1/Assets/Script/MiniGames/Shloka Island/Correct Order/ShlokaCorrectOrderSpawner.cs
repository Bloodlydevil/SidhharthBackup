using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class ShlokaCorrectOrderSpawner : MonoBehaviour
{
    [SerializeField] GameObject wordPrefab;
    [SerializeField] Transform spawnParent;  
    [SerializeField] Transform answerParent;   

    int totalWords;

    public Transform AnswerContainer => answerParent;

    // Called by GameManager
    public void SpawnWords(ShlokaCorrectOrderLessonItemSO.WordData[] words)
    {
        totalWords = words.Length;

        List<int> indices = new List<int>();
        for (int i = 0; i < totalWords; i++)
            indices.Add(i);

        Shuffle(indices);

        for (int i = 0; i < indices.Count; i++)
        {
            int sentenceIndex = indices[i];

            GameObject obj = Instantiate(wordPrefab, spawnParent);
            
            var image = obj.GetComponent<Image>();
            image.sprite = words[sentenceIndex].wordSprite;

            var item = obj.GetComponent<ShlokaCorrectOrderItem>();
            item.Init(sentenceIndex, spawnParent, answerParent, this);
        }
    }

    // Called by items when they are dropped
    public void OnItemDropped(ShlokaCorrectOrderItem item)
    {
        ShlokaCorrectOrderGameManager.Instance.OnWordPlaced(item);
        // If all words are placed in answer container, notify GameManager
        if (answerParent.childCount == totalWords)
        {
            ShlokaCorrectOrderGameManager.Instance.OnSentenceCompleted();
        }
    }

    // Resets all words back to spawn container
    public void ResetAllWords()
    {
        for (int i = answerParent.childCount - 1; i >= 0; i--)
        {
            var item = answerParent.GetChild(i).GetComponent<ShlokaCorrectOrderItem>();

            item.ResetToSpawn();
        }
    }

    // Utility to Shuffle the button order
    void Shuffle(List<int> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int rnd = Random.Range(i, list.Count);
            int temp = list[rnd];
            list[rnd] = list[i];
            list[i] = temp;
        }
    }
}
