using MyThings.Events;
using MyThings.SaveSystem;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class LocalBundleManager
{
    private const string _BundlePath = "Bundles/";

    private CounterEvent m_LocalBundleLoadEvent;

    public List<string> LocalBundleNames = new List<string>();

    public event Action OnAllBundlesFinished;


    public LocalBundleManager()
    {
        m_LocalBundleLoadEvent = new CounterEvent(CheckAllBundlesFinished);
    }

    private static string GetBundlePath(string bundleName)
    {
        return _BundlePath + bundleName;
    }

    private void CheckAllBundlesFinished(int Success, int Failed)
    {
        Debug.Log($"All Bundles Done | Success: {Success}, Failed: {Failed}");
        OnAllBundlesFinished?.Invoke();
    }
    private AssetBundle BundleLoaded(LoadedData<AssetBundle> Data)
    {
        if (Data.IsDataLoaded && Data.IsTypeSame)
            return Data.FormatedData;
        return default;
    }

    public void LoadBundle(string bundleName,Action<LoadedData<AssetBundle>> OnSuccesCalback=null,Action<Exception> OnFailedCallback=null)
    {
        string bundlePath = GetBundlePath(bundleName);

        bundlePath.LoadDataThreaded<AssetBundle>(
            SaverAndLoader.SaveType.Binary,
            (data) =>
            {
                m_LocalBundleLoadEvent.OnSuccess();
                OnSuccesCalback?.Invoke(data);
            },
            (ex) =>
            {
                m_LocalBundleLoadEvent.OnFail();
                OnFailedCallback?.Invoke(ex);
            });
    }

    public void LoadAllBundles(Action<AssetBundle> OnSuccesCalback)
    {
        LoadAllBundlesName();
        m_LocalBundleLoadEvent.SetTotalCount(LocalBundleNames.Count);

        Debug.Log($"Found {LocalBundleNames.Count} bundles in folder");

        foreach (string filePath in LocalBundleNames)
        {
            string bundleName = Path.GetFileName(filePath);
            LoadBundle(bundleName,
                i =>
                {
                    var Asset = BundleLoaded(i);
                    if (Asset != null)
                        OnSuccesCalback(Asset);
                }
                );
        }
    }
    public void LoadAllBundlesName()
    {
        string fullPath = Path.Combine(Application.persistentDataPath, _BundlePath);

        if (!Directory.Exists(fullPath))
        {
            Debug.LogWarning("Bundle directory not found: " + fullPath);
            return;
        }

        LocalBundleNames = new List<string>(Directory.GetFiles(fullPath));
    }
    public void SaveBundle(string bundleName, AssetBundle bundle,Action OnSaveSuccesCalBack,Action<Exception> OnSaveFailCallBack)
    {
        string bundlePath = GetBundlePath(bundleName);
        bundle.SaveDataThreaded(bundlePath, SaverAndLoader.SaveType.Binary, OnSaveSuccesCalBack, OnSaveFailCallBack);
    }
    public bool DeleteBundle(string bundleName)
    {
        string path = Application.persistentDataPath+ GetBundlePath(bundleName);

        try
        {
            if (File.Exists(path))
            {
                File.Delete(path);
                Debug.Log("Deleted bundle: " + bundleName);
                return true;
            }
            else
            {
                Debug.LogWarning("Bundle not found: " + bundleName);
                return false;
            }
        }
        catch (Exception ex)
        {
            Debug.LogError("Failed to delete bundle: " + ex.Message);
            return false;
        }
    }
}