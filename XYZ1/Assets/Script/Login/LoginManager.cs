using MyThings.ExtendableClass;
using UnityEngine;
using UnityEngine.UI;

public class LoginManager : Singleton<LoginManager>
{
    [SerializeField] private Button m_Google;
    [SerializeField] private Button m_Guest;
    [SerializeField] private Button m_Email;
    [SerializeField] private Button m_Phone;
    [SerializeField] private GameObject m_PhoneLoginPanel;

    private void Start()
    {
        m_Google.onClick.AddListener(OnGoogleLogin);
        m_Guest.onClick.AddListener(OnGuestLogin);
        m_Email.onClick.AddListener(OnEmailLogin);
        m_Phone.onClick.AddListener(OnPhoneLogin);
        m_PhoneLoginPanel.SetActive(false);

        //GoogleLogin.Configure();
    }
    private void OnGoogleLogin()
    {
        Debug.Log("Google Login Clicked");
        //GoogleLogin.OnGoogleLoginButtonPressed();
    }
    private void OnGuestLogin()
    {
        Debug.Log("Guest Login Clicked");
        SceneHandler.Instance.LoadLevel((int)SceneType.LessonSelector, TransitionType.None);
    }
    private void OnEmailLogin()
    {
        Debug.Log("Email Login Clicked");
        // Implement Email Login Logic Here
    }
    private void OnPhoneLogin()
    {
        Debug.Log("Phone Login Clicked");
        m_PhoneLoginPanel.SetActive(true);
    }
}
