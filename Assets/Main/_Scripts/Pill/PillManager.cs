using System.Collections.Generic;
using System.Threading.Tasks;
using NaughtyAttributes;
using UnityEngine;
using SpawnPoint = PassengerManager.SpawnPoint;

public class PillManager : Singleton<PillManager>
{
    [SerializeField] int _spawnCap = 100;
    [SerializeField] SpawnPoint[] _spawnPoints;
    [SerializeField] GameObject _pillPrefab;

    [SerializeField] PillType[] _pillType;

    public List<Pill> _waitingPills;

    int _waitingCap => _spawnPoints.Length;
    int _spawnedCount = 0;

    void Start()
    {
        SpawnNewPillsToFill();

        _spawnCap = ScoreSystem.Instance.AllPassengerCount;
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

    async Task SpawnNewPill()
    {
        if (_spawnedCount >= _spawnCap)
        {
            Debug.LogWarning("Spawn Cap reached");
            return;
        }

        var spot = GetFreeSpot();
        if (spot == null) return;

        var pill = Instantiate(_pillPrefab, spot.position, Quaternion.identity);
        pill.transform.SetParent(spot.transform);

        Pill thisPill = pill.GetComponent<Pill>();

        await thisPill.Initialize(_pillType[Random.Range(0, _pillType.Length)]);
        spot.isOccupied = true;

        _spawnedCount++;
        _waitingPills.Add(thisPill);
    }

    async Task SpawnNewPills(int count)
    {
        Debug.Log("Spawn New Pills");
        if (count <= 0)
        {
            Debug.LogWarning("No free spots for Pills to spawn");
            return;
        }

        if (count > _waitingCap || count > GetFreeSpotCount())
        {
            Debug.LogWarning($"Too many Pills to spawn\n{count} > {_waitingCap} or {count} > {GetFreeSpotCount()}");
            return;
        }

        for (int i = 0; i < count; i++)
        {
            await SpawnNewPill();
        }
    }

    public async void SpawnNewPillsToFill()
    {
        await SpawnNewPills(GetFreeSpotCount());
    }

    public bool DoesHaveWaiting(Pill type)
    {
        foreach (var pill in _waitingPills)
        {
            if (type.Product == pill.Product)
            {
                return true;
            }
        }
        return false;
    }

    public async void RemoveWaitingPills(Pill pill)
    {
        Debug.Log("Removing pill from waiting list");

        foreach (var spot in _spawnPoints)
        {
            if (spot.transform.position == pill.SpawnPosition)
            {
                spot.isOccupied = false;
                break;
            }
        }

        _waitingPills.Remove(pill);

        await SpawnNewPill();
    }
}
