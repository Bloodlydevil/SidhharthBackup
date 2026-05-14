using MyThings.Events;
using MyThings.ExtendableClass;
using MyThings.Timer;
using System;
using System.Collections.Generic;
using UnityEngine;

public class BundleManager : Singleton_D<BundleManager>
{
    private const float _TimeBetweenFetch = 1;

    private readonly LocalBundleManager m_localBundleManager=new LocalBundleManager();
    private readonly ServerBundleManager m_ServerBundleManager=new ServerBundleManager();

    private List<AssetBundle> m_AllBundles = new List<AssetBundle>();

    private Scheduler scedule = new Scheduler(_TimeBetweenFetch);
    private CounterEvent m_NewBundleSaveEvent;
    private CounterEvent m_AllBundleLoadedEvent;

    private EventOnce<Action<List<AssetBundle>>> m_AllBundleLoaded = new();
    public event Action<List<AssetBundle>> OnAllBundleLoaded
    {
        add => m_AllBundleLoaded += value;
        remove => m_AllBundleLoaded -= value;
    }

    private void Start()
    {
        m_NewBundleSaveEvent = new CounterEvent(OnAllNewBundleSaveFinished);
        m_AllBundleLoadedEvent = new CounterEvent(2,OnAllBundleWorkFinished);
        Authentication.OnLogginSuccess += OnLoggin;
        // Local Bundle Finished
        m_localBundleManager.OnAllBundlesFinished += m_AllBundleLoadedEvent.OnSuccess;
        m_localBundleManager.LoadAllBundlesName();
    }

    private void OnLoggin()
    {
        m_ServerBundleManager.LoadBundlesName(OnInternetBundleNameLoaded);
    }
    private void OnAllNewBundleSaveFinished(int Success, int Failure)
    {
        Debug.Log($"Total Bundle Saved={Success}   Total Failed = {Failure}");
    }
    private void OnAllBundleWorkFinished(int _,int __)
    {
        m_AllBundleLoaded.Call(i =>i?.Invoke(m_AllBundles),j =>j(m_AllBundles));
    }

    private void OnInternetBundleNameLoaded()
    {
        var ToDelete = GetBundlesToDeleteName(m_ServerBundleManager.GetBundleName(), m_localBundleManager.LocalBundleNames);
        var NewBundles = GetNewBundlesName(m_ServerBundleManager.GetBundleName(), m_localBundleManager.LocalBundleNames);

        foreach (var bundle in ToDelete)
        {
            m_localBundleManager.DeleteBundle(bundle);
        }
        m_localBundleManager.LoadAllBundles(LocalBundleLoaded);
        SetUpNewBundles(NewBundles);
    }
    private void LocalBundleLoaded(AssetBundle Bundle)
    {
        m_AllBundles.Add(Bundle);
    }
    private void SetUpNewBundles(List<string> bundleNames)
    {
        m_NewBundleSaveEvent.SetTotalCount(bundleNames.Count);
        foreach (var bundle in bundleNames)
        {
            scedule.Schedule(() =>
            {
                m_ServerBundleManager.LoadBundle(bundle,
                    i =>
                    {
                        m_AllBundles.Add(i);
                        m_localBundleManager.SaveBundle(bundle, i, m_NewBundleSaveEvent.OnSuccess,m_NewBundleSaveEvent.OnFail);
                    },
                    () =>
                    {
                        Debug.Log("Failed");
                    }
                 );
            });
        }
    }
    private List<string> GetBundlesToDeleteName(HashSet<string> AllCurrentBundles,List<string> LocalBundleNames)
    {
        var BundlesToBeDeleted = new List<string>();

        foreach (string bundle in LocalBundleNames)
        {
            if (!AllCurrentBundles.Contains(bundle))
            {
                BundlesToBeDeleted.Add(bundle);
            }
        }
        return BundlesToBeDeleted;
    }
    private List<string> GetNewBundlesName(HashSet<string> AllCurrentBundles, List<string> LocalBundleNames)
    {
        var NewBundlesName = new List<string>();
        foreach (var bundle in AllCurrentBundles)
        {
            if (!LocalBundleNames.Contains(bundle))
            {
                NewBundlesName.Add(bundle);
            }
        }
        return NewBundlesName;
    }
}
