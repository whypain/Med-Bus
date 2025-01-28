using System;
using UnityEngine;
using PrimeTween;

public class BlinkingUI : AnimationScript 
{
    [Header("Dependencies")]
    [SerializeField] CanvasGroup canvasGroup;

    [Header("Blinking UI")]
    [SerializeField] float fadeInDuration;
    [SerializeField] float fadeOutDuration;

    public override void PlayDefaultAnim(Action _) 
    {
        Sequence.Create(cycles: -1)
            .Chain(Tween.Alpha(canvasGroup, 1, 0, fadeOutDuration, _ease))
            .Chain(Tween.Alpha(canvasGroup, 0, 1, fadeInDuration, _ease));
    }
}
