using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using NaughtyAttributes;
using PrimeTween;

// come and go of the bus
public class Bus : Singleton<Bus>
{
    public UnityEvent OnBusArrival = new UnityEvent();
    public UnityEvent OnBusCalled = new UnityEvent();

    SpriteRenderer _sprite;

    [SerializeField, Foldout("Animations")]
    Transform _busTransform;

    [SerializeField, Foldout("Animations")]
    Transform _startTrans;

    [SerializeField, Foldout("Animations")]
    Vector3 _standbyPos;

    [SerializeField, Foldout("Animations")]
    Transform _endTrans;

    [SerializeField, Foldout("Animations")]
    Ease _ease;

    [SerializeField, Foldout("Animations")]
    int _duration;

    void Awake()
    {
        _sprite = _busTransform.GetComponent<SpriteRenderer>();

        _standbyPos = _busTransform.localPosition;

        CallBus();
    }

    void OnEnable() { }
    void OnDisable() { }

    void MoveBus(float startPos, float endPos)
    {
        // Tween.UIAnchoredPositionX(_busTransform,
        //     startValue: startPos, endValue: endPos, ease: _ease, duration: _duration);

        Tween.LocalPositionX(_busTransform,
            startValue: startPos, endValue: endPos, ease: _ease, duration: _duration);
    }

    [Button("Call Bus")]
    public void CallBus()
    {
        OnBusCalled?.Invoke();
        MoveBus(_startTrans.localPosition.x, _standbyPos.x);
    }

    [Button("Bus Go")]
    public void BusGo()
    {
        MoveBus(_standbyPos.x, _endTrans.localPosition.x);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(_startTrans.localPosition, 0.3f);
        Gizmos.DrawSphere(_endTrans.localPosition, 0.3f);
    }
}
