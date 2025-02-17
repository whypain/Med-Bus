using UnityEngine;

public class ExitCertiButton : MonoBehaviour
{
    [SerializeField] GameObject _certificatePanel;

    public void ExitCerti()
    {
        _certificatePanel.SetActive(false);
    }
}
