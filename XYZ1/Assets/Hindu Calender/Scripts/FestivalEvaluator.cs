using UnityEngine;
using System;
using System.Collections.Generic;
using MyThings.ExtendableClass;

public class FestivalEvaluator : MonoBehaviour

{
    public TextAsset festivalJson;

    private Festival[] festivalRules;

    public List<AudioClip>festAudios;

    void Awake()
    {
        LoadFestivalRules();
    }

    void LoadFestivalRules()
    {
        FestivalDataSet data =
            JsonUtility.FromJson<FestivalDataSet>(festivalJson.text);

        festivalRules = data.festivals;
    }

    /// <summary>
    /// Returns all festivals occurring on the given Gregorian date
    /// </summary>
    public List<Festival> GetFestivalsForDay(DateTime today)
    {
        List<Festival> list = new List<Festival>();

        string todayKey = today.ToString("yyyy-MM-dd");

        foreach (var rule in festivalRules)
        {
            if (rule.date == todayKey)
            {
                list.Add(rule);
            }
        }

        return list;
    }
}
