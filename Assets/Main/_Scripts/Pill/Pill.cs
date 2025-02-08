using TMPro;
using UnityEngine;

public class Pill : MonoBehaviour, IDroppable
{
    [SerializeField] TMP_Text _sign; 

    [HideInInspector] public PillType Type;
    [HideInInspector] public Vector3 SpawnPosition;

    public PillProduct Product;

    public void Initialize(PillType type)
    {
        Type = type;

        Product = type.PillTypes[Random.Range(0, type.PillTypes.Count)];

        _sign.text = Product.Name;

        SpawnPosition = transform.position;
    }

    public void OnDropEffect()
    {
        PillManager.Instance.RemoveWaitingPills(this);
    }
    
}
