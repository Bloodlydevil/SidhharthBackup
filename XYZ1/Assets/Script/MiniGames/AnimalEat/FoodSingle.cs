using UnityEngine;

public class FoodSingle : MonoBehaviour
{
    [SerializeField] private FoodSO m_FoodSO;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        AnimalEatHandler.Instance.FoodEaten(m_FoodSO);
    }
}
