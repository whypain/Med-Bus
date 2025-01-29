using UnityEngine;

[CreateAssetMenu(fileName = "PassengerInfo", menuName = "Passenger/Info")]
public class PassengerInfo : ScriptableObject
{
    public IllnessFlag Illness;
    public PassengerSpritesPair[] Sprites;
    public Dialogues[] Dialogues;

    public PassengerSpritesPair GetRandomSprites()
    {
        return Sprites[Random.Range(0, Sprites.Length)];
    }

    public Dialogues GetRandomDialogue()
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

[System.Serializable]
public struct Dialogues
{
    public string Text;
    public int Score;
}