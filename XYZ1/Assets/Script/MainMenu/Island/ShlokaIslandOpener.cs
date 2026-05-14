using UnityEngine;

public class ShlokaIslandOpener : MonoBehaviour, IIsland
{
    public void Perform()
    {
        SceneHandler.Instance.LoadLevel((int)SceneType.ShlokaIsland, TransitionType.Bubble);
    }
}
