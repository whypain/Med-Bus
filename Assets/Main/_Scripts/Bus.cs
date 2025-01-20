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

    Image _img;
    Button _busButton;

    [SerializeField, Foldout("Animations")]
    RectTransform _busTransform;

    [SerializeField, Foldout("Animations")]
    float _startX;

    [SerializeField, Foldout("Animations")]
    Vector3 _standbyPos;

    [SerializeField, Foldout("Animations")]
    float _offSceneX;

    [SerializeField, Foldout("Animations")]
    Ease _ease;

    [SerializeField, Foldout("Animations")]
    int _duration;

    void Awake()
    {
        _img = _busTransform.GetComponent<Image>();
        _busButton = _busTransform.GetComponent<Button>();

        _standbyPos = _busTransform.localPosition;

        CallBus();
    }

    void OnEnable() { }
    void OnDisable() { }

    void MoveBus(float startPos, float endPos)
    {
        Tween.UIAnchoredPositionX(_busTransform,
            startValue: startPos, endValue: endPos, ease: _ease, duration: _duration);
    }

    [Button("Call Bus")]
    public void CallBus()
    {
        OnBusCalled?.Invoke();
        MoveBus(_startX, _standbyPos.x);
    }

    [Button("Bus Go")]
    public void BusGo()
    {
        MoveBus(_standbyPos.x, _offSceneX);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(_standbyPos.With(x: _startX), 0.3f);
        Gizmos.DrawSphere(_standbyPos.With(x: _offSceneX), 0.3f);
    }
}
