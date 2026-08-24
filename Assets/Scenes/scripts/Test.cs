using System;
using UnityEngine;

public class Test : MonoBehaviour
{
    [SerializeField] private StructureData L;
    void Start()
    {
        BoardState boardState = new BoardState(3);
        boardState.SetCell(2, Mark.X);
        boardState.SetCell(5, Mark.X);
        boardState.SetCell(8, Mark.X);
        boardState.SetCell(4, Mark.X);
        boardState.SetCell(3, Mark.X);
        StructureMatcher structureMatcher = new StructureMatcher();
        ResultObject a = structureMatcher.SearchStructure(boardState, L, Mark.X);
        foreach (var b in a.IndexFindStructure)
        {
            Debug.Log(b);
        }
        Debug.Log(a.Coincidence);
    }
}
