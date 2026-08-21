using System;
using System.Collections.Generic;
public class StructureMatcher
{
    public ResultObject SearchStructure(BoardState boardState, StructureData structureData, Mark mark)
    {
        if (boardState == null) throw new ArgumentNullException(nameof(boardState));
        if (structureData == null) throw new ArgumentNullException(nameof(structureData));
        if (mark == Mark.Empty) throw new ArgumentException(nameof(mark));
        for (int row = 0; row < boardState.SideSize; row++)
        {
            for (int col = 0; col < boardState.SideSize; col++)
            {
                ResultObject result = CheckOneStructure(boardState, structureData.OffsetCells, row, col, mark);
                if (result.Coincidence) return result;
            }
        }
        return new ResultObject(false,new List<int>());
    }

    private ResultObject CheckOneStructure(BoardState boardState, IReadOnlyList<OffsetCell> offsetCells, int row, int column, Mark mark)
    {
        List<int> result = new List<int>();
        foreach (var offset in offsetCells)
        {
            int absRow = offset.Row + row;
            int absColumn = offset.Column + column;
            if (!boardState.IsCoordinateCorrect(absRow, absColumn)) return new ResultObject(false, new List<int>());
            int correctIndex = boardState.GetIndexCell(absRow, absColumn);
            if (boardState.GetCell(correctIndex) != mark) return new ResultObject(false, new List<int>());
            result.Add(correctIndex);
        }
        if (result.Count > 0) return new ResultObject(true, result);
        return new ResultObject(false, new List<int>());
    }
}