using System.Collections.Generic;
using UnityEngine;

public class BusManager : Singleton<BusManager>
{
    public enum Phase
    {
        Shop,
        PickupPassenger,
        GetMedicine,
        Out,
    }

    [SerializeField] Transform _pickupCheckPoint;
    [SerializeField] Transform _hospitalCheckPoint;
    [SerializeField] Transform _outCheckPoint;

    List<RunningBusUnit> _allBusUnits = new List<RunningBusUnit>();

    public RunningBusUnit GetBusIn(Phase phase)
    {
        foreach (RunningBusUnit bus in _allBusUnits)
        {
            if (bus.CurrentPhase == phase)
            {
                return bus;
            }
        }

        return null;
    }

    public void OnBusUnitBought(BusType busUnit, int maxPassenger, GameObject vehiclePrefab)
    {
        Debug.Log($"Spawning {busUnit.Name} Vehicle");

        GameObject newUnit = Instantiate(vehiclePrefab, _pickupCheckPoint.position, Quaternion.identity);

        newUnit.GetOrAddComponent(out RunningBusUnit runningUnit);
        runningUnit.Initialize(_pickupCheckPoint, _hospitalCheckPoint,_outCheckPoint, busUnit, maxPassenger);

        newUnit.name = busUnit.Name + $" {vehiclePrefab.name}";
        newUnit.GetComponentInChildren<SpriteRenderer>().sprite = busUnit.BusSprite;

        newUnit.SetActive(true);

        _allBusUnits.Add(runningUnit);
    }

    void OnEnable()
    {
        ShopBusUnit.OnBusUnitBought.AddListener(OnBusUnitBought);
    }

    void OnDisable()
    {
        ShopBusUnit.OnBusUnitBought.RemoveListener(OnBusUnitBought);
    }
}
