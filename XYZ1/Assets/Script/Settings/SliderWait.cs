using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System;

public class SliderWait : MonoBehaviour
{
    [SerializeField] private float stopDelay = 0.1f; // Time to wait before confirming sliding has stopped

    private float m_lastValue;
    private Coroutine m_detectCoroutine;

    public Slider slider;
    public event Action OnEnd;

    private void Start()
    {

        slider.onValueChanged.AddListener(OnSliderValueChanged);
    }

    private void OnSliderValueChanged(float value)
    {
        // Restart the detection coroutine on every value change
        if (m_detectCoroutine != null)
            StopCoroutine(m_detectCoroutine);

        m_detectCoroutine = StartCoroutine(DetectSliderStopped());
    }

    private IEnumerator DetectSliderStopped()
    {
        m_lastValue = slider.value;
        yield return new WaitForSeconds(stopDelay);

        // If value hasn't changed, we assume sliding has stopped
        if (Mathf.Approximately(slider.value, m_lastValue))
        {
            OnEnd?.Invoke();
        }
    }
}
