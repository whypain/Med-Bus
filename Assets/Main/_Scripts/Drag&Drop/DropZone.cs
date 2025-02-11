using PrimeTween;
using UnityEngine;

public class DropZone : MonoBehaviour, IDropZone
{
    [SerializeField] AnimationScript _dropAnimation;

    [Header("Hover Animations")]
    [SerializeField] float _duration = 0.5f;
    [SerializeField] float _sizeMultiplier = 1.2f;
    [SerializeField] Ease ease = Ease.Linear;

    Vector3 _originalScale;
    public virtual bool IsInteractable { get; set; } = true;

    public virtual void OnHover(Draggable draggable)
    {
        Debug.Log($"Hovering {draggable.name} on {name}");
        OnHoverAnim(draggable.transform, _sizeMultiplier);
    }

    public virtual void OnExitHover(Draggable draggable)
    {
        Debug.Log($"Stop hovering {draggable.name} on {name}");
        OnExitHoverAnim(draggable.transform);
    }

    public virtual void OnDrop(Draggable draggable)
    {
        Debug.Log($"Dropped {draggable.name} on {name}");
        AudioManager.Instance.PlayClickSFX();

        _dropAnimation.PlayOnDiffTarget(draggable.transform, () =>
        {
            draggable.gameObject.SetActive(false);
            draggable.transform.localScale = _originalScale;

            if (draggable.TryGetComponent(out IDroppable dropEffect))
            {
                dropEffect.OnDropEffect();
            }

            Destroy(draggable.gameObject);

        });
    }

    void OnHoverAnim(Transform target, float multiplier)
    {
        _originalScale = target.localScale;

        Tween.Scale(target,
            endValue: target.localScale * multiplier, duration: _duration, ease: ease)
            .OnComplete(() => target.localScale = _originalScale * multiplier);
    }

    void OnExitHoverAnim(Transform target)
    {
        Tween.Scale(target,
            startValue: _originalScale * _sizeMultiplier, endValue: _originalScale, duration: _duration, ease: ease)
            .OnComplete(() => target.localScale = _originalScale);
    }

}
