using System.Collections.Generic;
using UnityEngine;

public static class LevelSessionMemory
{
    // Remembers where the player was standing
    public static Vector3? ResumePosition;
    
    // Remembers the last safe ground
    public static Vector3 RespawnPoint;
    // Remembers which Lesson SO we were playing
    public static PlatformerLevelItemSO SavedLevelData;
    public static HashSet<int> CompletedNPCs = new HashSet<int>();
    
    // Call this when we are done with the session Game Over or Level Complete
    public static void Clear()
    {
        ResumePosition = null;
        SavedLevelData = null;
        RespawnPoint = Vector3.zero;
    }
}