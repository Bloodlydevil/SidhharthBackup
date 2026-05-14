using Firebase;
using Firebase.Messaging;
using Firebase.Database;
using UnityEngine;
using System;

public class FirebaseTracking : MonoBehaviour
{
    void Start()
    {
        FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
        {
            FirebaseMessaging.TokenReceived += OnTokenReceived;

            // Save last open time
            string userId = SystemInfo.deviceUniqueIdentifier;
            string lastOpen = DateTime.UtcNow.ToString("o");
            FirebaseDatabase.DefaultInstance.GetReference("users/" + userId + "/last_open")
                .SetValueAsync(lastOpen);
        });
    }

    void OnTokenReceived(object sender, TokenReceivedEventArgs token)
    {
        string userId = SystemInfo.deviceUniqueIdentifier;
        FirebaseDatabase.DefaultInstance.GetReference("users/" + userId + "/fcm_token")
            .SetValueAsync(token.Token);
    }
}
