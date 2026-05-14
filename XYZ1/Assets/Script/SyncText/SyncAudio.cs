using System;
using UnityEngine;

[Serializable]
public class SyncAudio
{
    public AudioClip AudioClip; // The audio clip to be synchronized
    public SyncText[] SyncTexts; // Array of SyncText objects for synchronization
}
