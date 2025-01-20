using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using PrimeTween;
using NaughtyAttributes;

public class BusManager : Singleton<BusManager>
{
    public UnityEvent OnBusArrival = new UnityEvent();
    public UnityEvent OnBusCalled = new UnityEvent();

    public bool Standby;

    [SerializeField] 
    Bus _bus;

    
}
