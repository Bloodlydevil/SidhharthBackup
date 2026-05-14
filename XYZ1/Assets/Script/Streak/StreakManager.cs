using System;
using UnityEngine;
public class StreakManager
{
    private const string _LAST_LOGIN_KEY = "LastLoginDate";
    private const string _STREAK_KEY = "LoginStreak";


    private static int m_CurrentStreak = -1;

    public static int GetCurrentStreak()
    {
        if(m_CurrentStreak < 0)
        {
            CheckDailyStreak();
        }
        return m_CurrentStreak;
    }
    private static void CheckDailyStreak()
    {
        string lastLoginStr = PlayerPrefs.GetString(_LAST_LOGIN_KEY, "");
        DateTime today = DateTime.Today;

        if (DateTime.TryParse(lastLoginStr, out DateTime lastLogin))
        {
            int dayDifference = (today - lastLogin.Date).Days;

            if (dayDifference == 1)
            {
                // Continued streak
                m_CurrentStreak = PlayerPrefs.GetInt(_STREAK_KEY, 1) + 1;
            }
            else if (dayDifference > 1)
            {
                // Missed a day
                m_CurrentStreak = 1;
                Debug.Log("Streak reset.");
            }
            else
            {
                // Already logged in today
                m_CurrentStreak = PlayerPrefs.GetInt(_STREAK_KEY, 1);
            }
        }
        else
        {
            // First time login
            m_CurrentStreak = 1;
        }

        PlayerPrefs.SetInt(_STREAK_KEY, m_CurrentStreak);
        PlayerPrefs.SetString(_LAST_LOGIN_KEY, today.ToString());
        PlayerPrefs.Save();
    }

    public void ResetStreak()
    {
        m_CurrentStreak = 0;
        PlayerPrefs.SetInt(_STREAK_KEY, 0);
        PlayerPrefs.DeleteKey(_LAST_LOGIN_KEY);
        PlayerPrefs.Save();
        Debug.Log("Streak manually reset.");
    }
}
