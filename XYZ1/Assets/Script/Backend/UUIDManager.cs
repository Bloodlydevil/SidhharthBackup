using UnityEngine;
public static class UUIDManager
{
    private const string _UUID_KEY = "device_uuid";

    public static string GetUUID()
    {
        if (!PlayerPrefs.HasKey(_UUID_KEY))
        {
            string newUUID;
#if UNITY_ANDROID && !UNITY_EDITOR
            newUUID = GetAndroidID();
#else
            newUUID = System.Guid.NewGuid().ToString();
#endif
            PlayerPrefs.SetString(_UUID_KEY, newUUID);
            PlayerPrefs.Save();
        }

        return PlayerPrefs.GetString(_UUID_KEY);
    }
        public static string GetAndroidID()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        using (AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer")) {
            using (AndroidJavaObject activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity")) {
                using (AndroidJavaClass secure = new AndroidJavaClass("android.provider.Settings$Secure")) {
                    string androidID = secure.CallStatic<string>("getString", activity.Call<AndroidJavaObject>("getContentResolver"), "android_id");
                    return androidID;
                }
            }
        }
#else
        return "Editor_Device";
#endif
    }
}
