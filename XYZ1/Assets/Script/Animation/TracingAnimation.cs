using UnityEngine;

public class TracingAnimation : MonoBehaviour
{
    [SerializeField] private bool m_Active = false;
    [SerializeField] private Material m_Material;
    [SerializeField] private Color m_Color;

    private void FixedUpdate()
    {
        if(m_Active)
        {
            m_Material.color = m_Color;
        }
    }
}
