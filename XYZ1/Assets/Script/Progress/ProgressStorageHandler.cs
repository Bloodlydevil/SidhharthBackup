using MyThings.Extension;
using MyThings.SaveSystem;
using MyThings.Window.Windows;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public static class ProgressStorageHandler
{
    private const string RootFolder = "ProgressData";
    private const string UnSyncFolder = "unsync";
    private const string SyncFolder = "sync";

    // ------------------------------------------------------

    private static string GetFileName(IProgressData data)
        => $"{data.StorageName}.json";

    private static string GetUnSyncPath(IProgressData data)
        => Path.Combine(RootFolder, UnSyncFolder, GetFileName(data));

    private static string GetSyncPath(IProgressData data)
        => Path.Combine(RootFolder, SyncFolder, GetFileName(data));

    public static t LoadUnSyncProgressData<t>(IProgressData data) where t : IProgressData
    {
        var path = GetUnSyncPath(data);
        var loaded = path.LoadDataJson<t>();
        if (!loaded.IsDataLoaded || !loaded.IsTypeSame)
            return default;
        return loaded.FormatedData;
    }


    public static void SaveProgressUnSync(IProgressData data)
    {
        var path = GetUnSyncPath(data);

        var loaded = path.LoadDataJson<IProgressData>();

        IProgressData finalData =
            loaded.IsDataLoaded&&loaded.IsTypeSame
                ? loaded.FormatedData.Merge(data)
                : data;

        finalData.SaveDataJson(path);
    }

    public static void SaveProgressSync(IProgressData data)
    {
        // When saving Synced I Am sure I Have Latest UnSynced Data 
        // So After That I Can Delete UnSynced Data If Exist To Avoid Confusion

        var path = GetSyncPath(data);

        var loaded = path.LoadDataJson<IProgressData>();

        IProgressData finalData =
            loaded.IsDataLoaded
                ? loaded.FormatedData.Merge(data)
                : data;
        try
        {
            finalData.SaveDataJson(path);
            GetUnSyncPath(data).DeleteData();
        }
        catch
        {

        }
    }

    public static List<IProgressData> GetAllUnSyncedProgress()
    {
        List<IProgressData> list = new();

        var folder = Path.Combine(
            Application.persistentDataPath,
            RootFolder,
            UnSyncFolder
        );

        if (!Directory.Exists(folder))
            return list;

        var files = Directory.GetFiles(folder, "*.json");

        foreach (var file in files)
        {
            var loaded = file.LoadDataJsonCompletePath<IProgressData>();

            if (!loaded.IsDataLoaded||!loaded.IsTypeSame)
                continue;

            if (loaded.FormatedData != null)
                list.Add(loaded.FormatedData);
        }

        return list;
    }

    public static void ClearAllUnSynced()
    {
        var folder = Path.Combine(
            Application.persistentDataPath,
            RootFolder,
            UnSyncFolder
        );

        if (!Directory.Exists(folder))
            return;

        Directory.Delete(folder, true);
    }
}

/// <summary>
/// Each progress data class should implement a way to merge same type of data
/// </summary>
public interface IProgressData
{
    public string StorageName { get; }
    public string NetworkName { get; }
    public IProgressData Merge(IProgressData other);
}