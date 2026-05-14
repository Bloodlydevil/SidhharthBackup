using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StoryPlayer : MonoBehaviour
{
    private const int _MaxTextLength = 50;

    [SerializeField] private Image m_SpriteImage;
    [SerializeField] private SyncPlayer m_SyncPlayer;
    [SerializeField] private StoryBookSO m_StoryBook;
    [SerializeField] private TextMeshProUGUI m_text;
    [SerializeField] private bool m_Play;


    private int m_PageIndex=0;

    private void Start()
    {
        m_SyncPlayer.OnAudioPlayed += OnAudioPlayed;
        m_SyncPlayer.OnAudioFinished += OnAudioFinished;
    }

    private void OnAudioFinished()
    {
        m_PageIndex++;
        if (m_PageIndex < m_StoryBook.Pages.Length)
        {
            PlayPage(m_StoryBook.Pages[m_PageIndex]);
        }
        else
        {
            m_text.text = "The End";
            m_SpriteImage.sprite = null;
        }
        m_Play = true;
    }

    private void OnAudioPlayed(string obj)
    {
        if (m_text.text.Length > _MaxTextLength)
        {
            m_text.text = "";
        }
        m_text.text+= obj + " ";

    }

    private void Update()
    {
        if (m_Play)
        {
            m_Play = false;
            PlayPage(m_StoryBook.Pages[m_PageIndex]);
        }
    }
    private void PlayPage(StoryPage page)
    {
        m_SpriteImage.sprite = page.Image;
        m_SpriteImage.preserveAspect = true;
        m_SyncPlayer.Play(page.SyncAudio);
    }
}
