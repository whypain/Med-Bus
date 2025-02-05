using System.Collections.Generic;
using System.Linq;
using NaughtyAttributes;
using PrimeTween;
using UnityEngine;
using UnityEngine.UI;

public class BusSeats : MonoBehaviour
{
    [SerializeField] CanvasGroup _icons;
    [SerializeField] Button[] _heads;

    private RunningBusUnit _watchingBus;

    void Awake()
    {
        ResetButtons();
    }

    void ResetButtons()
    {
        foreach (var head in _heads)
        {
            head.interactable = false;
        }
    }

    void UpdateButtons(int currentPhaseIndex)
    {
        BusManager.Phase currentPhase;

        switch (currentPhaseIndex)
        {
            case 1:
                currentPhase = BusManager.Phase.PickupPassenger;
                break;
            case 2:
                currentPhase = BusManager.Phase.GetMedicine;
                break;
            default:
                currentPhase = BusManager.Phase.Shop;
                HideIcons();
                break;
        }

        Debug.LogFormat($"<color=blue><b>Current phase: {currentPhase}</b></color>");

        _watchingBus = BusManager.Instance.GetBusIn(currentPhase);

        if (_watchingBus == null) 
        {
            HideIcons();
            return;
        }

        ShowIcons();

        _watchingBus.OnPassengerUpdated.RemoveListener(UpdateIcons);
        _watchingBus.OnMove.RemoveListener(HideIcons);

        _watchingBus.OnPassengerUpdated.AddListener(UpdateIcons);
        _watchingBus.OnMove.AddListener(HideIcons);

        UpdateIcons();
    }

    void HideIcons()
    {
        if (_icons.alpha == 0) return;

        Tween.Alpha(_icons, 0f, 0.3f);
    }

    void ShowIcons()
    {
        if (_icons.alpha == 1) return;

        Tween.Alpha(_icons, 1f, 0.3f);
    }

    void UpdateIcons()
    {
        for (int i = 0; i < _heads.Length; i++)
        {
            if (i < _watchingBus.OnBoardPassengers.Count)
            {
                _heads[i].gameObject.SetActive(true);
                _heads[i].interactable = true;
                continue;
            }

            if (i < _watchingBus.MaxPassenger)
            {
                _heads[i].gameObject.SetActive(true);
                _heads[i].interactable = false;
                continue;
            }

            if (i > _watchingBus.MaxPassenger - 1)
            {
                _heads[i].gameObject.SetActive(false);
                continue;
            }
        }
    }

    public void Clear()
    {
        ResetButtons();
    }

    void OnEnable()
    {
        CameraSwitcher.OnCameraSwitched.AddListener(UpdateButtons);
        
    }

    void OnDisable()
    {
        CameraSwitcher.OnCameraSwitched.RemoveListener(UpdateButtons);
    }
}
