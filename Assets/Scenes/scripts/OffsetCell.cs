using System;
using UnityEngine;

[Serializable]
public class OffsetCell
{
    [SerializeField] private int row;
    [SerializeField] private int column;

    public int Row { get { return row; } }
    public int Column { get { return column; } }

    public OffsetCell(int row, int column)
    {
        this.row = row;
        this.column = column;
    }
}
