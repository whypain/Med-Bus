using UnityEngine;
using PrimeTween;
using System;

public class FadeCanvasGroup : AnimationScript
{
    [SerializeField] CanvasGroup canvasGroup;
    [SerializeField] FadeType fadeType;
    [SerializeField] Ease ease = Ease.OutBack;
    [SerializeField] float duration = 3f;

    public override void PlayDefaultAnim(Action callback)
    {
        GetAnimSequence(fadeType)
            .OnComplete(callback ?? (() => Debug.Log("Animation Complete")));
    }

    Sequence GetAnimSequence(FadeType fadeType) 
    {
        switch (fadeType)
        {
            case FadeType.FadeIn:
                return Sequence.Create()
                    .Chain(Tween.Alpha(canvasGroup, 0, 1, duration, ease));
            case FadeType.FadeOut:
                return Sequence.Create()
                    .Chain(Tween.Alpha(canvasGroup, 1, 0, duration, ease));
            default:
                return Sequence.Create()
                    .Chain(Tween.Alpha(canvasGroup, canvasGroup.alpha, 1, duration, ease));   
        }
    }

    public enum FadeType
    {
        FadeIn,
        FadeOut
    }
}
