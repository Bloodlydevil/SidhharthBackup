using MyThings.Extension;
using UnityEngine;

public class TracingInBackAnimation : MonoBehaviour
{
    [SerializeField] private bool m_Active = false;
    [SerializeField] private RectTransform m_BagTransform;
    [SerializeField] private RectTransform m_CharacterTransform;
    [SerializeField] private float m_InterpolateValue;

    private Vector2 m_InitialCharacterPosition;

    private void Start()
    {
        m_InitialCharacterPosition=m_CharacterTransform.localPosition;
    }

    private void FixedUpdate()
    {
        if (m_Active)
        {
            m_CharacterTransform.localPosition = Vector2.Lerp(m_InitialCharacterPosition, m_BagTransform.localPosition, m_InterpolateValue);
            m_CharacterTransform.localScale = Vector3.Lerp(Vector3.one, Vector3.zero, m_InterpolateValue);
        }
    }
}
