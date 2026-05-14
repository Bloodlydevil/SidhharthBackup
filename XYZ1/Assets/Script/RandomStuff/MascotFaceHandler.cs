using MyThings.ExtendableClass;
using UnityEngine;
using UnityEngine.UI;

public class MascotFaceHandler : MonoBehaviour
{
    [SerializeField] private Image m_MascotFace;
    [SerializeField] private MascotFaceSO m_MascotFaceSO;

    private int m_FailedCount = 0;

    private void Start()
    {
        m_MascotFace.sprite= m_MascotFaceSO.Base;
    }
    public void GuidedTracingComplete()
    {
        m_MascotFace.sprite = m_MascotFaceSO.Smile;
    }
    public void UnGuidedTracingComplete()
    {
        m_MascotFace.sprite = m_MascotFaceSO.Smile2;
    }
    public void GuidedTracingFailed()
    {
        m_FailedCount++;
        if (m_FailedCount >= 5)
        {
            m_MascotFace.sprite = m_MascotFaceSO.Sad;
            m_FailedCount = 0; // Reset the count after showing sad face
        }
    }
    public void QuizFailed()
    {
        m_MascotFace.sprite = m_MascotFaceSO.O;
    }
    public void QuizCorrect()
    {
        m_MascotFace.sprite = m_MascotFaceSO.Wink2;
    }
}
