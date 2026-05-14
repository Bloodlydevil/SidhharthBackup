using UnityEngine;

[CreateAssetMenu(fileName = "Mascot", menuName = "Mascot")]
public class MascotFaceSO : ScriptableObject
{
    public Sprite Base;
    public Sprite Smile;
    public Sprite Smile2;
    public Sprite Wink;
    public Sprite Wink2;
    public Sprite Wink3;
    public Sprite SuperHappy;
    public Sprite Sad;
    public Sprite O;

    public Sprite GetRandom()
    {
        return Random.Range(0,2) switch
        {
            0 => Wink,
            1 => Wink3,
            _ => Base
        };
    }
}
