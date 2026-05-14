using UnityEngine;
using UnityEngine.UI;
using TMPro;
using MyThings.Vibration;

public class NumpadPasswordManager : MonoBehaviour
{

    [Header("UI References")]
    [SerializeField] private TextMeshProUGUI m_displayText; // To show ****
    [SerializeField] private TextMeshProUGUI m_hintText;    // Optional: Show like "Three, Six, One, Eight"
    [SerializeField] private Button[] m_digitButtons;       // Buttons 0–9
    [SerializeField] private Button m_backspaceButton;
    [SerializeField] private Button m_SettingsOpenButton;
    [SerializeField] private Button m_SettingsCloseButton;

    [Header("Panels")]
    [SerializeField] private GameObject m_passwordPanel;
    [SerializeField] private GameObject m_settingsPanel;

    private string m_enteredCode = "";
    private readonly int[] m_passwordDigits = new int[4];
    private readonly string[] m_wordNames = { "Zero", "One", "Two", "Three", "Four", "Five", "Six", "Seven", "Eight", "Nine" };

    void Start()
    {
        GenerateNewPassword();
        UpdateDisplay();

        for (int i = 0; i < m_digitButtons.Length; i++)
        {
            int digit = i; // Needed for closure
            m_digitButtons[i].onClick.AddListener(() => AddDigit(digit));
        }

        m_backspaceButton.onClick.AddListener(Backspace);
        m_SettingsOpenButton.onClick.AddListener(() => 
        { 
            Vibrator.Instance.Vibrate(50); // Vibrate for 50ms
            m_passwordPanel.SetActive(true); 
        });
        m_SettingsCloseButton.onClick.AddListener(() =>
        {
            Vibrator.Instance.Vibrate(50); // Vibrate for 50ms
            m_passwordPanel.SetActive(false);
        });
    }

    void GenerateNewPassword()
    {
        string hint = "";

        for (int i = 0; i < 4; i++)
        {
            m_passwordDigits[i] = Random.Range(0, 10);
            hint += m_wordNames[m_passwordDigits[i]];
            if (i < 3) hint += ", ";
        }

        m_hintText.text = hint;
        m_enteredCode = "";
    }

    void AddDigit(int digit)
    {
        Vibrator.Instance.Vibrate(50); // Vibrate for 50ms
        if (m_enteredCode.Length >= 4) return;

        m_enteredCode += digit.ToString();
        UpdateDisplay();

        if (m_enteredCode.Length == 4)
        {
            CheckPassword();
        }
    }

    void Backspace()
    {
        if (m_enteredCode.Length > 0)
        {
            m_enteredCode = m_enteredCode[..^1];
            UpdateDisplay();
        }
    }

    void UpdateDisplay()
    {
        string masked = "";
        for (int i = 0; i < m_enteredCode.Length; i++)
            masked += m_enteredCode[i]+" ";

        for (int i = m_enteredCode.Length; i < 4; i++)
            masked += "- ";

        m_displayText.text = masked.Trim();
    }

    void CheckPassword()
    {
        string correct = string.Join("", m_passwordDigits);
        if (m_enteredCode == correct)
        {
            Debug.Log("Correct Password!");
            m_passwordPanel.SetActive(false);
            m_settingsPanel.SetActive(true);
        }
        else
        {
            Debug.Log("Wrong Password. Try again.");
            m_enteredCode = "";
            UpdateDisplay();
        }
    }
}
