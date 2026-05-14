using UnityEngine;
using UnityEngine.UI;

public class PreTracingIslandBack : MonoBehaviour
{
    [SerializeField] private Button m_BackButton;

    private void Start()
    {
        if(m_BackButton!=null)
            m_BackButton.onClick.AddListener(OnBackButtonClicked);
    }
    private void OnBackButtonClicked()
    {
        SceneHandler.Instance.LoadLevel((int)SceneType.LessonSelector, TransitionType.None);
    }
}
