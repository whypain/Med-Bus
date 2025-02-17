using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PillClass", menuName = "Pill/PillClass")]
public class PillType : ScriptableObject
{
    public IllnessFlag Illness;
    public List<PillProduct> PillTypes;
}
