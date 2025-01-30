using System;
using PrimeTween;
using UnityEngine;

public class FadeSprite : AnimationScript
{
    [SerializeField] SpriteRenderer _spriteRenderer;
    [SerializeField] FadeType fadeType;

    public override void PlayDefaultAnim(Action callback = null)
    {
        Tween.Alpha(_spriteRenderer, fadeType == FadeType.FadeIn ? 0 : 1, fadeType == FadeType.FadeIn ? 1 : 0, _duration, _ease)
            .OnComplete(callback ?? (() => Debug.Log("Animation Complete")));
    }
}
