using System.Collections.Generic;
using UnityEngine;

public class QuizzProgressTrack
{
    public Quizz_data m_Data;
    private Quizz_data_letter m_quizzDataLetter;
    //private string m_ID;
    private float m_QuizzStartTime;
    private float m_QuizzLetterStartTime;
    
    public QuizzProgressTrack(string ID)
    {
        //m_ID = ID;

        m_Data = ProgressStorageHandler.LoadUnSyncProgressData<Quizz_data>(new Quizz_data { quiz_id = ID });

        m_Data.quiz_id = ID;

        m_Data.total_questions = ID.Length;

        //Old Verson

        //if (!ProgressTrack.Instance.QuizzDataDictionary.TryGetValue(ID, out m_Data))
        //{
        //    m_Data = new Quizz_data();
        //    ProgressTrack.Instance.QuizzDataDictionary[ID] = m_Data;
        //}

        if (m_Data.letters == null)
        {
            m_Data.letters = new List<Quizz_data_letter>();
            m_Data.total_questions = ID.Length;
        }
    }
    public void StartLetter(string letter)
    {
        m_QuizzStartTime = Time.time;
        m_quizzDataLetter = new Quizz_data_letter
        {
            letter = letter,
            time_milli_sec = 0,
            wrong_attempts = 0,
            events = new List<Quizz_data_event>()
        };
        m_QuizzLetterStartTime= Time.time;
    }
    public void FinishLetter(bool answer)
    {
        m_quizzDataLetter.completed = true;
        m_quizzDataLetter.played_at = System.DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        m_quizzDataLetter.time_milli_sec = (int)((Time.time - m_QuizzLetterStartTime) * 1000);
        m_quizzDataLetter.events.Add(new Quizz_data_event { answer = answer, time_milli_sec = m_quizzDataLetter.time_milli_sec });
        if (!answer)
        {
            m_quizzDataLetter.wrong_attempts++;
            m_Data.total_wrong++;
        }
        else
        {
            m_Data.letters ??= new List<Quizz_data_letter>();
            m_Data.letters.Add(m_quizzDataLetter);

            m_Data.total_time_milli_sec = (int)((Time.time - m_QuizzStartTime) * 1000);

            //ProgressTrack.Instance.QuizzDataDictionary[m_ID] = m_Data;
        }
    }
    public void AbandonEverything()
    {
        m_quizzDataLetter.completed = false;
        m_quizzDataLetter.played_at = System.DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        m_quizzDataLetter.time_milli_sec = (int)((Time.time - m_QuizzLetterStartTime) * 1000);
        m_quizzDataLetter.events.Add(new Quizz_data_event { answer = false, time_milli_sec = m_quizzDataLetter.time_milli_sec });
        m_quizzDataLetter.wrong_attempts++;
        m_Data.total_wrong++;
        m_Data.letters ??= new List<Quizz_data_letter>();
        m_Data.letters.Add(m_quizzDataLetter);
        m_Data.total_time_milli_sec = (int)((Time.time - m_QuizzStartTime) * 1000);

        Finish();
        //ProgressTrack.Instance.QuizzDataDictionary[m_ID] = m_Data;
        //ProgressTrack.Instance.AppCloseSave();
    }
    public void Finish()
    {
        ProgressStorageHandler.SaveProgressUnSync(m_Data);

        ProgressServerHandler.SendProgressDataToServer(m_Data);
    }
}
