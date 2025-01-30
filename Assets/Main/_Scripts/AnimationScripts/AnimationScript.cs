using System;
using PrimeTween;
using UnityEngine;
using NaughtyAttributes;

public abstract class AnimationScript : MonoBehaviour
{
    [SerializeField, Foldout("Base")] protected float _duration = 0.5f;
    [SerializeField, Foldout("Base")] protected Ease _ease = Ease.Linear;

    [Foldout("Base")]
    public bool playOnStart = false;

    void Start()
    {
        if (playOnStart)
        {
            PlayDefaultAnim();
        }
    }

    public abstract void PlayDefaultAnim(Action callback = null);
    public virtual void PlayOnDiffTarget(Transform target, Action callback = null) { }

    public enum FadeType
    {
        FadeIn,
        FadeOut
    }
}
