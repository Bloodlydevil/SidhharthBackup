using MyThings.ExtendableClass;
using MyThings.Timer;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class MiniGameMatchManager : Singleton<MiniGameMatchManager>
{
    [SerializeField] private GameObject m_PreFabRightSide;
    [SerializeField] private GameObject m_PreFabLeftSide;
    [SerializeField] private RectTransform m_LeftContainer;
    [SerializeField] private RectTransform m_RightContainer;
    [SerializeField] private RectTransform m_TopText;
    [SerializeField] private Image m_Background;

    private MiniGameMatchLessonItemSO m_MiniGame;

    private List<PairImage> m_Pairs = new List<PairImage>();
    private int m_TotalPairs;
    private int m_MatchedPairs;

    private void Start()
    {
        m_MiniGame = (MiniGameMatchLessonItemSO)LessonManager.Instance.CurrentLesson.CurrenItem;

        m_Pairs = m_MiniGame.PairImages.ToList();
        m_TotalPairs = m_Pairs.Count;
        m_MatchedPairs = 0;

        // Shuffle left
        List<PairImage> shuffledPairs =
            m_Pairs.OrderBy(x => Random.value).ToList();

        // Shuffle right independently
        List<PairImage> shuffledRight =
            m_Pairs.OrderBy(x => Random.value).ToList();

        // Spawn left (in random order)
        foreach (var item in shuffledPairs)
        {
            var left = Instantiate(m_PreFabLeftSide, m_LeftContainer);
            left.GetComponent<MiniGameMatcher>().Init(item);
        }

        // Spawn right (in random order)
        foreach (var item in shuffledRight)
        {
            var right = Instantiate(m_PreFabRightSide, m_RightContainer);
            right.GetComponent<MiniGameMatchOption>().Init(item);
        }

        m_Background.sprite = m_MiniGame.Background;


        StartCoroutine(WaitThenHide());
    }

    public bool Check(PairImage left, PairImage right)
    {
        if (left == right)
        {
            Debug.Log("Correct Match");
            m_MatchedPairs++;

            if (m_MatchedPairs >= m_TotalPairs)
            {
                OnAllPairsMatched();
            }
            return true;
        }
        Debug.Log("Wrong Match");
        return false;
    }
    private IEnumerator WaitThenHide()
    {
        yield return new WaitForSeconds(5f);



        m_TopText.gameObject.SetActive(false);
    }
    private void OnAllPairsMatched()
    {
        TimerManager.Create(3, () =>
        {
            LessonManager.Instance.CurrentLesson.LoadNextItem();
        }).Start();
    }
}
