using MyThings.ExtendableClass;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AnimalEatHandler : Singleton<AnimalEatHandler>
{
    [SerializeField] private AnimalSO[] m_animalSOs;
    [SerializeField] private int m_Badfoodcount = 2;
    [SerializeField] private TextMeshProUGUI m_DebugText;
    [SerializeField] private TextMeshProUGUI m_DebugEndText;

    [HideInInspector] public AnimalSO SelectedAnimal;
    [HideInInspector] public FoodSO GoodFood;
    [HideInInspector] public FoodSO[] BadFoods;

    protected override void Awake()
    {
        base.Awake();
        if (!Alive)
        {
            return;
        }

        SelectedAnimal = m_animalSOs[Random.Range(0, m_animalSOs.Length)];
        GoodFood = SelectedAnimal.PreferredFoods[Random.Range(0, SelectedAnimal.PreferredFoods.Length)];
        List<FoodSO> badFoodList = new (SelectedAnimal.NotPreferredFoods);
        m_DebugText.text = GoodFood.FoodName;

        BadFoods =new FoodSO[m_Badfoodcount];

        for (int i = 0;i < m_Badfoodcount; i++)
        {
            int pos= Random.Range(0, badFoodList.Count);
            BadFoods[i] = badFoodList[pos];
            badFoodList.RemoveAt(pos);
        }
    }
    
    public void FoodEaten(FoodSO food)
    {
        if (food == GoodFood)
        {
            m_DebugEndText.text = "Good Food Eaten!";
        }
        else
        {
            m_DebugEndText.text = "Bad Food Eaten!";
        }
    }
}
