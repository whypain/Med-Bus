using System;
using UnityEngine;
using PrimeTween;

public class BlinkingUI : AnimationScript 
{
    [SerializeField] CanvasGroup canvasGroup;

    public override void PlayAnimation(Action callback) 
    {
        Sequence.Create(cycles: -1)
            .Chain(Tween.Alpha(canvasGroup, 1, 0, 0.5f, Ease.OutBack))
            .Chain(Tween.Alpha(canvasGroup, 0, 1, 0.5f, Ease.OutBack))
            .ChainCallback(callback ?? (() => Debug.Log("No callback provided")));
    }
}
