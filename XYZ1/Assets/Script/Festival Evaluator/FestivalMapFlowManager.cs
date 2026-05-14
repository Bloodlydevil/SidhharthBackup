using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;

public class FestivalMapFlowManager : MonoBehaviour
{
    private IslandScroller m_scroller;

    private void Awake()
    {
        m_scroller = GetComponent<IslandScroller>();
    }

    private void Start()
    {
        Invoke(nameof(RefreshMapFlow), 0.1f);
    }

    public void RefreshMapFlow()
    {
        if (!FestivalLogic.HasInstance) return;

        // Get all openers in the scroller
        var openers = GetComponentsInChildren<PreTracingIslandOpener>(true);
        
        DateTime closestFutureDate = DateTime.MaxValue;

        // Find the date of the very next locked festival island
        foreach (var opener in openers)
        {
            if (opener.Lessons.Length > 0 && opener.Lessons[0].UseFestivalLock)
            {
                string id = opener.Lessons[0].FestivalId;
                if (!FestivalLogic.Instance.HasFestivalStarted(id))
                {
                    DateTime festDate = FestivalLogic.Instance.GetDateById(id);
                    if (festDate < closestFutureDate) closestFutureDate = festDate;
                }
            }
        }

        // Set Active or Inactive states
        foreach (var opener in openers)
        {
            if (opener.Lessons.Length > 0 && opener.Lessons[0].UseFestivalLock)
            {
                string id = opener.Lessons[0].FestivalId;
                bool started = FestivalLogic.Instance.HasFestivalStarted(id);
                DateTime myDate = FestivalLogic.Instance.GetDateById(id);

                if (started)
                {
                    // Past: Visible
                    opener.gameObject.SetActive(true);
                }
                else if (myDate <= closestFutureDate)
                {
                    // Closest Upcoming
                    opener.gameObject.SetActive(true);
                }
                else
                {
                    // Far Future
                    opener.gameObject.SetActive(false);
                }
            }
        }
    }
}