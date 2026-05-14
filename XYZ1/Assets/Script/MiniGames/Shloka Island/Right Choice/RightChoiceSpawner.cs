using UnityEngine;
using System.Collections.Generic;

public class RightChoiceSpwaner : MonoBehaviour
{
    [SerializeField] GameObject ImagePrefab;
    [SerializeField] Transform[] spawnPoints;

    RightChoiceLessonItem lesson;

    void Start()
    {
        // Fetch lesson reference from the Manager
        lesson = RightChoiceGameManager.Instance.Lesson;

        SpawnOptions();
    }

    void SpawnOptions()
    {
        for(int i=0; i <lesson.choicesData.Length; i++)
        {
            GameObject obj = Instantiate(ImagePrefab, spawnPoints[i]);
            obj.GetComponent<RightChoiceItem>().Init(lesson.choicesData[i],lesson);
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