using MyThings.ExtendableClass;
using System.Collections.Generic;
using UnityEngine;
public class ProgressTrack :Singleton_D<ProgressTrack>
{
    [SerializeField] private TracingLessonItemSO[] m_Characters; // Array of characters in the game
    [SerializeField] private MCQLessonItemSO[] m_QuizItems; // Array of tracing items in the game

    public Dictionary<string,Tracing_data> TracingDataDictionary = new Dictionary<string, Tracing_data>();
    public Dictionary<string, Quizz_data> QuizzDataDictionary = new Dictionary<string, Quizz_data>();

    protected override void Awake()
    {
        base.Awake();
        if (!Alive)
            return;

        for (int i = 0; i < m_Characters.Length; i++)
        {
            TracingDataDictionary.Add(m_Characters[i].Character.NameID, SaveLoadManager.LoadTracingSync(m_Characters[i].Character.NameID));
        }
        for (int i = 0; i < m_QuizItems.Length; i++)
        {
            var id = m_QuizItems[i].GetCombindCharactesID();
            QuizzDataDictionary.Add(id, SaveLoadManager.LoadQuizzSync(id));
        }
    }
    public Tracing_data[] GetAllTracingData()
    {
        var data = new List<Tracing_data>();
        foreach (var item in TracingDataDictionary)
        {
            if (item.Value.events == null||item.Value.events.Count==0)
                continue;
            data.Add(item.Value);
        }
        if(data.Count == 0)
            return null;
        return data.ToArray();
    }
    public Quizz_data[] GetAllQuizzData()
    {
        var data = new List<Quizz_data>();
        foreach (var item in QuizzDataDictionary)
        {
            if (item.Value.letters == null|| item.Value.letters.Count == 0)
                continue;
            data.Add(item.Value);
        }
        if(data.Count == 0)
            return null;
        return data.ToArray();
    }
    public void AppCloseSave()
    {
        foreach (var data in TracingDataDictionary)
        {
            SaveLoadManager.SaveTracingSync(data.Value, data.Key);
        }
        foreach (var data in QuizzDataDictionary)
        {
            SaveLoadManager.SaveQuizzSync(data.Value, data.Key);
        }
        Authentication.SendDataToServer();
    }
    public void QuizzDataSend()
    {
        foreach (var kvp in QuizzDataDictionary)
        {
            // Merge the runtime (async) data into persistent sync
            SaveLoadManager.MergeQuizzIntoSync(kvp.Value, kvp.Key, clearUnSync: true);
        }

        // dictionary is just runtime async store — clear it
        QuizzDataDictionary.Clear();
    }

    public void TracingDataSend()
    {
        foreach (var kvp in TracingDataDictionary)
        {
            SaveLoadManager.MergeTracingIntoSync(kvp.Value, kvp.Key, clearUnSync: true);
        }

        TracingDataDictionary.Clear();
    }
    private void OnDestroy()
    {
        if (!Alive)
            return;
        foreach (var data in TracingDataDictionary)
        {
            SaveLoadManager.SaveTracingSync(data.Value, data.Key);
        }
        foreach (var data in QuizzDataDictionary)
        {
            SaveLoadManager.SaveQuizzSync(data.Value, data.Key);
        }
    }
}