using System;
using UnityEngine;

public class Test : MonoBehaviour
{
    [SerializeField] private StructureData L;
    void Start()
    {
        BoardState boardState = new BoardState(3);
        boardState.SetCell(0, Mark.X);
        boardState.SetCell(1, Mark.X);
        boardState.SetCell(4, Mark.X);
        StructureMatcher structureMatcher = new StructureMatcher();
        ResultObject a = structureMatcher.SearchStructure(boardState, L, Mark.X);
        foreach (var b in a.IndexFindStructure)
        {
            Debug.Log(b);
        }
        Debug.Log(a.Coincidence);
    }
}
