using UnityEditor.Animations;
using UnityEngine;

[CreateAssetMenu(fileName = "PassengerInfo", menuName = "Passenger/Info")]
public class PassengerInfo : ScriptableObject
{
    public IllnessFlag Illness;
    public AnimatorController AnimatorControl;
    public PassengerAnimPair[] Sprites;
    public Dialogues[] Dialogues;

    public PassengerAnimPair GetRandomAnims()
    {
        return Sprites[Random.Range(0, Sprites.Length)];
    }

    public Dialogues GetRandomDialogue()
    {
        return Dialogues[Random.Range(0, Dialogues.Length)];
    }
}

[System.Serializable]
public struct PassengerAnimPair
{
    public AnimationClip IdleAnim;
    public AnimationClip Held;
}

[System.Serializable]
public struct Dialogues
{
    public string Text;
    public int Score;
}