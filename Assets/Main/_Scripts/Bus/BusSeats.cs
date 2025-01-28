using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

public class BusSeats : MonoBehaviour
{
    [SerializeField] Button[] _heads;
    [SerializeField, ReadOnly] List<Passenger> _passengers = new List<Passenger>();

    public List<Passenger> Passengers => _passengers;

    void Awake()
    {
        ResetButtons();
    }

    public void AddPassenger(Passenger passenger)
    {
        if (passenger == null)
        {
            Debug.LogWarningFormat("<color=yellow><b>Passenger is null!</b></color>");
            return;
        }

        if (_passengers.Count + 1 > _heads.Length)
        {
            Debug.LogWarningFormat("<color=red><b>Bus is full!</b></color>");
            return;
        }

        _passengers.Add(passenger);
        Debug.LogFormat($"<color=green><b>{passenger.name} added to bus</b></color>");

        Button button = _heads[_passengers.Count - 1];
        button.onClick.AddOneTimeListener(() => RemovePassenger(passenger));
        // TODO: headIcon.image.sprite = passenger.HeadIcon;
        button.interactable = true;
    }

    void RemovePassenger(Passenger passenger)
    {
        if (_passengers.Contains(passenger))
        {
            _passengers.Remove(passenger);
            ArrangeButtonOrder();

            passenger.gameObject.SetActive(true);
            passenger.ReturnToStartPosition();
        }
    }

    void ArrangeButtonOrder()
    {
        foreach (Button head in _heads)
        {
            if (head.interactable == false) 
            {
                head.transform.SetAsLastSibling();
                _heads = transform.GetComponentsInChildren<Button>();
                return;
            }
        }
    }

    void ResetButtons()
    {
        foreach (var head in _heads)
        {
            head.interactable = false;
            head.onClick.RemoveAllListeners();
            head.onClick.AddListener(() => head.interactable = false);
            head.onClick.AddListener(AudioManager.Instance.PlayClickSFX);
        }
    }

    public void Clear()
    {
        _passengers.ForEach(p => Destroy(p));
        _passengers.Clear();
        ResetButtons();
    }
}
