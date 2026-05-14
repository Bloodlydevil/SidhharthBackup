using UnityEngine;
using UnityEngine.UI;

public class MiniGameMatchOption : MonoBehaviour
{
    [SerializeField] private Image m_HolderImage;
    [SerializeField] private Image m_SelectedImage;
    [SerializeField] private Color m_SelectedColor;
    public PairImage PairImage { get; set; }
    public void Init(PairImage match)
    {
        PairImage = match;
        m_HolderImage.sprite = match.RightImage;
        m_SelectedImage.gameObject.SetActive(false);
    }
    public void Selected()
    {
        m_SelectedImage.gameObject.SetActive(true);
        m_HolderImage.color = m_SelectedColor;
    }
}
