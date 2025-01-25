using UnityEngine;

public class BusBehaviour : MonoBehaviour
{
    [SerializeField] BusFlag _busFlag;

    void OnBusArrive() 
    {
        _busFlag.ShowFlagBriefly();
    }

    void OnBusDeparted() 
    {
       
    }

    void OnBusCalled() 
    {

    }

    void OnEnable()
    {
        Bus.Instance.OnBusArrive.AddListener(OnBusArrive);
        Bus.Instance.OnBusDeparted.AddListener(OnBusDeparted);
        Bus.Instance.OnBusCalled.AddListener(OnBusCalled);
    }

    void OnDisable()
    {
        Bus.Instance.OnBusArrive.RemoveListener(OnBusArrive);
        Bus.Instance.OnBusDeparted.RemoveListener(OnBusDeparted);
        Bus.Instance.OnBusCalled.RemoveListener(OnBusCalled);
    }
}
