using NaughtyAttributes;
using UnityEngine;

public class PagesToggler : MonoBehaviour
{
    [InfoBox("If you don't assign any pages, it will automatically assign all children as pages")]
    [SerializeField] GameObject[] _pages;
    [SerializeField] int _startPage = 0;

    private int _currPage;
    public int CurrentPage
    {
        get => _currPage;
        set {
            if (value > _pages.Length - 1) 
                value = 0;
            else if (value < 0)
                value = _pages.Length - 1;
            
            _currPage = value;
        }
    }

    void Awake()
    {
        if (_pages.Length == 0)
        {
            _pages = new GameObject[transform.childCount];
            for (int i = 0; i < transform.childCount; i++)
            {
                _pages[i] = transform.GetChild(i).gameObject;
            }
        }
    }

    void Start()
    {
        ToggleToPage(_startPage);
    }

    void ToggleToPage(int index)
    {
        CurrentPage = index;

        for (int i = 0; i < _pages.Length; i++)
        {
            _pages[i].SetActive(i == CurrentPage);
        }
    }

    public void ToggleToNextPage()
    {
        ToggleToPage(CurrentPage + 1);
    }

    public void ToggleToPrevPage()
    {
        ToggleToPage(CurrentPage - 1);

    }
}
