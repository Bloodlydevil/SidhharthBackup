using System;
using UnityEngine;
using Firebase.Auth;
using TMPro;
using UnityEngine.UI;
using MyThings.Timer;

public class PhoneLogin : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Button m_SendOTP;
    [SerializeField] private Button m_VerifyOTP;
    [SerializeField] private TextMeshProUGUI m_Countdown;
    [SerializeField] private TMP_InputField m_PhoneNumberInput;
    [SerializeField] private TMP_InputField m_OTPInput;

    private FirebaseAuth m_auth;
    private string m_verificationId;
    private TimerCountdown m_Resend;

    private void Start()
    {
        m_auth = FirebaseAuth.DefaultInstance;

        // Initially disable OTP input and buttons
        m_SendOTP.interactable = false;
        m_VerifyOTP.interactable = false;
        m_OTPInput.interactable = false;

        // Listen to input changes
        m_PhoneNumberInput.onValueChanged.AddListener(OnPhoneNumberChanged);
        m_OTPInput.onValueChanged.AddListener(OnOTPChanged);

        // Button actions
        m_SendOTP.onClick.AddListener(() =>
        {
            string phoneNumber = "+91" + m_PhoneNumberInput.text.Trim(); // Example: India code
            SendOTP(phoneNumber);
        });

        m_VerifyOTP.onClick.AddListener(() =>
        {
            VerifyOTP(m_OTPInput.text.Trim());
        });

        m_Countdown.text = "";

        m_Resend = new TimerCountdown(30, (time) =>
        {
            m_Countdown.text = $"{time}";
        }, () =>
        {
            m_Countdown.text = "";
            m_SendOTP.interactable = true;
            m_Resend.MaxTime= 30;
        }, true);
    }

    private void OnPhoneNumberChanged(string input)
    {
        // Enable Send OTP only if phone number is exactly 10 digits
        m_SendOTP.interactable = input.Length == 10 && long.TryParse(input, out _);
    }

    private void OnOTPChanged(string input)
    {
        // Enable Verify button only when OTP has 6 digits
        m_VerifyOTP.interactable = input.Length == 6 && int.TryParse(input, out _);
    }

    private void SendOTP(string phoneNumber)
    {
        // Disable Send button once clicked
        m_SendOTP.interactable = false;
        m_Resend.Start();

        var options = new PhoneAuthOptions
        {
            PhoneNumber = phoneNumber,
            TimeoutInMilliseconds = (uint)TimeSpan.FromSeconds(30).TotalMilliseconds,
            ForceResendingToken = null
        };

        PhoneAuthProvider provider = PhoneAuthProvider.GetInstance(m_auth);
        provider.VerifyPhoneNumber(
            options,
            verificationCompleted: (credential) =>
            {
                Debug.Log("Auto Verification Success!");
                SignInWithPhoneAuthCredential(credential);
            },
            verificationFailed: (error) =>
            {
                Debug.LogError("Phone verification failed: " + error);
                m_SendOTP.interactable = true; // Allow retry
            },
            codeSent: (id, token) =>
            {
                Debug.Log("OTP code sent to: " + phoneNumber);
                m_verificationId = id;

                // Enable OTP input
                m_OTPInput.interactable = true;
            },
            codeAutoRetrievalTimeOut: (id) =>
            {
                Debug.Log("Auto-retrieval timeout: " + id);
            }
        );
    }

    private void VerifyOTP(string otpCode)
    {
        var credential = PhoneAuthProvider.GetInstance(m_auth).GetCredential(m_verificationId, otpCode);
        SignInWithPhoneAuthCredential(credential);
    }

    private void SignInWithPhoneAuthCredential(PhoneAuthCredential credential)
    {
        m_auth.SignInWithCredentialAsync(credential).ContinueWith(task =>
        {
            if (task.IsCanceled)
            {
                Debug.LogWarning("Phone Auth canceled.");
                return;
            }
            if (task.IsFaulted)
            {
                Debug.LogError("Phone Auth error: " + task.Exception);
                return;
            }

            FirebaseUser newUser = task.Result;

            Debug.LogFormat("Phone Auth success: {0} ({1})", newUser.PhoneNumber, newUser.UserId);

            SceneHandler.Instance.LoadLevel((int)SceneType.LessonSelector, TransitionType.None);
        });
    }
}
