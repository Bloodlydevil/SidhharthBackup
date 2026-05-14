using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Story", menuName = "Story/StoryBook")]
public class StoryBookSO : ScriptableObject
{
    public StoryPage[] Pages;
}
