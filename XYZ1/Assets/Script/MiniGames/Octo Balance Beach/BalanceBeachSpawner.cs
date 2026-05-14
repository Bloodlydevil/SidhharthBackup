using UnityEngine;
using UnityEngine.UI;

public class BalanceBeachSpawner : MonoBehaviour
{
    [SerializeField] GameObject itemPrefab;

    [SerializeField] RectTransform leftSpawnPoint;
    [SerializeField] RectTransform rightSpawnPoint;
    [SerializeField] RectTransform itemParent;

    RectTransform leftGrid;
    RectTransform rightGrid;

    [SerializeField] float dropSpeed = 900f;

    BalanceBeachLessonItemSO lesson;

    public void Setup(BalanceBeachLessonItemSO l, RectTransform lg, RectTransform rg)
    {
        lesson = l;
        leftGrid = lg;
        rightGrid = rg;
    }

    public void SpawnInitial(int leftCount, int rightCount)
    {
        ClearGrid(leftGrid);
        ClearGrid(rightGrid);

        for (int i = 0; i < leftCount; i++)
            SpawnStatic(leftGrid, lesson.leftItemSprite);

        for (int i = 0; i < rightCount; i++)
            SpawnStatic(rightGrid, lesson.rightItemSprite);
    }

    void SpawnStatic(RectTransform grid, Sprite sprite)
    {
        var obj = Instantiate(itemPrefab, grid);
        obj.GetComponent<Image>().sprite = sprite;
        obj.GetComponent<BalanceItemBehaviour>().InitStatic(grid);
    }

    public void SpawnLeft()
    {
        if (BalanceBeachGameManager.Instance.LeftCount >= lesson.maxPerSide) return;

        BalanceBeachGameManager.Instance.AddLeft();
        SpawnDrop(leftSpawnPoint, leftGrid, lesson.leftItemSprite);
    }

    public void SpawnRight()
    {
        if (BalanceBeachGameManager.Instance.RightCount >= lesson.maxPerSide) return;

        BalanceBeachGameManager.Instance.AddRight();
        SpawnDrop(rightSpawnPoint, rightGrid, lesson.rightItemSprite);
    }

    void SpawnDrop(RectTransform spawnPoint, RectTransform grid, Sprite sprite)
    {
        GameObject obj = Instantiate(itemPrefab, itemParent, false);

        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchoredPosition = spawnPoint.anchoredPosition;

        obj.GetComponent<Image>().sprite = sprite;
        obj.GetComponent<BalanceItemBehaviour>().InitDrop(grid, dropSpeed);
    }

    void ClearGrid(RectTransform grid)
    {
        for (int i = grid.childCount - 1; i >= 0; i--)
            Destroy(grid.GetChild(i).gameObject);
    }
}