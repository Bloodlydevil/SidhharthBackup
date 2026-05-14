using MyThings.Async;
using MyThings.Timer;
using Newtonsoft.Json.Linq;
using System;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public static class ProgressServerHandler
{
    private const string _ProgressEndPoint = "https://namasteabc.com/api/progress"; // Set your progress endpoint here


    private const int _DelayBetwenSends = 1000; // Delay in milliseconds between sending each progress data

    public static void SendAllUnSyncedProgressToServer()
    {
        var unsyncedData = ProgressStorageHandler.GetAllUnSyncedProgress();
        if (unsyncedData == null || unsyncedData.Count == 0)
        {
            Debug.Log("No unsynced progress data to send.");
            return;
        }

        Scheduler scheduler = new Scheduler(_DelayBetwenSends);

        foreach (var data in unsyncedData)
        {
            scheduler.Schedule(() =>
            {
                SendProgressDataToServer(data);
            });
        }
    }
    public static void SendProgressDataToServer(IProgressData obj)
    {
        if (string.IsNullOrEmpty(Authentication.AuthToken))
        {
            Debug.LogWarning("Authentication token is empty. Cannot send progress data.");
            return;
        }
        var payload = BuildPayload(null, obj);
        AsyncHandler.Instance.RunTask(
            taskFunc: () => SendProgressDataToServer(payload.ToString()),
            onResult: (result) =>
            {
                Debug.Log($"Prosses Info Send: ");
                Debug.Log(result);
                //Tell ProgressTrack2 that Data is Send .. adn sync this data to local data

                ProgressStorageHandler.SaveProgressSync(obj);

            },
            onError: (ex) =>
            {
                Debug.LogError($"Failed to send progress info: {ex.Message}");
                // tell ProgressTrack2 that Data is not Send .. and save this data to local data for retry later

                //_progressTrack.SaveProgressUnSync(obj);
            }
        );
    }

    private static async Task<string> SendProgressDataToServer(string Payload)
    {
        using UnityWebRequest request = new UnityWebRequest(_ProgressEndPoint, "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(Payload);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("Authorization", $"Bearer {Authentication.AuthToken}");
        var operation = request.SendWebRequest();
        while (!operation.isDone)
            await Task.Yield();
        if (request.result != UnityWebRequest.Result.Success)
        {
            throw new Exception($"HTTP Error: {request.responseCode}\n{request.error}\n{request.downloadHandler.text}");
        }
        return request.downloadHandler.text;
    }
    private static JObject BuildPayload(JObject obj,IProgressData data)
    {
        obj ??= new JObject();

        obj[data.GetType().Name] = JObject.FromObject(data);

        return obj;
    }
}
