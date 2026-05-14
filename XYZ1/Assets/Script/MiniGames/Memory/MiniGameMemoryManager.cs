using MyThings.ExtendableClass;
using MyThings.Timer;
using System.Collections.Generic;
using UnityEngine;

public class MiniGameMemoryManager : Singleton<MiniGameMemoryManager>
{
    [SerializeField] private GameObject m_CardPrefab;
    [SerializeField] private Transform m_CardParent;

    private int m_CardCount;
    private MiniGameMemoryLessonItemSO m_MGMLI;
    private MiniGameCard m_CardOpend;

    private void Start()
    {
        // Get lesson item data
        m_MGMLI = (MiniGameMemoryLessonItemSO)LessonManager.Instance.CurrentLesson.CurrenItem;

        m_CardCount = m_MGMLI.sprites.Length;

        // Step 1: Create list of paired sprites
        List<Sprite> cardSprites = new List<Sprite>(m_MGMLI.sprites.Length * 2);
        foreach (var sprite in m_MGMLI.sprites)
        {
            cardSprites.Add(sprite);
            cardSprites.Add(sprite); // duplicate for pair
        }

        // Step 2: Shuffle the list
        cardSprites.Shuffle();

        // Step 3: Instantiate cards
        foreach (var sprite in cardSprites)
        {
            GameObject cardObj = Instantiate(m_CardPrefab, m_CardParent);
            MiniGameCard card = cardObj.GetComponent<MiniGameCard>();

            card.Init(sprite, m_MGMLI.backSprite);
        }
    }
    public void CardClicked(MiniGameCard card)
    {
        if (m_CardOpend == null)
        {
            m_CardOpend = card;
        }
        else
        {
            if (m_CardOpend.ComapreImage== card.ComapreImage)
            {
                // Match found
                m_CardCount--;
                if(m_CardCount<=0)
                {
                    // All pairs found, end game or proceed to next level
                    Debug.Log("All pairs found! Game Over.");
                    TimerManager.Create(3, () =>
                    {
                        LessonManager.Instance.CurrentLesson.LoadNextItem();
                    }).Start() ;
                }
            }
            else
            {
                // No match, hide both cards after a short delay
                StartCoroutine(HideCardsAfterDelay(m_CardOpend, card, 1f));
            }
            m_CardOpend = null;
        }
    }

    private System.Collections.IEnumerator HideCardsAfterDelay(MiniGameCard card1, MiniGameCard card2, float delay)
    {
        yield return new WaitForSeconds(delay);
        card1.Hide();
        card2.Hide();
    }

}
