using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using static System.Net.WebRequestMethods;

public class BundleLoader : MonoBehaviour
{
    public string bundleURL= "https://github.com/Bloodlydevil/PrivateDataStorage/raw/refs/heads/main/makar";

    void Start()
    {
        StartCoroutine(LoadBundle());
    }

    IEnumerator LoadBundle()
    {
        UnityWebRequest www = UnityWebRequestAssetBundle.GetAssetBundle(bundleURL);
        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Error: " + www.error);
            yield break;
        }

        AssetBundle bundle = DownloadHandlerAssetBundle.GetContent(www);

        Debug.Log("Bundle Loaded!");

        GameObject prefab = bundle.LoadAsset<GameObject>("Online"); // your prefab name

        if (prefab == null)
        {
            Debug.LogError("Prefab not found!");
            yield break;
        }

        Instantiate(prefab);
    }
}