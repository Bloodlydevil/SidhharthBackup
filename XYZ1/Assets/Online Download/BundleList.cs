using System.Collections.Generic;

[System.Serializable]
public class BundleInfo
{
    public string name;
    public string url;
    public string prefab;
    public int version;
}

[System.Serializable]
public class BundleList
{
    public List<BundleInfo> bundles;
}