using UnityEngine;
using PrimeTween;
using System;

public class FadeCanvasGroup : AnimationScript
{
    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] float duration = 3f;

    public override void PlayAnimation(Action callback)
    {
        Sequence.Create()
            .Chain(Tween.Alpha(canvasGroup, canvasGroup.alpha, 0, duration, Ease.OutBack))
            .ChainCallback(callback ?? (() => Debug.Log("No callback provided")));
    }
}
