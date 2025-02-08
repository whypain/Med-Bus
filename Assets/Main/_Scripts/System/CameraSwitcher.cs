using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class CameraSwitcher : MonoBehaviour
{
    [Header("Cameras Stuff")]
    [SerializeField] CinemachineCamera[] _cameras;
    [SerializeField] CinemachineCamera _startCamera;

    [Header("Buttons Stuff")]
    [SerializeField] Button _rightArrow;
    [SerializeField] Button _leftArrow;

    (CinemachineCamera camera, int index) _currentCamera;

    public static UnityEvent<int> OnCameraSwitched = new UnityEvent<int>();

    void Start()
    {
        SwitchCamera(_startCamera);
    }

    public void OnRightArrow() 
    {
        var nextIndex = _currentCamera.index + 1;

        if (nextIndex == _cameras.Length - 1)
        {
            _rightArrow.interactable = false;
        } 
        else if (nextIndex > _cameras.Length) return;
        
        if (!_leftArrow.interactable) _leftArrow.interactable = true;

        SwitchCamera(_cameras[nextIndex]);
    }

    public void OnLeftArrow() 
    {
        var prevIndex = _currentCamera.index - 1;

        if (prevIndex == 0)
        {
            _leftArrow.interactable = false;
        } 
        else if (prevIndex < 0) return;

        if (!_rightArrow.interactable) _rightArrow.interactable = true;

        SwitchCamera(_cameras[prevIndex]);
    }

    void SwitchCamera(CinemachineCamera camera)
    {
        foreach (var c in _cameras)
        {
            c.gameObject.SetActive(c == camera);
        }

        _currentCamera.camera = camera;
        _currentCamera.index = System.Array.IndexOf(_cameras, camera);

        OnCameraSwitched?.Invoke(_currentCamera.index);
    }
}
