using System.Collections.Generic;
using System.Threading.Tasks;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-1)]
public class PassengerManager : Singleton<PassengerManager>
{
    [SerializeField] PassengerFactory _factory;

    [Header("Spawn Settings")]
    [SerializeField] SpawnPoint[] _spawnPoints;
    [SerializeField] PassengerInfo[] _passengerInfos;
    public int AllPassengerCount => 100;
    private int _currentPassengerCount = 0;

    [Header("Debug")]
    [ShowNativeProperty] int _spawnCap => _spawnPoints.Length;
    [SerializeField] List<Passenger> _waitingPassenger;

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
    async Task SpawnNewPassenger()
    {
        if (_currentPassengerCount >= AllPassengerCount)
        {
            Debug.LogWarning("All passengers are spawned");
            return;
        }

        SpawnPoint spawn = GetFreeSpot();
        if (spawn == null)
        {
            Debug.LogWarning("No free spots to spawn passenger");
            return;
        }

        var passenger = _factory.CreatePassenger(_passengerInfos[Random.Range(0, _passengerInfos.Length)]);

        _waitingPassenger.Add(passenger);
        spawn.isOccupied = true;

        passenger.transform.position = spawn.position;
        passenger.GetComponent<Draggable>().SetStartPosition(spawn.position);
        passenger.WaitingSpot = spawn;

        if (SceneManager.GetActiveScene().name != "BusStop2")
        {
            _currentPassengerCount++;
            passenger.IllnessBubble.SetActive(false);
            Debug.Log("Successfully Spawned New Passenger");
            return;
        }

        passenger.IllnessBubble.SetActive(true);
        string illness = passenger.Illness.Symptoms[Random.Range(0, passenger.Illness.Symptoms.Length)];
        while (DoesSameWaiting(illness))
        {
            illness = passenger.Illness.Symptoms[Random.Range(0, passenger.Illness.Symptoms.Length)];
        }
        
        passenger.IllnessTextBox.text = illness;
        _currentPassengerCount++;
        
        await Task.Yield();
    }

    async Task SpawnNewPassengers(int count)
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
            await SpawnNewPassenger();
        }
    }

    public async void SpawnNewPassengersToFill()
    {
        await SpawnNewPassengers(GetFreeSpotCount());
    }

    #endregion

    void Awake()
    {
        _waitingPassenger = new List<Passenger>();
    }

    void Start()
    {
        SpawnNewPassengersToFill();
    }

    bool DoesSameWaiting(string illness)
    {
        foreach (var waitingPassenger in _waitingPassenger)
        {
            if (illness == waitingPassenger.IllnessTextBox.text)
            {
                return true;
            }
        }

        return false;
    }

    public async void RemoveWaitingPassenger(Passenger passenger)
    {
        passenger.WaitingSpot.isOccupied = false;
        _waitingPassenger.Remove(passenger);

        await SpawnNewPassenger();
    }

}
