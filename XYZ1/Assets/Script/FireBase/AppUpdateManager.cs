using UnityEngine;
using Unity.Services.RemoteConfig;
using Unity.Services.Authentication;
using Unity.Services.Core;
using System;
using System.Collections;
using UnityEngine.UI;

public class AppUpdateManager : MonoBehaviour
{
    [Header("UI Reference")]
    [SerializeField] GameObject updateNotificationBox; // The small box UI
    [SerializeField] Button appStoreButton;
    [SerializeField] float displayDuration = 7.0f;     // Time before it swipes away

    private static bool hasDismissedUpdate = false;

    public struct userAttributes { }
    public struct appAttributes { }

    async void Awake()
    {
        if (updateNotificationBox != null) updateNotificationBox.SetActive(false);

        if (hasDismissedUpdate)
        {
            updateNotificationBox.SetActive(false);
            return;
        }

        await UnityServices.InitializeAsync();
        
        try 
        {
            // Initialize with Safety
            await UnityServices.InitializeAsync();
            
            if (!AuthenticationService.Instance.IsSignedIn)
            {
                await AuthenticationService.Instance.SignInAnonymouslyAsync();
            }

            // Fetch data
            RemoteConfigService.Instance.FetchCompleted += OnConfigFetched;
            RemoteConfigService.Instance.FetchConfigs(new userAttributes(), new appAttributes());
        }
        catch (Exception e)
        {
            // If there no internet
            Debug.LogWarning("Remote Config failed: " + e.Message);
        }
    }
    void Start()
    {
        appStoreButton.onClick.AddListener(OnNotificationBoxClicked);
    }

    void OnConfigFetched(ConfigResponse response)
    {
        string key = "latest_version_android";
    
        #if UNITY_IOS
            key = "latest_version_ios";
        #endif

        string cloudVersionStr = RemoteConfigService.Instance.appConfig.GetString(key, Application.version);

        Version local = new Version(Application.version);
        Version remote = new Version(cloudVersionStr);

        if (remote > local)
        {
            ShowNotification();
        }
    }

    void ShowNotification()
    {
        updateNotificationBox.SetActive(true);
        StartCoroutine(AutoSwipeTimer());
    }

    IEnumerator AutoSwipeTimer()
    {
        yield return new WaitForSeconds(displayDuration);
        SwipeUpAndHide();
    }

    public void OnNotificationBoxClicked()
    {
        #if UNITY_ANDROID
            // Android link
            Application.OpenURL("market://details?id=com.NamasteABC");
        #elif UNITY_IOS
            // Application.OpenURL("https://apps.apple.com/app/");
        #else
            // Fallback for Editor testing
            Debug.Log("Store URL not configured for this platform.");
        #endif
    }

    private void SwipeUpAndHide()
    {
        updateNotificationBox.SetActive(false);
        hasDismissedUpdate = true;
    }
}