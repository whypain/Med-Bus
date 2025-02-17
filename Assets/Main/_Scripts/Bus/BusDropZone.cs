using UnityEngine;

public class BusDropZone : DropZone
{
    public RunningBusUnit RunBus;
    public BusType Type;

    public override void OnDrop(Draggable draggable)
    {
        if (!IsInteractable) return;

        if (draggable.TryGetComponent(out Passenger passenger))
        {
            if (RunBus.TryAddPassenger(passenger) == false)
            {
                draggable.ReturnToStartPosition();
                return;
            }

            if (Type.Name != passenger.Illness.Name)
            {
                ScoreSystem.Instance.AddSubmission();
                AudioManager.Instance.PlaySFX(AudioManager.Instance.WrongSFX);

                base.OnDrop(draggable);
                return;
            }

            ScoreSystem.Instance.AddScoreAndSubmission(passenger.Dialogue.Score);
            AudioManager.Instance.PlaySFX(AudioManager.Instance.CorrectSFX);

            base.OnDrop(draggable);
        }

        if (draggable.TryGetComponent(out Pill pill))
        {
            if (Type.Name != pill.Type.Illness.Name)
            {
                ScoreSystem.Instance.AddPillSubmission();
                AudioManager.Instance.PlaySFX(AudioManager.Instance.WrongSFX);

                base.OnDrop(draggable);
                return;
            }

            ScoreSystem.Instance.AddScore(pill.Product.Score);
            ScoreSystem.Instance.AddCorrectPillSubmission();

            AudioManager.Instance.PlaySFX(AudioManager.Instance.CorrectSFX);

            Debug.LogFormat("<color=green><b>Score: +{0}</b></color>", pill.Product.Score);
            base.OnDrop(draggable);
        }
    }
    public override void OnHover(Draggable draggable)
    {
        if (IsInteractable)
            base.OnHover(draggable);
    }

    public override void OnExitHover(Draggable draggable)
    {
        if (IsInteractable)
            base.OnExitHover(draggable);
    }
}
