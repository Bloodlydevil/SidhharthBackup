using System.Collections.Generic;
using UnityEngine;

public class BundleIslandShower : MonoBehaviour
{
    [SerializeField] private Transform m_IslandParent;
    private void Start()
    {
        BundleManager.Instance.OnAllBundleLoaded += OnAllBundleLoaded;
    }

    private void OnAllBundleLoaded(List<AssetBundle> bundles)
    {
        foreach (AssetBundle bundle in bundles)
        {
            bundle.LoadAsset<GameObject>("Main");
            Instantiate(bundle,m_IslandParent);
        }
    }
}
