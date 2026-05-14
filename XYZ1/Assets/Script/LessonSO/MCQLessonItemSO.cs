
using UnityEngine;

[CreateAssetMenu(fileName = "MCQLessonItem", menuName = "ScriptableObjects/LessonItems/MCQLessonItemSO", order = 1)]
public class MCQLessonItemSO : LessonItemSO
{
    public static int CurrentMCQIndex = 0;


    public override SceneType SceneToLoad => SceneType.LessonQuiz;

    public GameObject ThemePreFab;

    public MCQSO[] MCQData;

    public MCQSO CurrentMCQ => MCQData[CurrentMCQIndex];

    public string GetCombindCharactesID()
    {
        string id = "";
        foreach (var character in MCQData)
        {
            if (character != null)
            {
                id += character.NameID;
            }
        }
        return id;
    }
}