using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LessonQuizOption : MonoBehaviour
{
    [SerializeField] private Image m_Background;
    [SerializeField] private Sprite m_Correct;
    [SerializeField] private Sprite m_Normal;
    [SerializeField] private Sprite m_Wrong;
    [SerializeField] private Animation m_SpriteAnimation;
    [SerializeField] private AnimationClip m_SpriteStart;
    [SerializeField] private AnimationClip m_SpriteEnd;

    public TextTyper OptionText;
    public Image SpriteImage;
    public Button OptionButton;

    private void Start()
    {
        m_Background.sprite = m_Normal;
    }

    public void SetText(string text)
    {
        OptionText.TypeText(text);
        m_SpriteAnimation.clip = m_SpriteStart;
        m_SpriteAnimation.Play();
    }
    public void End()
    {
        OptionText.UnwriteText();
        m_SpriteAnimation.clip = m_SpriteEnd;
        m_SpriteAnimation.Play();
    }
    public void SetCorrect()
    {
        m_Background.sprite = m_Correct;
    }

    public void SetWrong()
    {
        m_Background.sprite = m_Wrong;
    }

    public void SetNormal()
    {
        m_Background.sprite = m_Normal;
    }
}
