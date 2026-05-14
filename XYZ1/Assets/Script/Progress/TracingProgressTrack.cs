using System;
using UnityEngine;


public class TracingProgressTrack
{
    private Tracing_data m_Data;
    //private readonly string m_ID;
    private float m_Time;
    
    // using TryGetValue to safely check for the key, and initializing the events list to prevent null references.
    public TracingProgressTrack(string ID)
    {
        //m_ID = ID;

        m_Data = ProgressStorageHandler.LoadUnSyncProgressData<Tracing_data>(new Tracing_data { letter = ID });

        m_Data.letter = ID;

        // Old Verson

        //if (!ProgressTrack.Instance.TracingDataDictionary.TryGetValue(ID, out m_Data))
        //{
        //    m_Data = new Tracing_data();
        //    ProgressTrack.Instance.TracingDataDictionary[ID] = m_Data;
        //}


        m_Data.events ??= new System.Collections.Generic.List<Tracing_data_event>();
    }
    public void StartTimer()
    {
        m_Time = Time.time;
    }
    public void FinishTimer(TracingState mode)
    {
        var time = (int)((Time.time - m_Time) * 1000);
        if(mode==TracingState.Learning)
            m_Data.guided_time_milli_sec += time;
        else
        {
            m_Data.unguided_time_milli_sec += time;
            m_Data.attempts++;
        }
        m_Data.events.Add(new Tracing_data_event { mode = mode.GetTracingType(), time_milli_sec = time, played_at = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds(), completed = true });
        //ProgressTrack.Instance.TracingDataDictionary[m_ID] = m_Data;
    }
    public void AbandonEverything(TracingState mode)
    {

        var time = (int)((Time.time - m_Time) * 1000);
        if (mode == TracingState.Learning)
            m_Data.guided_time_milli_sec += time;
        else
        {
            m_Data.unguided_time_milli_sec += time;
            m_Data.attempts++;
        }
        m_Data.events.Add(new Tracing_data_event { mode = mode.GetTracingType(), time_milli_sec = time, completed = false });

        // Firstly Save Localy Then Send To Server, to avoid data loss in case of network issues

        Finish();

        //ProgressTrack.Instance.TracingDataDictionary[m_ID] = m_Data;

        //ProgressTrack.Instance.AppCloseSave();
    }
    public void Finish()
    {
        ProgressStorageHandler.SaveProgressUnSync(m_Data);

        ProgressServerHandler.SendProgressDataToServer(m_Data);
    }
}
