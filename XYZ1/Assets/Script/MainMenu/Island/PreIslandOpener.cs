using UnityEngine;

public class PreIslandOpener : MonoBehaviour, IIsland
{
    public void Perform()
    {
        SceneHandler.Instance.LoadLevel((int)SceneType.PreIsland,TransitionType.Bubble);
    }
}
