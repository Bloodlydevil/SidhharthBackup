using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using TMPro;

public class ShlokaWhatComesNextSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] GameObject cardPrefab;
    [SerializeField] GameObject questionPrefab;
    [SerializeField] GameObject arrowPrefab;

    [Header("Parents")]
    [SerializeField] Transform questionContainer;
    [SerializeField] Transform answerContainer;

    Image questionPrefabImage;
    TextMeshProUGUI questionPrefabText;
    ShlokaWhatComesNextLessonItemSO lesson;
    Transform currentSlot;
    // Called by GameManager to spawn one question
    public void SpawnQuestion(ShlokaWhatComesNextLessonItemSO.QuestionData question)
    {
        ClearContainers();

        SpawnQuestionSequence(question);
        SpawnAnswerOptions(question);
    }

    // Builds the top sequence with one missing slot
    void SpawnQuestionSequence(ShlokaWhatComesNextLessonItemSO.QuestionData question)
    {
        currentSlot = null;

        lesson = ShlokaWhatComesNextGameManager.Instance.Lesson;


        for (int i = 0; i < question.sequence.Length; i++)
        {
            if (i == question.missingIndex)
            {
                GameObject questionObj = Instantiate(questionPrefab, questionContainer);
                currentSlot = questionObj.transform;

                Image questionImage = questionObj.GetComponentInChildren<Image>();
                TextMeshProUGUI questionText = questionObj.GetComponentInChildren<TextMeshProUGUI>();

                if (questionImage != null) questionImage.sprite = lesson.questionCardSprite;
                if (questionText != null) questionText.text = lesson.questionCardText;
            }
            else
            {
                GameObject obj = Instantiate(cardPrefab, questionContainer);
                var item = obj.GetComponent<ShlokaWhatComesNextItem>();
                item.Init(question.sequence[i], false, null);
            }

            if (i < question.sequence.Length - 1)
            {
                Instantiate(arrowPrefab, questionContainer);
            }
        }
    }

    // Builds the answer choices 
    void SpawnAnswerOptions(ShlokaWhatComesNextLessonItemSO.QuestionData question)
    {
        List<ShlokaWhatComesNextLessonItemSO.SequenceStepData> options =
            new List<ShlokaWhatComesNextLessonItemSO.SequenceStepData>();

        // Add correct answer
        options.Add(question.sequence[question.missingIndex]);

        // Add wrong options
        for (int i = 0; i < question.wrongOptions.Length; i++)
            options.Add(question.wrongOptions[i]);

        Shuffle(options);

        for (int i = 0; i < options.Count; i++)
        {
            GameObject obj = Instantiate(cardPrefab, answerContainer);
            var item = obj.GetComponent<ShlokaWhatComesNextItem>();

            // Answer cards start with text hidden
            item.Init(options[i], true, currentSlot);
        }
    }

    // Clears old cards before spawning next question
    void ClearContainers()
    {
        Clear(questionContainer);
        Clear(answerContainer);
    }

    void Clear(Transform parent)
    {
        for (int i = parent.childCount - 1; i >= 0; i--)
            Destroy(parent.GetChild(i).gameObject);
    }

    // Simple shuffle utility
    void Shuffle<T>(List<T> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int rnd = Random.Range(i, list.Count);
            T temp = list[i];
            list[i] = list[rnd];
            list[rnd] = temp;
        }
    }
    public Transform GetCurrentSlot()
    {
        return currentSlot;
    }
}
