using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Timeline;
using static TicTacToeGame;

public class AI
{
    public int GetMove(Mark[] cells)
    {
        //если для победы остался 1 ход
        int win = FindWinningMove(cells, Mark.O);
        if (win != -1) return win;
        //если нужно заблокировать ход игрока
        int block = FindWinningMove(cells, Mark.X);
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

    public int FindWinningMove(Mark[] cells, Mark who)
    {
        int[,] lines = {
          {0,1,2},   // 0
          {3,4,5},   // 1
          {6,7,8},   // 2
          {0,3,6},   // 3
          {1,4,7},   // 4
          {2,5,8},   // 5
          {0,4,8},   // 6
          {2,4,6}    // 7
        };

        for (int i = 0; i < 8; i++)
        {
            int countWho = 0;
            int indexEmpty = -1;
            int a = lines[i, 0];
            int b = lines[i, 1];
            int c = lines[i, 2];
            if (cells[a] == who) countWho++;
            else if (cells[a] == Mark.Empty) indexEmpty = a;
            if (cells[b] == who) countWho++;
            else if (cells[b] == Mark.Empty) indexEmpty = b;
            if (cells[c] == who) countWho++;
            else if (cells[c] == Mark.Empty) indexEmpty = c;

            if (countWho == 2 && indexEmpty != -1)
                return indexEmpty;
        }
        return -1;
    }
}
