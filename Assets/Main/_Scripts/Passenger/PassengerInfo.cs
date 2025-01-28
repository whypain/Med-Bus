using UnityEngine;

[CreateAssetMenu(fileName = "PassengerInfo", menuName = "Passenger/Info")]
public class PassengerInfo : ScriptableObject
{
    public IllnessFlag Illness;
    public PassengerSpritesPair[] Sprites;
    public string[] Dialogues;

    public PassengerSpritesPair GetRandomSprites()
    {
        return Sprites[Random.Range(0, Sprites.Length)];
    }

    public string GetRandomDialogue()
    {
        return Dialogues[Random.Range(0, Dialogues.Length)];
    }
}

[System.Serializable]
public struct PassengerSpritesPair
{
    public Sprite Idle;
    public Sprite Held;
}
