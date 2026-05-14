using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using IndieStudio.EnglishTracingBook.Game;

public class ButtonUnlock : MonoBehaviour,
    IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [Header("Settings")]
    [SerializeField] float m_holdDuration = 3f;        // Time user must hold
    [SerializeField] SceneType m_sceneToLoad;          // Scene to load after unlock
    [SerializeField] Image fillImage;
    [SerializeField] Gradient progressColorGradient;

    bool m_isHolding;                                  // True while pointer is held
    bool m_hasTriggered;                               // Prevents multiple triggers
    float m_timer;                                     // Hold timer

    void Awake()
    {
        // Ensure progress bar starts empty
        ResetBar();
    }

    void Update()
    {
        // Do nothing once action is triggered
        if (m_hasTriggered) return;

        if (m_isHolding)
        {
            // Increase timer while holding
            m_timer += Time.deltaTime;

            // Convert time into 0–1 progress
            float progress = Mathf.Clamp01(m_timer / m_holdDuration);

            // Update progress bar
            SetProgress(progress);

            // Trigger action once hold time is reached
            if (m_timer >= m_holdDuration)
            {
                TriggerAction();
            }
        }
        else if (m_timer > 0)
        {
            // Reduce progress if user releases early
            m_timer = Mathf.Max(0f, m_timer - Time.deltaTime * 3f);

            float progress = Mathf.Clamp01(m_timer / m_holdDuration);
            SetProgress(progress);
        }
    }

    // Called when pointer starts pressing the button
    public void OnPointerDown(PointerEventData eventData)
    {
        if (!m_hasTriggered)
            m_isHolding = true;
    }

    // Called when pointer is released
    public void OnPointerUp(PointerEventData eventData)
    {
        m_isHolding = false;
    }

    // Called when pointer exits the button area
    public void OnPointerExit(PointerEventData eventData)
    {
        m_isHolding = false;
    }

    // Finalizes the hold action and loads the scene
    void TriggerAction()
    {
        m_hasTriggered = true;
        m_isHolding = false;

        // Lock progress bar to full
        SetProgress(1f);

        // Stop any playing voice audio
        if (AudioSources.instance != null)
        {
            AudioSources.instance.VoiceSource.Stop();
        }

        // Load target scene
        SceneHandler.Instance.LoadLevel((int)m_sceneToLoad, TransitionType.None);
    }

    public void SetProgress(float value)
    {
        if (fillImage == null) return;

        fillImage.fillAmount = value;

        if (progressColorGradient != null)
        {
            fillImage.color = progressColorGradient.Evaluate(value);
        }
    }

    public void ResetBar()
    {
        if (fillImage == null) return;

        fillImage.fillAmount = 0f;

        if (progressColorGradient != null)
            fillImage.color = progressColorGradient.Evaluate(0f);
    }
}