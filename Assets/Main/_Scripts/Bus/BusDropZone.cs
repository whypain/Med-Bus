using UnityEngine;

public class BusDropZone : DropZone
{
    public RunningBusUnit Bus;

    public BusType Type;

    public override void OnDrop(Draggable draggable)
    {
        if (!IsInteractable) return;

        if (draggable.TryGetComponent(out Passenger passenger))
        {
            if (Bus.TryAddPassenger(passenger) == false)
            {
                draggable.ReturnToStartPosition();
                return;
            }

            if (Type.Name != passenger.Illness.Name)
            {
                ScoreSystem.Instance.AddSubmission();
                base.OnDrop(draggable);
                return;
            }

            ScoreSystem.Instance.AddScoreAndSubmission(passenger.Dialogue.Score);
            base.OnDrop(draggable);
        }
        if (draggable.TryGetComponent(out Pill pill))
        {
            if (Bus.TryUsePill(pill) == false)
            {
                draggable.ReturnToStartPosition();
                return;
            }

            ScoreSystem.Instance.AddScore(pill.Product.Score);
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
