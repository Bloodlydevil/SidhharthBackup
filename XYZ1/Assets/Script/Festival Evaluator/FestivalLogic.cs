using UnityEngine;
using System;
using MyThings.ExtendableClass;

public class FestivalLogic : Singleton<FestivalLogic>
{
    [SerializeField] private TextAsset festivalJson;
    private FestivalDataSet _data;

    protected override void Awake()
    {
        base.Awake(); 
        
        if (Alive) // Only load if this is the valid singleton instance
        {
            LoadData();
        }
    }

    private void LoadData()
    {
        if (festivalJson != null)
        {
            _data = JsonUtility.FromJson<FestivalDataSet>(festivalJson.text);
        }
    }

    public bool HasFestivalStarted(string festivalId)
    {
        if (_data == null || _data.festivals == null) return true;

        foreach (var rule in _data.festivals)
        {
            if (rule.id == festivalId)
            {
                if (DateTime.TryParse(rule.date, out DateTime festivalDate))
                {
                    return DateTime.Today >= festivalDate;
                }
                return true;
            }
        }
        return false;
    }

    public DateTime GetDateById(string festivalId)
    {
        if (_data == null || _data.festivals == null) return DateTime.MaxValue;
        foreach (var rule in _data.festivals)
        {
            if (rule.id == festivalId)
                return DateTime.Parse(rule.date);
        }
        return DateTime.MaxValue;
    }
}