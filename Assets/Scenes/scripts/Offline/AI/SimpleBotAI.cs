using System.Collections.Generic;
using UnityEngine;

public class SimpleBotAI
{
    private StructureMatcher structureMatcher;

    public SimpleBotAI()
    {
        structureMatcher = new StructureMatcher();
    }

    public bool FindStructureMove(BoardState boardState, StructureData structureData, int index, Mark botMark)
    {
        BoardState copyBoard = boardState.CopyBoardState();
        copyBoard.SetCell(index, botMark);
        ResultObject result = structureMatcher.SearchStructure(copyBoard, structureData, botMark);
        return result.Coincidence;
    }

    public List<int> RightMove(BoardState boardState, StructureData structureData, Mark botMark)
    {
        List <int> rightIndexs = new List <int>();
        for (int i = 0; i < boardState.Cells.Length; i++)
        {
            if (!boardState.IsCellEmpty(i)) continue;
            bool result = FindStructureMove(boardState, structureData, i, botMark);
            if (result) rightIndexs.Add(i);
        }
        return rightIndexs;
    }

    public int GetRandomIndex(List <int> indexes)
    {
        if (indexes.Count == 0) return -1;
        int index = UnityEngine.Random.Range(0, indexes.Count);
        return indexes[index];
    }

    public StructureData GetNextStructure(PlayerMatchState playerMatchState)
    {
        IReadOnlyList <StructureData> structureDatas = playerMatchState.StructureDatas;
        List <StructureData> curruntDatas = new List <StructureData>();
        for (int i = 0;i < structureDatas.Count; i++)
        {
            if (structureDatas[i] == playerMatchState.LastActivatedStructure) continue;
            curruntDatas.Add(structureDatas[i]);
        }
        playerMatchState.ChangeStructure(curruntDatas[Random.Range(0, curruntDatas.Count)]);
        return playerMatchState.CurrentStructure;
    }

    public List <int> SearchRemoveOrBlock(BoardState boardState, Mark mark)
    {
        List <int> currentIndexs = new List <int>();
        for (int i = 0; i < boardState.Cells.Length; i++)
        {
            if (boardState.Cells[i] == mark) currentIndexs.Add(i);
        }
        return currentIndexs;
    }

    public BotMove GetMove(BotDifficulty _Difficulty, Mark botMark, Mark playerMark, StructureData structureData, BoardState botboardState, BoardState playerBoardState, PlayerMatchState botMatchState)
    {
        List<int> result = RightMove(botboardState, structureData, botMark);
        List<int> currentIndexs = SearchRemoveOrBlock(playerBoardState, playerMark);
        int index = GetRandomIndex(result);
        if (index != -1) return new BotMove(CurrentMoveType.Build, index);
        if (botMatchState.CanInterfere)
        {
            if (currentIndexs.Count != 0)
            {
                int botIndex = GetRandomIndex(currentIndexs);
                return new BotMove(CurrentMoveType.Remove, botIndex);
            }
        }
        if (_Difficulty == BotDifficulty.Easy) return new BotMove(CurrentMoveType.Build, GetEasyMove(botboardState.Cells, botMark, playerMark));
        if (_Difficulty == BotDifficulty.Normal) return new BotMove(CurrentMoveType.Build, GetNormalMove(botboardState.Cells, botMark, playerMark));
        if (_Difficulty == BotDifficulty.Hard) return new BotMove(CurrentMoveType.Build, GetHardMove(botboardState.Cells, botMark, playerMark));
        return new BotMove(CurrentMoveType.Build, GetNormalMove(botboardState.Cells, botMark, playerMark));
    }

    private int GetEasyMove(Mark[] cells, Mark botMark, Mark playerMark)
    {
        int rollwin = UnityEngine.Random.Range(0, 100);
        int rollblock = UnityEngine.Random.Range(0, 100);
        var win = FindMoveToCompleteLine(cells, botMark);
        var block = FindMoveToCompleteLine(cells, playerMark);
        if (win != -1 && rollwin < 50) return win;
        if (block != -1 && rollblock < 40) return block;
        return GetRandomMove(cells);
    }

    private int GetNormalMove(Mark[] cells, Mark botMark, Mark playerMark)
    {
        var win = FindMoveToCompleteLine(cells, botMark);
        var block = FindMoveToCompleteLine(cells, playerMark);
        int[] corner = new int[] { 0, 2, 6, 8 };
        int[] side = new int[] { 1, 3, 5, 7 };
        if (win != -1) return win;
        if (block != -1) return block;
        if (cells[4] == Mark.Empty) return 4;
        foreach (int index in corner)
        {
            if (cells[index] == Mark.Empty) return index;
        }
        foreach (int index in side)
        {
            if (cells[index] == Mark.Empty) return index;
        }
        return -1;
    }

    private int GetHardMove(Mark[] cells, Mark botMark, Mark playerMark)
    {
        int bestScore = -1000;
        int bestMove = -1;
        for (int i = 0; i < cells.Length; i++)
        {
            if (cells[i] == Mark.Empty)
            {
                cells[i] = botMark;
                int score = MiniMax(cells, false, botMark, playerMark);
                cells[i] = Mark.Empty;
                if (score > bestScore)
                {
                    bestScore = score;
                    bestMove = i;
                }
            }
        }
        if (ShouldMakeMistake()) return GetMistakeMove(cells, bestMove);
        return bestMove;
    }

    private int MiniMax(Mark[] cells, bool isBotTurn, Mark botMark, Mark playerMark)// логика выбора клетки для бота
    {
        if (GameRules.CheckWin(cells, botMark, out _))
            return +10;
        if (GameRules.CheckWin(cells, playerMark, out _))
            return -10;
        if (GameRules.IsDraw(cells)) return 0;
        if (isBotTurn)
        {
            int bestScore = -1000;
            for (int i = 0;i < cells.Length; i++)
            {
                if (cells[i] == Mark.Empty)
                {
                    cells[i] = botMark;
                    int score = MiniMax(cells, false, botMark, playerMark);
                    cells[i] = Mark.Empty;
                    if (score > bestScore) bestScore = score;
                }
            }
            return bestScore;
        }
        else
        {
            int bestScore = 1000;
            for (int i = 0; i < cells.Length; i++)
            {
                if (cells[i] == Mark.Empty)
                {
                    cells[i] = playerMark;
                    int score = MiniMax(cells, true, botMark, playerMark);
                    cells[i] = Mark.Empty;
                    if (score < bestScore) bestScore = score;
                }
            }
            return bestScore;
        }
    }

    private bool ShouldMakeMistake()// должен ли бот ошибиться
    {
        int mistake = GameModeSettings.BotMistakeChance;

        if (mistake == 0) return false;

        int randomNumber = UnityEngine.Random.Range(0, 99);

        if (randomNumber < mistake) return true;
        else return false;
    }

    private int GetMistakeMove(Mark[] cells, int bestMove)// убираем правильный ход что бы бот реально ошибся
    {
        List<int> emptyCells = new List<int>();

        for (int i = 0; i < cells.Length; i++)
        {
            if (cells[i] == Mark.Empty) emptyCells.Add(i);
        }

        emptyCells.Remove(bestMove);

        if (emptyCells.Count > 0)
        {
            int randomIndex = UnityEngine.Random.Range(0, emptyCells.Count);
            return emptyCells[randomIndex];
        }

        return bestMove;
    }

    private int GetRandomMove(Mark[] cells)// выбираем рандомную клетку для хода
    {
        List<int> emptyCells = new List<int>();
        for (int i = 0; i < cells.Length; i++)
        {
            if (cells[i] == Mark.Empty) emptyCells.Add(i);
        }

        if (emptyCells.Count == 0) return -1;

        int randomIndex = UnityEngine.Random.Range(0, emptyCells.Count); 

        return emptyCells[randomIndex];
    }
    private int FindMoveToCompleteLine(Mark[] cells, Mark mark)//ищем клетку для победы или блокировки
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