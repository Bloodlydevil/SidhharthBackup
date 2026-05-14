using Firebase;
using Firebase.Auth;
using Firebase.Analytics;
using MyThings.Timer;
using UnityEngine;
using UnityEngine.SceneManagement;
using Firebase.Extensions;

[DisallowMultipleComponent]
public class AuthManager : MonoBehaviour
{
    [SerializeField] private float m_sleepTime = 5;
    [SerializeField] private GameObject m_Login;

    private FirebaseAuth auth;
    //private FirebaseUser user;

    private void Awake()
    {
        SceneManager.LoadScene((int)SceneType.Transition, LoadSceneMode.Additive);
    }

    private void Start()
    {
        TimerManager.Create(1, FireBaseInitialize).Start();
        //FireBaseInitialize();
        //LoadNextLevel();
    }

    private void LoadNextLevel()
    {
        TimerManager.Create(m_sleepTime, () =>
        {
            SceneHandler.Instance.LoadLevel((int)SceneType.LessonSelector, TransitionType.None);
        }).Start();
    }

    private void CheckLogin()
    {
        //user = auth.CurrentUser; //  don’t reset auth again here

        //if (user != null)
        //{
        //    Debug.Log("User already logged in: " + user.Email);
        LoadNextLevel();
        //}
        //else
        //{
        //    Debug.Log("No user logged in.");
        //    m_Login.SetActive(true);
        //}
        //m_Login.SetActive(true);
    }

    private void FireBaseInitialize()
    {
        Debug.Log("Initializing Firebase...");

        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
        {
            var status = task.Result;

            if (status == DependencyStatus.Available)
            {
                Debug.Log("Firebase Analytics skipped in Editor/other platforms.");
                TimerManager.Create(1, () =>
                {
                    auth = FirebaseAuth.DefaultInstance;
                    FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
                    FirebaseAnalytics.LogEvent(FirebaseAnalytics.EventAppOpen);
                    Debug.Log("Firebase Auth initialized.");
                    CheckLogin();
                }).Start();
                

                // Then check login
                
            }
            else
            {
                Debug.LogError("Firebase init not available: " + status);
                m_Login.SetActive(true);
            }
        });
    }

    public void Logout()
    {
        if (auth != null)
        {
            auth.SignOut();
            Debug.Log("User logged out.");
        }
    }
}
