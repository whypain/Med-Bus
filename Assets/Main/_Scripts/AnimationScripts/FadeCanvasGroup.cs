using UnityEngine;
using PrimeTween;
using System;

public class FadeCanvasGroup : AnimationScript
{
    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] FadeType fadeType;

    public override void PlayDefaultAnim(Action callback)
    {
        GetAnimSequence(fadeType)
            .OnComplete(callback ?? (() => Debug.Log("Animation Complete")));
    }

    public override void PlayOnDiffTarget(Transform target, Action callback)
    {
        PlayDefaultAnim(callback);
    }

    Sequence GetAnimSequence(FadeType fadeType) 
    {
        switch (fadeType)
        {
            case FadeType.FadeIn:
                return Sequence.Create()
                    .Chain(Tween.Alpha(canvasGroup, 0, 1, _duration, _ease));
            case FadeType.FadeOut:
                return Sequence.Create()
                    .Chain(Tween.Alpha(canvasGroup, 1, 0, _duration, _ease));
            default:
                return Sequence.Create()
                    .Chain(Tween.Alpha(canvasGroup, canvasGroup.alpha, 1, _duration, _ease));   
        }
    }
}
