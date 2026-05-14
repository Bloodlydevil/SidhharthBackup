using UnityEngine;

public class BalanceItemBehaviour : MonoBehaviour
{
    Transform targetParent;
    float fallSpeed;
    float stopY;
    bool falling;
    BalanceBeachGameManager gm;
    RectTransform rect;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        gm = BalanceBeachGameManager.Instance;
    }

    // For static mangoes
    public void InitStatic(Transform grid)
    {
        targetParent = grid;
        transform.SetParent(grid, false);
    }

    // For dropping mangoes
    public void InitDrop(Transform grid, float speed)
    {
        targetParent = grid;
        fallSpeed = speed;

        // store target Y
        stopY = ((RectTransform)grid).anchoredPosition.y + 150f;

        falling = true;
    }

    void Update()
    {
        if (!falling) return;

        Vector2 pos = rect.anchoredPosition;
        pos.y -= fallSpeed * Time.deltaTime;
        rect.anchoredPosition = pos;

        if (pos.y <= stopY)
            Snap();
    }

    void Snap()
    {
        falling = false;
        transform.SetParent(targetParent, false);
        rect.anchoredPosition = Vector2.zero;

        if (gm != null)
        {
            gm.OnItemLanded();
        }
    }
}
