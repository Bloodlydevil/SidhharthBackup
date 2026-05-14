using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using IndieStudio.EnglishTracingBook.Game;

public class SliderUnlock : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Header("UI References")]
    [SerializeField] private Slider m_slider;
    [SerializeField] private GameObject m_arrow;   // Drag Arrow here
    [SerializeField] private Image m_dimmer;  // Drag Background here

    [Header("Settings")]
    [SerializeField] private float m_requiredValue = 1f; 
    [SerializeField] private bool m_callOnlyOnce = true;
    [SerializeField] private SceneType m_sceneToLoad;

    private bool m_hasCalled = false;

    private void Start()
    {
        // 1. Hide the Arrow
        if (m_arrow != null) m_arrow.SetActive(false);

        // Hide the Dimmer 
        if (m_dimmer != null) m_dimmer.enabled = false;

        m_slider.onValueChanged.AddListener(OnSliderValueChanged);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        // When pressed Show Arrow AND Show Dimmer
        if (m_dimmer != null) m_dimmer.enabled = true;
        if (m_arrow != null) m_arrow.SetActive(true);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        // When released Hide Arrow AND Hide Dimmer
        if (m_arrow != null) m_arrow.SetActive(false);
        if (m_dimmer != null) m_dimmer.enabled = false;

        m_slider.value = 0f; // Reset slider
    }

    private void OnSliderValueChanged(float value)
    {
        if (Mathf.Approximately(value, m_requiredValue))
        {
            if (!m_hasCalled)
            {
                TriggerAction();
                m_hasCalled = m_callOnlyOnce;
            }
        }
        else
        {
            m_hasCalled = false;
        }
    }

    private void TriggerAction()
    {
        SceneHandler.IsSceneChanging = true;
        
        if (AudioSources.instance != null)
        {
            AudioSources.instance.VoiceSource.Stop();
            AudioSources.instance.StopLoopingSFX();
        }

        if (SceneHandler.Instance != null)
        {
            SceneHandler.Instance.LoadLevel((int)m_sceneToLoad, TransitionType.None);
        }
    }
}