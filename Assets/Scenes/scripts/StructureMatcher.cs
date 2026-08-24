using System;
using System.Collections.Generic;
public class StructureMatcher
{
    public ResultObject SearchStructure(BoardState boardState, StructureData structureData, Mark mark)// проверяем все поле на наличие структур
    {
        if (boardState == null) throw new ArgumentNullException(nameof(boardState));
        if (structureData == null) throw new ArgumentNullException(nameof(structureData));
        if (mark == Mark.Empty) throw new ArgumentException(nameof(mark));
        IReadOnlyList<OffsetCell> offsets = structureData.OffsetCells;
        for (int i = 0; i < 4; i++)
        {
            for (int row = 0; row < boardState.SideSize; row++)
            {
                for (int col = 0; col < boardState.SideSize; col++)
                {
                    ResultObject result = CheckOneStructure(boardState, offsets, row, col, mark);
                    if (result.Coincidence) return result;
                }
            }
            IReadOnlyList<OffsetCell> newOffsets = RotateNewCollection(offsets);
            offsets = Normalize(newOffsets);
        }
        return new ResultObject(false,new List<int>());
    }

    private ResultObject CheckOneStructure(BoardState boardState, IReadOnlyList<OffsetCell> offsetCells, int row, int column, Mark mark) // проверяем подходит ли структура которая у нас есть с тем что на поле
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

    private List<OffsetCell> RotateNewCollection(IReadOnlyList<OffsetCell> offsetCells) //поворот структуры
    {
        List<OffsetCell> newOffsets = new List <OffsetCell>();
        foreach (var offset in offsetCells)
        {
            int row = offset.Column;
            int column = -(offset.Row);
            OffsetCell offsets = new OffsetCell(row, column);
            newOffsets.Add(offsets);
        }
        return newOffsets;
    }

    private List<OffsetCell> Normalize(IReadOnlyList<OffsetCell> offsetCells)//нормализация структуры что бы можно было сравнить с SO структуры
    {
        if (offsetCells == null) throw new ArgumentNullException(nameof(offsetCells), "Коллекция не может быть пустой.");
        if (offsetCells.Count == 0) throw new ArgumentException("В коллекции 0 элементов.", nameof(offsetCells));
        int minRow = offsetCells[0].Row;
        int minColumn = offsetCells[0].Column;
        foreach (var offset in offsetCells)
        {
            if (offset.Row < minRow) minRow = offset.Row;
            if (offset.Column < minColumn) minColumn = offset.Column;
        }
        List<OffsetCell> normalizeOffset = new List<OffsetCell>();
        foreach(var offset in offsetCells)
        {
            int row = offset.Row - minRow;
            int column = offset.Column - minColumn;
            OffsetCell offsets = new OffsetCell(row, column);
            normalizeOffset.Add(offsets);
        }
        return normalizeOffset;
    }
}