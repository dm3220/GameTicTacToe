using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "StructureData", menuName = "Scriptable Objects/StructureData")]
public class StructureData : ScriptableObject
{
    [SerializeField] private string nameStructure;
    [SerializeField] private List<OffsetCell> offsetCell;
    [SerializeField] private EffectStructure effectStructure;
    [SerializeField] private int effectValue;
    [SerializeField] private StructureType structureType;

    public string StructureName { get { return nameStructure; } }
    public IReadOnlyList<OffsetCell> OffsetCells { get { return offsetCell; } }
    public EffectStructure EffectStructure { get { return effectStructure; } }
    public int EffectValue { get { return effectValue; } }
    public StructureType StructureType { get { return structureType; } }
}