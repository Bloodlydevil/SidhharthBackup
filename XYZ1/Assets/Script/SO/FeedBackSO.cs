using UnityEngine;

[CreateAssetMenu(fileName = "FeedBack", menuName = "Audio/FeedBackSO")]
public class FeedBackSO : ScriptableObject
{
    public AudioClip[] PositiveFeedback;
    public AudioClip[] NegativeFeedback;

    public AudioClip GetRandomPositive()
    {
        return PositiveFeedback[Random.Range(0, PositiveFeedback.Length)];
    }
    public AudioClip GetRandomNegative()
    {
        return NegativeFeedback[Random.Range(0, NegativeFeedback.Length)];
    }
}
