using UnityEngine;

[CreateAssetMenu(fileName = "Food", menuName = "MiniGame/AnimalFood/FoodSO", order = 1)]
public class FoodSO : ScriptableObject
{
    public string FoodName;
    public Sprite FoodSprite;
    public int FoodValue;
    public GameObject PreFab;
}
