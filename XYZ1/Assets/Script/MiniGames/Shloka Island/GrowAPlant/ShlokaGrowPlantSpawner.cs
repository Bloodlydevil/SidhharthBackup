using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class ShlokaGrowPlantSpawner : MonoBehaviour
{
    [Header("Middle Area")]
    [SerializeField] RectTransform middleParent;
    [SerializeField] Image growthImage;

    [Header("Parents - Normal Mode")]
    [SerializeField] RectTransform gridParent; // For GridLayoutGroup

    [Header("Parents - Progress Mode")]
    [SerializeField] RectTransform toolParent;
    [SerializeField] RectTransform barParent;
    [SerializeField] ShlokaGrowPlantItem toolPrefab;

    [Header("Progress")]
    [SerializeField] GameObject progressBarPrefab;
    ProgressBar activeProgressBar;

    VerticalLayoutGroup verticalLayoutGroup;
    ShlokaGrowPlantLessonItemSO lesson => ShlokaGrowPlantGameManager.Instance.Lesson;
    ShlokaGrowPlantItem[] spawnedTools = new ShlokaGrowPlantItem[0];
    ShlokaGrowPlantItem activeTool;

    void Start()
    {
        
        if (gridParent != null)
            verticalLayoutGroup = gridParent.GetComponent<VerticalLayoutGroup>();


        if (!lesson.useProgressMode)
        {
            toolParent.gameObject.SetActive(false);
            barParent.gameObject.SetActive(false);
            verticalLayoutGroup.spacing = 60f;

            SpawnToolsInGrid();
            EnableOnly(
                ShlokaGrowPlantGameManager.Instance.CurrentStep.requiredTool
            );
        }
    }

    // Spawns tools from SO under GridLayoutGroup
    void SpawnToolsInGrid()
    {
        spawnedTools = new ShlokaGrowPlantItem[lesson.toolVisuals.Length];

        for (int i = 0; i < lesson.toolVisuals.Length; i++)
        {
            var data = lesson.toolVisuals[i];

            var item = Instantiate(toolPrefab, gridParent);
            item.Init(middleParent);
            item.SetTool(data.toolType, data.toolSprite, data.whiteSilhouette);
            item.SetEnabled(false);

            spawnedTools[i] = item;
        }
    }

    // Progress Mod - Spawns only one tool into the dedicated Tool Parent
    public void SpawnSingleTool(ShlokaGrowPlantLessonItemSO.GrowStepData step)
    {
        if (activeTool != null)
        {
            Destroy(activeTool.gameObject);
            activeTool = null;
        }

        for (int i = 0; i < lesson.toolVisuals.Length; i++)
        {
            if (lesson.toolVisuals[i].toolType != step.requiredTool)
                continue;

            activeTool = Instantiate(toolPrefab, toolParent);
            activeTool.Init(middleParent);
            activeTool.SetTool(
                lesson.toolVisuals[i].toolType,
                lesson.toolVisuals[i].toolSprite,
                lesson.toolVisuals[i].whiteSilhouette
            );
            activeTool.SetEnabled(true);
            break;
        }
    }

    // Sets sprite and size for current growth stage
    public void SetGrowthVisual(Sprite sprite, Vector2 targetSize)
    {
        var rect = growthImage.rectTransform;

        rect.anchorMin = new Vector2(0.5f, 0f);
        rect.anchorMax = new Vector2(0.5f, 0f);
        rect.pivot = new Vector2(0.5f, 0f);

        growthImage.sprite = sprite;
        rect.sizeDelta = targetSize;
        rect.anchoredPosition = Vector2.zero;
    }

    // Enables tools based on game mode
    public void EnableOnly(ShlokaGrowPlantLessonItemSO.GrowToolType requiredTool)
    {
        if (lesson == null) return;
        
        if (lesson.useProgressMode)return;

        for (int i = 0; i < spawnedTools.Length; i++)
        {
            if (spawnedTools[i] == null) continue;
            spawnedTools[i].SetEnabled(spawnedTools[i].ToolType == requiredTool);
        }
    }

    // Destroys the used tool
    public void DestroyTool(ShlokaGrowPlantLessonItemSO.GrowToolType toolType)
    {
        if (lesson.useProgressMode)
        {
            if (activeTool != null)
            {
                Destroy(activeTool.gameObject);
                ResetGrid();
                activeTool = null;
            }
            return;
        }

        for (int i = 0; i < spawnedTools.Length; i++)
        {
            if (spawnedTools[i] == null)
                continue;

            if (spawnedTools[i].ToolType == toolType)
            {
                Destroy(spawnedTools[i].gameObject);
                spawnedTools[i] = null;
                ResetGrid();
                return;
            }
        }
    }

    public void SpawnProgressBar()
    {
        if (progressBarPrefab == null || activeProgressBar != null)
            return;

        var barObj = Instantiate(progressBarPrefab, barParent);
        activeProgressBar = barObj.GetComponent<ProgressBar>();
        
        if (activeProgressBar != null)
        {
            activeProgressBar.SetProgress(0f);
        }
    }

    // Public method to be called by GameManager
    public void SetProgress(float value)
    {
        if (activeProgressBar != null)
        {
            activeProgressBar.SetProgress(value);
        }
    }

    // Forces grid rebuild after tool removal
    public void ResetGrid()
    {
        if (lesson.useProgressMode == false)
            LayoutRebuilder.ForceRebuildLayoutImmediate(gridParent);
    }

    public void HideToolUI()
    {
        // Hides the grid 
        if (gridParent != null) gridParent.gameObject.SetActive(false);
        if (toolParent != null) toolParent.gameObject.SetActive(false);
        if (barParent != null) barParent.gameObject.SetActive(false);
    }
    }