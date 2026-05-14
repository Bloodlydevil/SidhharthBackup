using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections.Generic;

public class StepCardSpawner : MonoBehaviour
{
    ArrangeStepsLessonItemSO lesson;
    public GameObject card;
    public Transform questionParent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        lesson = LessonManager.Instance.CurrentLesson.CurrenItem as ArrangeStepsLessonItemSO;
        SpawnCards();
        ShuffleChildren();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SpawnCards()
    {
        int totalOptions = lesson.steps.Length;

        for(int i=0; i < totalOptions; i++)
        {
            GameObject spawnedCard = Instantiate(card, questionParent);
            DragableCard dragableCard = spawnedCard.GetComponent<DragableCard>();
            if (dragableCard != null)
            {
                dragableCard.stepNumber = lesson.steps[i].stepNumber;
            }
            spawnedCard.GetComponent<Image>().sprite = lesson.steps[i].stepSprite;
            TextMeshProUGUI stepText = spawnedCard.GetComponentInChildren<TextMeshProUGUI>();
            stepText.text = lesson.steps[i].stepName;

        }
    }
    public void ShuffleChildren()
    {
        // 1. Get all children into a list
        List<Transform> children = new List<Transform>();
        foreach (Transform child in transform)
        {
            children.Add(child);
        }

        // 2. Fisher-Yates Shuffle Algorithm
        int n = children.Count;
        while (n > 1)
        {
            n--;
            int k = Random.Range(0, n + 1);
            Transform value = children[k];
            children[k] = children[n];
            children[n] = value;
        }

        // 3. Apply the new order to the Hierarchy
        for (int i = 0; i < children.Count; i++)
        {
            children[i].SetSiblingIndex(i);
        }
    }
}
