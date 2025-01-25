using UnityEngine;

public class BusDropZone : DropZone
{
    [SerializeField] BusSeats _busCapacity;

    public override void OnDrop(Draggable draggable)
    {
        if (draggable.TryGetComponent(out Passenger passenger))
        {
            _busCapacity.AddPassenger(passenger);
        }
        base.OnDrop(draggable);
    }
}
