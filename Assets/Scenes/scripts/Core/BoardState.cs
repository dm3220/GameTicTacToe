using System;

public class BoardState
{
    private readonly Mark[] cells;
    private readonly CellType[] cellsType;
    private readonly int[] blockTurns;
    private readonly int sideSize;
    public int SideSize { get { return sideSize; } }

    public Mark[] Cells => cells;

    public BoardState(int size)
    {
        if (size <= 0) throw new ArgumentException("Неправильный размер поля!");
        sideSize = size;
        cells = new Mark[size*size];
        cellsType = new CellType[size * size];
        blockTurns = new int[size * size];
        Clear();
    }

    public BoardState CopyBoardState()
    {
        BoardState copyBoard = new BoardState(sideSize);
        for (int i = 0; i < Cells.Length; i++)
        {
            copyBoard.SetCell(i, GetCell(i));
            copyBoard.SetCellType(i, GetCellType(i));
            copyBoard.SetCellBlock(i, GetCellBlock(i));
        }
        return copyBoard;
    }

    public void ReduceTimeToBlock()
    {
        for (int i = 0; i < blockTurns.Length; i++)
        {
            if (blockTurns[i] > 0) blockTurns[i] -= 1;
        }
    }

    public int GetCellBlock(int index)
    {
        CheckExceptableIndex(index);
        return blockTurns[index];
    }

    public void SetCellBlock(int index, int blockTurn)
    {
        CheckExceptableIndex(index);
        if (blockTurn < 0) throw new ArgumentOutOfRangeException(nameof(blockTurn), "blockTurn не может быть отрицательным");
        blockTurns[index] = blockTurn;
    }

    public bool IsCellBlocked(int index)
    {
        CheckExceptableIndex(index);
        return blockTurns[index] > 0;
    }

    public CellType GetCellType(int index)
    {
        CheckExceptableIndex(index);
        return cellsType[index];
    }

    public void SetCellType(int index, CellType cellType)
    {
        CheckExceptableIndex(index);
        cellsType[index] = cellType;
    }

    public bool IsCoordinateCorrect(int row, int column)
    {
        if (row >= 0 && row < sideSize && column >= 0 && column < sideSize) return true;
        return false;
    }

    public int GetIndexCell(int row, int column)
    {
        if (!IsCoordinateCorrect(row, column)) throw new ArgumentException("Координата некорректная.");
        return row * sideSize + column;
    }

    public Mark GetCell(int index)
    {
        CheckExceptableIndex(index);
        return cells[index];
    }

    public bool IsCellEmpty(int index)
    {
        CheckExceptableIndex(index);
        return cells[index] == Mark.Empty;
    }

    public void SetCell(int index, Mark mark)
    {
        CheckExceptableIndex(index);
        cells[index] = mark;
    }

    public void Clear()
    {
        for (int i = 0; i < cells.Length; i++)
        {
            cells[i] = Mark.Empty;
        }
    }

    public void ClearCell(int index)
    {
        CheckExceptableIndex(index);
        cells[index] = Mark.Empty;
    }
    private void CheckExceptableIndex(int index)//проверка на ошибку в массиве
    {
        if (index < 0 || index >= cells.Length) throw new ArgumentOutOfRangeException("Индекс за пределами массива.");
    }
}