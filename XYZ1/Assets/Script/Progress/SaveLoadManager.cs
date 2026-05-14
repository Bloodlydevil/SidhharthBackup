using MyThings.SaveSystem;
using System;
using System.Collections.Generic;

public static class SaveLoadManager
{
    private const string _TracingDataSyncKey = "TracingData.txt";
    private const string _QuizzDataSyncKey = "QuizzData.txt";
    private const string _TracingDataUnSyncKey = "TracingDataUnSync.txt";
    private const string _QuizzDataUnSyncKey = "QuizzDataUnSync.txt";

    private static string GetNameKey(string ID,string key)
    {
        return ID + "_" + key;
    }
    private static Tracing_data LoadTracing(string ID,string Key)
    {
        var Data = GetNameKey(ID, Key).LoadDataJson<Tracing_data>();
        if (Data.IsDataLoaded)
        {
            return Data.FormatedData;
        }
        var dat = default(Tracing_data);
        dat.letter = ID;
        dat.events = new List<Tracing_data_event>();
        dat.SaveDataJson(GetNameKey(ID, Key));
        return dat;
    }
    private static void SaveTracing(Tracing_data data, string ID,string Key)
    {
        data.SaveDataJson(GetNameKey(ID, Key));
    }
    private static Quizz_data LoadQuizz(string ID,string Key)
    {
        var Data = GetNameKey(ID, Key).LoadDataJson<Quizz_data>();
        if (Data.IsDataLoaded)
        {
            return Data.FormatedData;
        }
        var dat = default(Quizz_data);
        dat.quiz_id = ID;

        dat.SaveDataJson(GetNameKey(ID, Key));
        return dat;
    }

    private static void SaveQuizzSync(Quizz_data data, string ID,string key)
    {
        data.SaveDataJson(GetNameKey(ID, key));
    }
    public static Tracing_data LoadTracingUnSync(string ID)
    {
        return LoadTracing(ID, _TracingDataUnSyncKey);
    }
    public static Tracing_data LoadTracingSync(string ID)
    {
        return LoadTracing(ID, _TracingDataSyncKey);
    }
    public static void SaveTracingUnSync(Tracing_data data, string ID)
    {
        SaveTracing(data, ID, _TracingDataUnSyncKey);
    }
    public static void SaveTracingSync(Tracing_data data, string ID)
    {
        SaveTracing(data, ID, _TracingDataSyncKey);
    }
    public static Quizz_data LoadQuizzUnSync(string ID)
    {
        return LoadQuizz(ID, _QuizzDataUnSyncKey);
    }
    public static Quizz_data LoadQuizzSync(string ID)
    {
        return LoadQuizz(ID, _QuizzDataSyncKey);
    }
    public static void SaveQuizzUnSync(Quizz_data data, string ID)
    {
        SaveQuizzSync(data, ID, _QuizzDataUnSyncKey);
    }
    public static void SaveQuizzSync(Quizz_data data, string ID)
    {
        SaveQuizzSync(data, ID, _QuizzDataSyncKey);
    }
    public static void MergeQuizzIntoSync(Quizz_data asyncData, string ID, bool clearUnSync = true)
    {
        // nothing to do
        if (asyncData.letters == null || asyncData.letters.Count == 0)
        {
            if (clearUnSync)
            {
                var cleared = default(Quizz_data);
                cleared.quiz_id = ID;
                cleared.letters = new List<Quizz_data_letter>();
                SaveQuizzUnSync(cleared, ID);
            }
            return;
        }

        var sync = LoadQuizzSync(ID);
        sync.letters ??= new List<Quizz_data_letter>();

        foreach (var aLetter in asyncData.letters)
        {
            int idx = sync.letters.FindIndex(l => l.letter == aLetter.letter);
            if (idx >= 0)
            {
                // struct copy, modify then assign back
                var sLetter = sync.letters[idx];

                if (sLetter.events == null)
                    sLetter.events = new List<Quizz_data_event>();

                if (aLetter.events != null && aLetter.events.Count > 0)
                    sLetter.events.AddRange(aLetter.events);

                sLetter.wrong_attempts += aLetter.wrong_attempts;
                sLetter.time_milli_sec += aLetter.time_milli_sec;
                sLetter.played_at = Math.Max(sLetter.played_at, aLetter.played_at);
                sLetter.completed = sLetter.completed || aLetter.completed;

                sync.letters[idx] = sLetter;
            }
            else
            {
                // new letter — add directly (ensure events list is not null)
                var newLetter = aLetter;
                if (newLetter.events == null)
                    newLetter.events = new List<Quizz_data_event>();
                sync.letters.Add(newLetter);
            }
        }

        // Update totals (additive)
        sync.total_wrong += asyncData.total_wrong;
        sync.total_time_milli_sec += asyncData.total_time_milli_sec;
        sync.total_questions = Math.Max(sync.total_questions, asyncData.total_questions);

        SaveQuizzSync(sync, ID);

        if (clearUnSync)
        {
            var cleared = default(Quizz_data);
            cleared.quiz_id = ID;
            cleared.letters = new List<Quizz_data_letter>();
            SaveQuizzUnSync(cleared, ID);
        }
    }
    public static void MergeTracingIntoSync(Tracing_data asyncData, string ID, bool clearUnSync = true)
    {
        if (asyncData.events == null || asyncData.events.Count == 0)
        {
            if (clearUnSync)
            {
                var cleared = default(Tracing_data);
                cleared.letter = ID;
                cleared.events = new List<Tracing_data_event>();
                SaveTracingUnSync(cleared, ID);
            }
            return;
        }

        var sync = LoadTracingSync(ID);
        sync.events ??= new List<Tracing_data_event>();

        // append events
        sync.events.AddRange(asyncData.events);

        // sum basic counters
        sync.attempts += asyncData.attempts;
        sync.guided_time_milli_sec += asyncData.guided_time_milli_sec;
        sync.unguided_time_milli_sec += asyncData.unguided_time_milli_sec;

        SaveTracingSync(sync, ID);

        if (clearUnSync)
        {
            var cleared = default(Tracing_data);
            cleared.letter = ID;
            cleared.events = new List<Tracing_data_event>();
            cleared.attempts = 0;
            cleared.guided_time_milli_sec = 0;
            cleared.unguided_time_milli_sec = 0;
            SaveTracingUnSync(cleared, ID);
        }
    }

}
