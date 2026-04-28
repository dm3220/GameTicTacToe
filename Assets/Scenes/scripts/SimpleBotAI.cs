public class SimpleBotAI
{
    public int GetMove(Mark[] cells)
    {
        //если для победы остался 1 ход
        int win = FindMoveToCompleteLine(cells, Mark.O);
        if (win != -1) return win;
        //если нужно заблокировать ход игрока
        int block = FindMoveToCompleteLine(cells, Mark.X);
        if (block != -1) return block;
        //если свободен центр
        if (cells[4] == Mark.Empty) return 4;
        int[] corners = { 0, 2, 6, 8 };
        //если свободен угол
        foreach (int i in corners)
            if (cells[i] == Mark.Empty) return i;
        int[] sides = { 1, 3, 5, 7 };
        //если свободна сторона
        foreach (int i in sides)
            if (cells[i] == Mark.Empty) return i;
        //если первая клетка пустая
        for (int i = 0; i < 9; i++)
            if (cells[i] == Mark.Empty) return i;
        return -1;
    }

    private int FindMoveToCompleteLine(Mark[] cells, Mark mark)
    {

        for (int i = 0; i < WinLines.Lines.GetLength(0); i++)
        {
            int countWho = 0;
            int indexEmpty = -1;
            int a = WinLines.Lines[i, 0];
            int b = WinLines.Lines[i, 1];
            int c = WinLines.Lines[i, 2];
            if (cells[a] == mark) countWho++;
            else if (cells[a] == Mark.Empty) indexEmpty = a;
            if (cells[b] == mark) countWho++;
            else if (cells[b] == Mark.Empty) indexEmpty = b;
            if (cells[c] == mark) countWho++;
            else if (cells[c] == Mark.Empty) indexEmpty = c;

            if (countWho == 2 && indexEmpty != -1)
                return indexEmpty;
        }
        return -1;
    }
}