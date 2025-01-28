using UnityEngine;
using PrimeTween;
using System;

public class FadeCanvasGroup : AnimationScript
{
    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] FadeType fadeType;

    public override void PlayDefaultAnim(Action callback = null)
    {
        if (callback != null) 
        {
            Tween.Alpha(canvasGroup, fadeType == FadeType.FadeIn ? 0 : 1, fadeType == FadeType.FadeIn ? 1 : 0, _duration, _ease)
                .OnComplete(callback);
        }
        else
        {
            Tween.Alpha(canvasGroup, fadeType == FadeType.FadeIn ? 0 : 1, fadeType == FadeType.FadeIn ? 1 : 0, _duration, _ease);
        }
    }

    public override void PlayOnDiffTarget(Transform target, Action callback)
    {
        PlayDefaultAnim(callback);
    }
}
