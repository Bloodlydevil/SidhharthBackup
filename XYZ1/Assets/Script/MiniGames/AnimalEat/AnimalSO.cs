using UnityEngine;

[CreateAssetMenu(fileName = "Animal", menuName = "MiniGame/AnimalFood/AnimalSO", order = 1)]
public class AnimalSO : ScriptableObject
{
    public string AnimalName;
    public Sprite AnimalSprite;
    public FoodSO[] PreferredFoods;
    public FoodSO[] NotPreferredFoods;

}
