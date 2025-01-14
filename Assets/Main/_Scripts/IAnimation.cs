using System;
using UnityEngine;

public interface IAnimation
{
    public void PlayAnimation(Action callback);
}

public abstract class AnimationScript : MonoBehaviour, IAnimation
{
    public bool playOnStart = false;

    void Start()
    {
        if (playOnStart)
        {
            PlayAnimation(callback: null);
        }
    }

    public abstract void PlayAnimation(Action callback);
}
