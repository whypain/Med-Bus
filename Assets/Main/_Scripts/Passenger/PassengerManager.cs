using NaughtyAttributes;
using UnityEngine;

[DefaultExecutionOrder(-1)]
public class PassengerManager : Singleton<PassengerManager>
{
    [SerializeField] PassengerFactory _factory;
    public int AllPassengerCount => _factory.AllPassengerCount;

    [Header("Spawn Settings")]
    [SerializeField] SpawnPoint[] _spawnPoints;

    [Header("Debug")]
    [ShowNativeProperty] int _spawnCap => _spawnPoints.Length;
    [SerializeField, ReadOnly] int _waitingPassenger;

    #region SpawnFunctions

    [System.Serializable]
    public class SpawnPoint
    {
        public Transform transform;
        public Vector3 position => transform.position;

        [ReadOnly] public bool isOccupied;

        public SpawnPoint(Transform spawnTrans)
        {
            transform = spawnTrans;
            isOccupied = false;
        }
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
    Passenger SpawnNewPassenger()
    {
        SpawnPoint spawn = GetFreeSpot();
        if (spawn == null)
        {
            Debug.LogWarning("No free spots to spawn passenger");
            return null;
        }

        if (_factory.HasPassenger() == false)
        {
            Debug.LogWarning("No passengers to spawn");
            return null;
        }

        var passenger = _factory.CreateNewPassenger();
        if (passenger == null)
        {
            Debug.LogWarning("Failed to create passenger");
            return null;
        }

        _waitingPassenger++;
        spawn.isOccupied = true;

        passenger.transform.position = spawn.position;
        passenger.GetComponent<Draggable>().SetStartPosition(spawn.position);
        passenger.WaitingSpot = spawn;

        Debug.Log("Successfully Spawned New Passenger");

        return passenger;
    }

    void SpawnNewPassengers(int count)
    {
        Debug.Log("Spawn New Passengers");
        if (count <= 0)
        {
            Debug.LogWarning("No free spots for passengers to spawn");
            return;
        }

        if (count > _spawnCap || count > GetFreeSpotCount())
        {
            Debug.LogWarning($"Too many passengers to spawn\n{count} > {_spawnCap} or {count} > {GetFreeSpotCount()}");
            return;
        }

        for (int i = 0; i < count; i++)
        {
            SpawnNewPassenger();
        }
    }

    public void SpawnNewPassengersToFill()
    {
        SpawnNewPassengers(GetFreeSpotCount());
    }

    #endregion

    void Awake()
    {
        _waitingPassenger = 0;

        if (_factory.CurrentPassengerCount < AllPassengerCount)
        {
            Debug.Log("Initialize queue");
            _factory.InitializeQueue();
        }
    }

    void Start()
    {
        SpawnNewPassengersToFill();
    }

    public void RemoveWaitingPassenger(Passenger passenger)
    {
        passenger.WaitingSpot.isOccupied = false;
        _waitingPassenger--;

        SpawnNewPassenger();
    }

}
