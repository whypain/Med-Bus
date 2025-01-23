using NaughtyAttributes;
using UnityEngine;

public class PassengerManager : MonoBehaviour
{
    [SerializeField] PassengerFactory _factory;
    
    [Header("Spawn Settings")]
    [SerializeField] SpawnPoint[] _spawnPoints;

    [Header("Debug")]
    [ShowNativeProperty] int _spawnCap => _spawnPoints.Length;
    [SerializeField, ReadOnly] int _passengerCount;

#region SpawnFunctions

    [System.Serializable]
    class SpawnPoint 
    {
        public Transform transform;
        public Vector3 position => transform.position;

        [ReadOnly] public bool isOccupied;
    }

    SpawnPoint GetFreeSpot()
    {
        foreach (var spot in _spawnPoints)
        {
            if (!spot.isOccupied)
            {
                return spot;
            }
        }

        return null;
    }

    int GetFreeSpotCount()
    {
        int count = 0;
        foreach (var spot in _spawnPoints)
        {
            if (!spot.isOccupied)
            {
                count++;
            }
        }

        return count;
    }

    [Button("Spawn New Passenger")]
    public Passenger SpawnPassenger()
    {
        SpawnPoint spawn = GetFreeSpot();
        if (spawn == null)
        {
            Debug.LogWarning("No free spots to spawn passenger");
            return null;
        }

        var passenger = _factory.CreateNewPassenger();
        if (passenger == null)
        {
            Debug.LogWarning("Failed to create passenger");
            return null;
        }

        _passengerCount++;
        spawn.isOccupied = true;

        passenger.transform.position = spawn.position;

        return passenger;
    }

    public void SpawnPassengers(int count)
    {
        if (count <= 0)
        {
            Debug.LogWarning("No passengers to spawn");
            return;
        }

        if (count > _spawnCap || count > GetFreeSpotCount())
        {
            Debug.LogWarning("Too many passengers to spawn");
            return;
        }

        for (int i = 0; i < count; i++)
        {
            SpawnPassenger();
        }
    }

#endregion

    void Start()
    {
        _passengerCount = 0;
        SpawnPassengers(3);
    }

}
