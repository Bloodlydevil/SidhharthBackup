using UnityEngine;

public class PlatformerLevelGenerator : MonoBehaviour
{
    [Header("Segment Prefabs")]
    [SerializeField] PlatformerSegment startPrefab; // Start segment
    [SerializeField] PlatformerSegment plainPrefab; // Normal segment
    [SerializeField] PlatformerSegment endPrefab;   // End segment
    [SerializeField] PlatformerSegment gapPrefab;
    [SerializeField] Transform startingPos;

    [Header("Object Prefabs")]
    [SerializeField] GameObject npcPrefab;
    [SerializeField] GameObject checkpointPrefab;

    [Header("Background")]
    [SerializeField] SpriteRenderer backgroundRenderer; // Level background

   public void GenerateLevel(PlatformerLevelItemSO data)
    {
        if (data == null) return;

        if (backgroundRenderer != null && data.backgroundSprite != null)
            backgroundRenderer.sprite = data.backgroundSprite;

        Vector3 nextSpawnPosition = startingPos != null ? startingPos.position : transform.position;


        // Changed foreach to for loop to assign a unique id to each segment and to its npcs
        for (int i = 0; i < data.segments.Length; i++)
        {
            var segmentData = data.segments[i];
            
            PlatformerSegment prefab = GetPrefab(segmentData.type);
            if (prefab == null) continue;

            PlatformerSegment newSegment = Instantiate(prefab, nextSpawnPosition, Quaternion.identity, transform);

            // Pass i as the unique ID for this segment
            newSegment.Configure(segmentData, npcPrefab, checkpointPrefab, i);

            // Update the spawn point for the NEXT loop
            nextSpawnPosition = newSegment.GetEndPosition;
        }
    }


    PlatformerSegment GetPrefab(SegmentType type)
    {
        return type switch
        {
            SegmentType.Start => startPrefab,
            SegmentType.Plain => plainPrefab,
            SegmentType.End => endPrefab,
            SegmentType.Gap => gapPrefab,
            _ => null,
        };
    }
}
