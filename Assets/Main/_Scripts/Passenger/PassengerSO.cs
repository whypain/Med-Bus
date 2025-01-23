using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "Passenger", menuName = "Passenger")]
public class PassengerSO : ScriptableObject
{
    public Sprite DialogueImage; //TODO: Update when we have different expressions
    public Sprite PassengerSprite;
    public string Illness;

}
