using System;
using System.Text;
using System.Threading.Tasks;
using MyThings.Async;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using MyThings.Timer;
using Newtonsoft.Json.Linq;

public class EmailLogin : MonoBehaviour
{
    [Header("Screens")]
    [SerializeField] private GameObject emailPanel;
    [SerializeField] private GameObject otpPanel;

    [Header("Email Screen")]
    [SerializeField] private TMP_InputField emailInput;
    [SerializeField] private Button requestOtpBtn;
    [SerializeField] private TextMeshProUGUI emailErrorText;

    [Header("OTP Screen")]
    [SerializeField] private TMP_InputField otpInput;
    [SerializeField] private Button verifyBtn;
    [SerializeField] private Button resendBtn;
    [SerializeField] private TextMeshProUGUI otpErrorText;
    [SerializeField] private TextMeshProUGUI timerText;

    [Header("Cancel Button")]
    [SerializeField] private Button cancelButton;
    [SerializeField] private Authentication authentication;


    private TimerCountdown resendTimer;

    private void Start()
    {
        emailErrorText.text = "";
        otpErrorText.text = "";
        otpPanel.SetActive(false);

        requestOtpBtn.onClick.AddListener(OnRequestOTP);
        verifyBtn.onClick.AddListener(OnVerifyOTP);
        resendBtn.onClick.AddListener(OnResendOTP);
        cancelButton.onClick.AddListener(OnCancel);

        resendTimer = new TimerCountdown(
            60,
            (t) => timerText.text = $"Resend in {t}",
            () =>
            {
                timerText.text = "";
                resendBtn.interactable = true;
            },
            true
        );
    }

    // ---------------- EMAIL PANEL ----------------

    private void OnRequestOTP()
    {
        string email = emailInput.text.Trim();

        if (!IsValidEmail(email))
        {
            emailErrorText.text = "Error! Invalid email format";
            return;
        }

        emailErrorText.text = "";
        requestOtpBtn.interactable = false;

        authentication.RequestOtp(email,
            onSuccess: (res) =>
            {
                otpPanel.SetActive(true);
                emailPanel.SetActive(false);

                otpInput.text = "";
                otpErrorText.text = "";

                resendBtn.interactable = false;
                resendTimer.Start();
            },
            onError: (err) =>
            {
                requestOtpBtn.interactable = true;
                emailErrorText.text = err.Message;
            }
        );
    }

    // ---------------- OTP PANEL ----------------

    private void OnVerifyOTP()
    {
        string email = emailInput.text.Trim();
        string otp = otpInput.text.Trim();

        if (otp.Length != 6 || !int.TryParse(otp, out int otpInt))
        {
            otpErrorText.text = "Error! Incorrect OTP.";
            return;
        }

        otpErrorText.text = "";
        verifyBtn.interactable = false;

        authentication.ValidateOtp(email, otpInt,
            onSuccess: (res) =>
            {
                SceneHandler.Instance.LoadLevel((int)SceneType.LessonSelector, TransitionType.None);
            },
            onError: (err) =>
            {
                verifyBtn.interactable = true;
                otpErrorText.text = err.Message;
            }
        );
    }


    private void OnResendOTP()
    {
        string email = emailInput.text.Trim();

        if (string.IsNullOrEmpty(email))
            return;

        resendBtn.interactable = false;
        resendTimer.Start();

        authentication.RequestOtp(email,
            onSuccess: (res) => { },
            onError: (err) =>
            {
                otpErrorText.text = err.Message;
            }
        );
    }


    // ---------------- UTILITIES ----------------

    private bool IsValidEmail(string email)
    {
        return email.Contains("@") && email.Contains(".");
    }

    private void OnCancel()
    {
        emailPanel.SetActive(false);
        otpPanel.SetActive(false);

        emailInput.text = "";
        otpInput.text = "";

        SceneHandler.Instance.LoadLevel((int)SceneType.LessonSelector, TransitionType.None);
    }
}
