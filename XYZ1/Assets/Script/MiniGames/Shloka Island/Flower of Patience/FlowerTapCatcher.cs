using UnityEngine;
using UnityEngine.EventSystems;

public class FlowerTapCatcher : MonoBehaviour, IPointerDownHandler
{
    public void OnPointerDown(PointerEventData eventData)
    {
        FlowerOfPatienceGameManager.Instance.OnScreenTapped();
    }
}
