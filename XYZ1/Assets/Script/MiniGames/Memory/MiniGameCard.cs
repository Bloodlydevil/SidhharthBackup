using UnityEngine;
using UnityEngine.UI;

public class MiniGameCard : MonoBehaviour
{
    [SerializeField] private Image m_Front;
    [SerializeField] private Image m_Back;
    [SerializeField] private Animation m_Animation;
    [SerializeField] private AnimationClip m_RevealAnimation;
    [SerializeField] private AnimationClip m_HideAnimation;

    public Sprite ComapreImage=> m_Front.sprite;

    private void Reveal()
    {
        m_Animation.clip = m_RevealAnimation;
        m_Animation.Play();
    }
    public void Init(Sprite front,Sprite back)
    {
        m_Front.sprite = front;
        m_Back.sprite = back;
    }
    public void Hide()
    {
        m_Animation.clip = m_HideAnimation;
        m_Animation.Play();
    }

    public void Clicked()
    {
        Reveal();
        MiniGameMemoryManager.Instance.CardClicked(this);
    }
}
