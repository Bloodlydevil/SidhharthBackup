using MyThings.Async;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class ServerBundleManager
{
    public string apiURL = "https://raw.githubusercontent.com/yourrepo/config.json";

    private List<BundleInfo> m_AllBundlesInfo;
    public HashSet<string> BundleNames=new HashSet<string>();

    private async Task<string> GetAllBundleName(string payload)
    {
        using UnityWebRequest request = new UnityWebRequest(apiURL, "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(payload);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        var operation = request.SendWebRequest();

        while (!operation.isDone) await Task.Yield();

        if (request.result != UnityWebRequest.Result.Success)
        {
            throw new Exception($"HTTP Error: {request.responseCode}\n{request.error}\n{request.downloadHandler.text}");
        }

        return request.downloadHandler.text;
    }
    private async Task<string> FetchBundleData(string payload)
    {
        using UnityWebRequest request = new UnityWebRequest(apiURL, "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(payload);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        var operation = request.SendWebRequest();

        while (!operation.isDone) await Task.Yield();

        if (request.result != UnityWebRequest.Result.Success)
        {
            throw new Exception($"HTTP Error: {request.responseCode}\n{request.error}\n{request.downloadHandler.text}");
        }

        return request.downloadHandler.text;

    }
    private void BundleNamesLoaded(string data)
    {
        m_AllBundlesInfo = JsonUtility.FromJson<BundleList>(data).bundles;
        Debug.Log("BundleNames Loaded");
    }
    private AssetBundle BundleDataLoaded(string result)
    {

        AssetBundle bundleData = JsonUtility.FromJson<AssetBundle>(result);

        Debug.Log("Bundle fetched: " + bundleData.name);

        return bundleData;
    }
    public void LoadBundlesName(Action OnNameLoadCallBack)
    {
        AsyncHandler.Instance.RunTask(
            taskFunc: () => GetAllBundleName("hi"),
            onResult: i=> { 
                BundleNamesLoaded(i);
                OnNameLoadCallBack();
            },
            onError: i => Debug.Log(i)
        );
    }

    public void LoadBundle(string bundleName,Action<AssetBundle> BundleDataFetchCallBack,Action BundleFailedToLoad=null)
    {
        AsyncHandler.Instance.RunTask(
            taskFunc: () => FetchBundleData(bundleName),
            onResult: i =>
            {
                var BundleData = BundleDataLoaded(i);
                BundleDataFetchCallBack(BundleData);
            },
            onError: i => BundleFailedToLoad?.Invoke()
        );
    }
    public HashSet<string> GetBundleName()
    {
        if(BundleNames!=null&& BundleNames.Count != 0) return BundleNames;

        foreach (var bundle in m_AllBundlesInfo)
        {
            BundleNames.Add(bundle.name);
        }
        return BundleNames;
    }
}