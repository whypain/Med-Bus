public interface IDropZone
{
    void OnHover(Draggable draggable);
    void OnDrop(Draggable draggable);
}

public interface IDropEffect
{
    void OnDropEffect();
}
