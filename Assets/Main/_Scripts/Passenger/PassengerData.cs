using UnityEngine;

public class PassengerData : MonoBehaviour
{
    public Sprite DialogueSprite; //TODO: Update when we have different expressions
    public Sprite PassengerSprite;
    public Sprite PassengerHeldSprite;

    public IllnessFlag Illness;
    public string Dialogue;

    PassengerData(Sprite dialogueSprite, Sprite passengerSprite, Sprite passengerHeldSprite, IllnessFlag illness, string dialogue)
    {
        DialogueSprite = dialogueSprite;
        PassengerSprite = passengerSprite;
        PassengerHeldSprite = passengerHeldSprite;
        Illness = illness;
        Dialogue = dialogue;
    }

    class Builder
    {
        private Sprite _dialogueSprite;
        private Sprite _passengerSprite;
        private Sprite _passengerHeldSprite;
        private IllnessFlag _illness;
        private string _dialogue;

        public Builder SetDialogueSprite(Sprite dialogueSprite)
        {
            _dialogueSprite = dialogueSprite;
            return this;
        }

        public Builder SetPassengerSprite(Sprite passengerSprite)
        {
            _passengerSprite = passengerSprite;
            return this;
        }

        public Builder SetPassengerHeldSprite(Sprite passengerHeldSprite)
        {
            _passengerHeldSprite = passengerHeldSprite;
            return this;
        }

        public Builder SetIllness(IllnessFlag illness)
        {
            _illness = illness;
            return this;
        }

        public Builder SetDialogue(string dialogue)
        {
            _dialogue = dialogue;
            return this;
        }

        public PassengerData Build()
        {
            return new PassengerData(_dialogueSprite, _passengerSprite, _passengerHeldSprite, _illness, _dialogue);
        }
    }

}