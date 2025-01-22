using System;
using UnityEngine;
using PrimeTween;

public class Scale : AnimationScript
{
    [SerializeField] Transform _target;
    [SerializeField] float _targetSizeMultiplier = 1.2f;

    public override void PlayDefaultAnim(Action callback = null)
    {
        Tween.Scale(_target,
            endValue: _target.localScale * _targetSizeMultiplier, duration: _duration, ease: _ease);
    }

    public override void PlayOnDiffTarget(Transform target, Action callback = null)
    {
        Tween.Scale(target,
            endValue: target.localScale * _targetSizeMultiplier, duration: _duration, ease: _ease).OnComplete(() => callback?.Invoke());
    }
}
