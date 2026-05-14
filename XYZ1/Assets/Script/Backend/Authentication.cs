using MyThings.Async;
using MyThings.Events;
using Newtonsoft.Json.Linq; // Make sure AsyncHandler is available
using System;
using System.Collections;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;


public class Authentication : MonoBehaviour
{
    private const string _AuthEndPoint = "https://namasteabc.com/api/auth/login"; 
    private const string _ProgressEndPoint = "https://namasteabc.com/api/progress";
    private const string _GetOtpEndPoint = "https://namasteabc.com/api/get-otp"; 
    private const string _ValidateOtpEndPoint = "https://namasteabc.com/api/validate-otp/";

    private static EventOnce<Action> m_LoginEvent = new();

    public static event Action OnLogginSuccess
    {
        add => m_LoginEvent += value;
        remove => m_LoginEvent -= value;
    }

    public static string AuthToken { get; private set; }

    #region Login Integration
    private void Start()
    {
        if(!string.IsNullOrEmpty(AuthToken))
        {
            Debug.LogWarning("Already authenticated. Skipping authentication.");
            return;
        }

        LoginAnonymous(UUIDManager.GetUUID(),
             onSuccess: OnLoginSuccessfull,
            onError: (ex) => {
                Debug.LogError($"Login failed: {ex.Message}");
            }
        );
    }
    public void LoginAnonymous(string uuid, Action<string> onSuccess = null, Action<Exception> onError = null)
    {
        AsyncHandler.Instance.RunTask(
            taskFunc: () => SendAnonymousLogin(uuid),
            onResult: onSuccess,
            onError: onError
        );
    }
    private async Task<string> SendAnonymousLogin(string uuid)
    {
        // Fill device info and metadata
        var meta = new MetaData {
            device_name = SystemInfo.deviceName,
            os = SystemInfo.operatingSystem,
            app_version = Application.version
        };

        var payloadObj = new AuthSendPayLoad {
            uuid = uuid,
            device_identifier = SystemInfo.deviceUniqueIdentifier,
            metaData = meta
        };

        var payload = JsonUtility.ToJson(payloadObj);

        using UnityWebRequest request = new UnityWebRequest(_AuthEndPoint, "POST");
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
    public void OnLoginSuccessfull(string response)
    {
        Debug.Log($"Login successful: {response}");
        AuthResponce authResponce = new AuthResponce(JToken.Parse(response));
        AuthToken = authResponce.accessToken;


        m_LoginEvent.Call(i => i?.Invoke(), i => i());

        StartCoroutine(LoginFlowRoutine());
    }

    private IEnumerator LoginFlowRoutine()
    {
        yield return FetchProgressRoutine();
        SendDataToServer();
    }



    #endregion


    #region OTP Integration

    // Triggered by Email Login Button
    public void RequestOtp(string email, Action<string> onSuccess, Action<Exception> onError)
    {
        AsyncHandler.Instance.RunTask(
            taskFunc: async () => 
            {
                var payload = JsonUtility.ToJson(new OtpSendPayLoad { email = email });
                return await SendJsonRequest(_GetOtpEndPoint, payload, useAuth: true);
            },
            onResult: onSuccess,
            onError: onError
        );
    }

    // Triggered by Verify Button
    public void ValidateOtp(string email, int otp, Action<string> onSuccess, Action<Exception> onError)
    {
        AsyncHandler.Instance.RunTask(
            taskFunc: async () => 
            {
                
                var payload = JsonUtility.ToJson(new OtpSendPayLoad { email = email, otp = otp });
                // Validation usually establishes a new session, but check if we need current token
                return await SendJsonRequest(_ValidateOtpEndPoint, payload, useAuth: false); 
            },
            onResult: (response) => 
            {
                // Validation returns a User object with a new accessToken
                var json = JObject.Parse(response);

                if (json["user"] != null)
                {
                    OnLoginSuccessfull(response);
                }
                else if (json["device_info"] != null)
                {
                    throw new Exception("Device limit reached. Logout from another device.");
                }
                else
                {
                    throw new Exception("Unexpected server response.");
                }
                onSuccess?.Invoke(response);
            },
            onError: onError
        );
    }

    // Helper to reuse WebRequest logic
    private async Task<string> SendJsonRequest(string url, string payload, bool useAuth, bool retry = true)
    {
        using UnityWebRequest request = new UnityWebRequest(url, "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(payload);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");

        if (useAuth)
            request.SetRequestHeader("Authorization", $"Bearer {AuthToken}");

        var operation = request.SendWebRequest();
        while (!operation.isDone) await Task.Yield();

        if (request.result == UnityWebRequest.Result.Success)
            return request.downloadHandler.text;

        // Token expired
        if (request.responseCode == 401 && retry)
        {
            Debug.LogWarning("Token expired. Refreshing...");

            var uuid = UUIDManager.GetUUID();
            var loginResponse = await SendAnonymousLogin(uuid);

            AuthResponce authResponce = new AuthResponce(JToken.Parse(loginResponse));
            AuthToken = authResponce.accessToken;

            return await SendJsonRequest(url, payload, useAuth, false);
        }


        // Rate Limit
        if (request.responseCode == 429)
        {
            throw new Exception("Too many requests. Please wait before trying again.");
        }

        if (request.responseCode >= 500 && retry)
        {
            await Task.Delay(1000);
            return await SendJsonRequest(url, payload, useAuth, false);
        }

        throw new Exception(request.downloadHandler.text);
    }


    #endregion




    #region Static
    private async Task<string> SendProgressToServer(Progress_data data)
    {
        var payload = BuildPayload(data.tracing, data.quizzes);
        //var payload = JsonUtility.ToJson(data);
        Debug.Log(payload);
        using UnityWebRequest request = new UnityWebRequest(_ProgressEndPoint, "POST");
        byte[] bodyRaw = Encoding.UTF8.GetBytes(payload);
        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        request.SetRequestHeader("Authorization", $"Bearer {AuthToken}");
        var operation = request.SendWebRequest();
        while (!operation.isDone)
            await Task.Yield();
        if (request.result != UnityWebRequest.Result.Success)
        {
            throw new Exception($"HTTP Error: {request.responseCode}\n{request.error}\n{request.downloadHandler.text}");
        }
        return request.downloadHandler.text;
    }
    private string BuildPayload(Tracing_data[] tracing, Quizz_data[] quizzes)
    {
        var progressObj = new JObject();

        if (tracing != null && tracing.Length > 0)
            progressObj["tracing"] = JArray.FromObject(tracing);

        if (quizzes != null && quizzes.Length > 0)
            progressObj["quiz"] = JArray.FromObject(quizzes); 

        var root = new JObject
        {
            ["progress"] = progressObj
        };

        return root.ToString(); 
    }
    


    public static void SendDataToServer()
    {
        if(string.IsNullOrEmpty(AuthToken))
        {
            Debug.LogWarning("Authentication token is empty. Cannot send progress data.");
            return;
        }
        Progress_data data = new Progress_data
        {
            tracing = ProgressTrack.Instance.GetAllTracingData(),
            quizzes = ProgressTrack.Instance.GetAllQuizzData()
        };

        // AsyncHandler.Instance.RunTask(
        //     taskFunc: () => SendProgressToServer(data),
        //     onResult: (result) =>
        //     {
        //         Debug.Log($"Prosses Info Send: {result}");
        //         ProgressTrack.Instance.QuizzDataSend();
        //         ProgressTrack.Instance.TracingDataSend();
        //         // You can handle the result here if needed
        //     },
        //     onError: (ex) =>
        //     {
        //         Debug.LogError($"Failed to send progress info: {ex.Message}");
        //     }
        // );
    }

    #endregion

    private IEnumerator FetchProgressRoutine()
    {
        using UnityWebRequest request = UnityWebRequest.Get(_ProgressEndPoint);
        request.SetRequestHeader("Authorization", $"Bearer {AuthToken}");

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            Debug.Log("Progress Synced: " + request.downloadHandler.text);
            // Apply progress here later
        }
        else
        {
            Debug.LogWarning("Progress fetch failed.");
        }
    }

}
