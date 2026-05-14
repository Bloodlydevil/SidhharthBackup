using MyThings.Data;
using UnityEngine;
using UnityEngine.TextCore.Text;

[CreateAssetMenu(fileName = "MCQLessonItem", menuName = "ScriptableObjects/LessonItems/MCQ", order = 1)]
public class MCQSO : ScriptableObject
{
    public string NameID;

    public AudioText[] Question;
    public MCQOption[] Options;
    public int CorrectOptionIndex;

    public MCQOption CorrectOption => Options[CorrectOptionIndex];
    public AudioText RandomQuestion => Question[Random.Range(0, Question.Length)];
}
