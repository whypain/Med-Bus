using System;
using UnityEngine;
using PrimeTween;

public class BlinkingUI : AnimationScript 
{
    [Header("Dependencies")]
    [SerializeField] CanvasGroup canvasGroup;

    [Header("Blinking UI")]
    [SerializeField] Ease ease;
    [SerializeField] float fadeInDuration;
    [SerializeField] float fadeOutDuration;

    public override void PlayDefaultAnim(Action callback) 
    {
        Sequence.Create(cycles: -1)
            .Chain(Tween.Alpha(canvasGroup, 1, 0, fadeOutDuration, ease))
            .Chain(Tween.Alpha(canvasGroup, 0, 1, fadeInDuration, ease))
            .OnComplete(() => callback?.Invoke());
    }
}
