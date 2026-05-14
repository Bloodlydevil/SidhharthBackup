using System;
using System.Collections.Generic;
//using UnityEditor.PackageManager;
[Serializable]
public struct Quizz_data :IProgressData
{
    public string quiz_id;
    public int total_wrong;
    public int total_questions;
    public int total_time_milli_sec;
    public List<Quizz_data_letter> letters;

    public readonly string StorageName => nameof(Quizz_data) + "\\" + quiz_id;

    public readonly string NetworkName => nameof(Quizz_data);

    public IProgressData Merge(IProgressData other)
    {
        var OtherProgressData = (Quizz_data)other;
        Quizz_data NewData = new()
        {
            quiz_id = quiz_id,
            total_wrong = total_wrong + OtherProgressData.total_wrong,
            total_questions = Math.Max(total_questions, OtherProgressData.total_questions),
            letters=letters==null? OtherProgressData.letters: Merge(letters, OtherProgressData.letters)
        };

        return NewData;
    }
    /// <summary>
    ///  List1 Is Not Null
    /// </summary>
    /// <param name="list1"></param>
    /// <param name="list2"></param>
    /// <returns></returns>
    private static List<Quizz_data_letter> Merge(List<Quizz_data_letter> list1,List<Quizz_data_letter> list2)
    {
        List<Quizz_data_letter> NewList=new List<Quizz_data_letter>();
        if (list2 == null)
            return list1;
        foreach (var aLetter in list2)
        {
            var list2Letter = list1.Find(l => l.letter == aLetter.letter);
            Quizz_data_letter NewData = aLetter;
            if (!String.IsNullOrEmpty(list2Letter.letter))
            {
                if (NewData.events != null && NewData.events.Count > 0)
                    NewData.events.AddRange(list2Letter.events);

                NewData.wrong_attempts += list2Letter.wrong_attempts;
                NewData.time_milli_sec += list2Letter.time_milli_sec;
                NewData.played_at = Math.Max(NewData.played_at, list2Letter.played_at);
                NewData.completed = NewData.completed || list2Letter.completed;
            }
            NewList.Add(NewData);
        }
        return NewList;
    }
}
[Serializable]
public struct Quizz_data_letter
{
    public string letter;
    public int time_milli_sec;
    public int wrong_attempts;
    public long played_at;
    public bool completed;
    public List<Quizz_data_event> events;
}
[Serializable]
public struct Quizz_data_event
{
    public bool answer;
    public int time_milli_sec;
}