using Mirror;
using System.Collections.Generic;
using UnityEngine;

public class SyncListMark : SyncList<Mark> { }

public class NetworkGameManager : NetworkBehaviour
{
    public readonly SyncListMark cells = new SyncListMark();
    [SyncVar(hook = nameof(OnCurrentTurnChanged))]
    public Mark currentturn;
    [SyncVar(hook = nameof(OnGameOverChanged))]
    public bool gameover = false;
    [SyncVar(hook = nameof(OnMatchStartChanged))]
    public bool matchstart = false;
    [SyncVar(hook = nameof(OnWinMarkChanged))]
    public Mark winMark;
    private BoardUI board;
    private NetworkPlayer playerX;
    private NetworkPlayer playerO;
    private int[] winLine = new int[3];
    private List<NetworkPlayer> playerList = new List<NetworkPlayer>();


    public override void OnStartClient()
    {
        base.OnStartClient();

        cells.OnAdd += OnCellAdded;
        cells.OnSet += OnCellSet;
        cells.OnClear += OnCellCleared;
    }

    public override void OnStopClient()
    {
        base.OnStopClient();

        cells.OnAdd -= OnCellAdded;
        cells.OnSet -= OnCellSet;
        cells.OnClear -= OnCellCleared;
    }

    private void OnCellAdded(int index)
    {
        if (board == null) board = FindAnyObjectByType<BoardUI>();
        if (board == null) return;

        board.RefreshBoard();
        board.BlockCell();
    }

    private void OnCellSet(int index, Mark oldValue)
    {
        if (board == null) board = FindAnyObjectByType<BoardUI>();
        if (board == null) return;

        board.RefreshBoard();
        board.BlockCell();
    }

    private void OnCellCleared()
    {
        if (board == null) board = FindAnyObjectByType<BoardUI>();
        if (board == null) return;

        board.RefreshBoard();
        board.BlockCell();
    }

    public void StartMatch(NetworkPlayer firstplayer, NetworkPlayer secondplayer)
    {
        matchstart = true;
        playerX = firstplayer;
        playerO = secondplayer;
        winMark = Mark.Empty;
        firstplayer.SetMark(Mark.X);
        secondplayer.SetMark(Mark.O);
        ClearBoard();
        currentturn = Mark.X;
        gameover = false;
        board?.RefreshBoard();
        board?.BlockCell();
    }

    private void OnCurrentTurnChanged(Mark oldValue, Mark newValue)
    {
        if (board == null) board = FindAnyObjectByType<BoardUI>();
        if (board == null) return;

        board.BlockCell();
    }

    private void OnMatchStartChanged(bool oldValue, bool newValue)
    {
        if (board == null) board = FindAnyObjectByType<BoardUI>();
        if (board == null) return;

        board.BlockCell();
    }

    private void OnGameOverChanged(bool oldValue, bool newValue)
    {
        if (board == null) board = FindAnyObjectByType<BoardUI>();
        if (board == null) return;

        board.BlockCell();
    }

    private void OnWinMarkChanged(Mark oldValue, Mark newValue)
    {
        if (board == null) board = FindAnyObjectByType<BoardUI>();
        if (board == null) return;

        board.BlockCell();
        board.ShowResult(newValue);
    }

    public void AddPlayer(NetworkPlayer player)
    {
        if (playerList.Contains(player)) return;
        else playerList.Add(player);
        if (playerList.Count == 2) StartMatch(playerList[0], playerList[1]);
    }

    public void RemovePlayer(NetworkPlayer player)
    {
        playerList.Remove(player);
        matchstart = false;
        gameover = false;
        ClearBoard();
        board?.BlockCell();
    }

    [Server]
    public void ClearBoard()
    {
        cells.Clear();
        for (int i = 0; i < 9; i++)
            cells.Add(Mark.Empty);
    }

    public void ChangeTurn()
    {
        if (currentturn == Mark.X) currentturn = Mark.O;
        else currentturn = Mark.X;
    }

    private bool CheckWin(Mark player)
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

        for (int i = 0; i < lines.GetLength(0); i++)
        {
            int a = lines[i, 0];
            int b = lines[i, 1];
            int c = lines[i, 2];
            if (player == cells[a] && player == cells[b] && player == cells[c])
            {
                winLine[0] = a;
                winLine[1] = b;
                winLine[2] = c;
                return true;
            }
        }
        return false;
    }

    private bool IsDraw()
    {
        for (int i = 0;i < cells.Count;i++)
        {
            if (cells[i] == Mark.Empty) return false;
        }
        return true;
    }

    public void TryMakeMove(NetworkPlayer player, int index)
    {
        Debug.Log($"[TryMakeMove] req from={player.PlayerName}, mark={player.PlayerMark}, turn={currentturn}, index={index}, gameover={gameover}");

        if (gameover)
        {
            Debug.Log("[TryMakeMove] reject: gameover");
            return;
        }

        if (index < 0 || index > 8)
        {
            Debug.Log("[TryMakeMove] reject: bad index");
            return;
        }

        if (player.PlayerMark != currentturn)
        {
            Debug.Log("[TryMakeMove] reject: not your turn");
            return;
        }

        if (cells[index] != Mark.Empty)
        {
            Debug.Log("[TryMakeMove] reject: cell not empty");
            return;
        }

        cells[index] = player.PlayerMark;
        Debug.Log($"[TryMakeMove] accepted: set {player.PlayerMark} at {index}");

        if (CheckWin(player.PlayerMark))
        {
            gameover = true;
            winMark = player.PlayerMark;
            board?.RefreshBoard();
            board?.BlockCell();
            return;
        }

        if (IsDraw())
        {
            gameover = true;
            winMark = Mark.Empty;
            board?.RefreshBoard();
            board?.BlockCell();
            return;
        }

        ChangeTurn();
    }

    [ClientRpc]
    public void RpcRefreshBoard()
    {
        if (board == null) return;
        board.RefreshBoard();
        board.BlockCell();
    }
}
