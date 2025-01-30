using UnityEngine;

public class BusDropZone : DropZone
{
    [SerializeField] BusSeats _busCapacity;

    public override bool IsInteractable => Bus.Instance.IsInteractable;

    public override void OnDrop(Draggable draggable)
    {
        if (!IsInteractable) return;

        if (draggable.TryGetComponent(out Passenger passenger))
        {
            if (_busCapacity.AddPassenger(passenger) == null)
            {
                draggable.ReturnToStartPosition();
                return;
            }
        }
        base.OnDrop(draggable);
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
