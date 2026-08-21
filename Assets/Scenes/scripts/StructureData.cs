using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "StructureData", menuName = "Scriptable Objects/StructureData")]
public class StructureData : ScriptableObject
{
    [SerializeField] private string nameStructure;
    [SerializeField] private List<OffsetCell> offsetCell;

    public string StructureName { get { return nameStructure; } }
    public IReadOnlyList<OffsetCell> OffsetCells { get { return offsetCell; } }
}
