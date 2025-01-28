using UnityEngine;

[CreateAssetMenu(fileName = "PassengerSprites", menuName = "PassengerSprites")]
public class PassengerSprites : ScriptableObject
{
    public IllnessFlag Illness;
    public Sprite[] IdleSprites;
    public Sprite[] HeldSprites;
}
