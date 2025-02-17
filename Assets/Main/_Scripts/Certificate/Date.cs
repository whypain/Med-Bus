using TMPro;
using UnityEngine;

public class Date : MonoBehaviour
{
    TMP_Text _dateText;

    void Awake()
    {
        _dateText = GetComponent<TMP_Text>();
    }

    void Start()
    {
        string currentDate = System.DateTime.UtcNow.ToLocalTime().ToString("MMMM d, yyyy");
        _dateText.text = $"Awarded on {currentDate:MMMM d, yyyy}";
    }
}
