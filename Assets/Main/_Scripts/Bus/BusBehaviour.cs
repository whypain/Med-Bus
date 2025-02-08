using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

public partial class BusBehaviour : MonoBehaviour
{
    [SerializeField] IllnessBusSprite[] _sprites;
    [SerializeField] SpriteRenderer _busRenderer;

    IllnessBusSprite _currentSprite;

    IllnessBusSprite GetRandomFlag()
    {
        return _sprites[Random.Range(0, _sprites.Length)];
    }

    [Button]
    public void ChangeBusSprite()
    {
        IllnessBusSprite newBusSprite = GetRandomFlag();
        if (_currentSprite == newBusSprite)
        {
            ChangeBusSprite();
            return;
        }

        _currentSprite = newBusSprite;
        _busRenderer.sprite = _currentSprite.BusSprite;
    }

    public IllnessBusSprite GetCurrentBusType()
    {
        return _currentSprite;
    }

    public bool Is(IllnessFlag flag)
    {
        return _currentSprite.IllnessFlag == flag;
    }
}


