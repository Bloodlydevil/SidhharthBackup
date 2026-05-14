using UnityEngine;
using UnityEngine.UI;

public class ShlokaListeningSpawner : MonoBehaviour
{
    ShlokaListeningLessonItemSO lesson;

    [SerializeField] GameObject wordPrefab;
    [SerializeField] Transform wordsParent;   // Parent with GridLayoutGroup

    void Awake()
    {
        lesson = ShlokaListeningGameManager.Instance.Lesson;
    }

    // Clears any previously spawned words and spawns in new words
    public void SpawnWords(ListeningWordData[] words)
    {
        for (int i = 0; i < words.Length; i++)
        {
            SpawnWord(words[i], i);
        }
    }

    // Instantiates a word prefab and assign it an index

    void SpawnWord(ListeningWordData data, int index)
    {
        GameObject obj = Instantiate(wordPrefab, wordsParent);

        var img = obj.GetComponent<Image>();
        img.sprite = data.wordSprite;

        var item = obj.GetComponent<ShlokaListeningItem>();
        item.Init(index);
    }
}
