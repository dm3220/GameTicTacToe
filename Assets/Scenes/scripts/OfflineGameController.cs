using System.Collections;
using UnityEngine;

public class OfflineGameController : MonoBehaviour
{
    [Header("Manager and UI")]
    [SerializeField] private AudioManager audioManager;
    [SerializeField] private CellsAnimator cellAnimator;
    [SerializeField] private ButtonAnimator buttonAnimator;
    [SerializeField] private WinLineAnimator winLineAnimator;
    [SerializeField] private OfflineBoardUI boardUI;
    [SerializeField] private OfflineGameResultUI resultUI;
    [SerializeField] private TurnIndicatorUI turnIndicatorUI;

    private BoardState boardState;
    private Mark currentPlayer = Mark.X;
    private bool gameOver = false;
    private int[] winLine = new int[3];
    private SimpleBotAI bot;
    private Coroutine PauseCor;

    private void Start()
    {
        bot = new SimpleBotAI();
        boardState = new BoardState();
    }

    private void CheckInWin()
    {
        gameOver = true;

        resultUI?.ShowWin(currentPlayer);
        winLineAnimator?.AnimateWinLine(boardUI.CellButtons, winLine);
        audioManager?.PlayWin();
        return;
    }

    public void OnCellClicked(int index)
    {
        if (gameOver) return;
        if (!boardState.IsCellEmpty(index)) return;

        buttonAnimator?.AnimateClick(boardUI.CellButtons[index]);
        boardState.SetCell(index, currentPlayer);
        boardUI?.ShowMark(index, currentPlayer);
        cellAnimator?.AnimateAppear(boardUI.GetCellTransform(index));
        boardUI.CellButtons[index].interactable = false;
        if (GameRules.CheckWin(boardState.Cells, currentPlayer, out winLine))
        {
            CheckInWin();
            return;
        }
        if (GameRules.IsDraw(boardState.Cells))
        {
            gameOver = true;
            resultUI?.ShowDraw();
            audioManager?.PlayDraw();
            return;
        }

        UpdateTurnUI();
        audioManager.PlayPlaceMark();

        if (!gameOver && currentPlayer == Mark.O && GameModeSettings.PlayWithBot)
        {
            BlockButton(true);
            PauseCor = StartCoroutine(BotMoveDelay());
        }
    }

    private void BotTurn()
    {
        int move = bot.GetMove(boardState.Cells);

        if (gameOver) return;
        if (move == -1) return;
        if (!boardState.IsCellEmpty(move)) return;

        boardState.SetCell(move, Mark.O);
        boardUI?.ShowMark(move, Mark.O);
        cellAnimator?.AnimateAppear(boardUI.GetCellTransform(move));
        boardUI.CellButtons[move].interactable = false;

        if (GameRules.CheckWin(boardState.Cells, Mark.O, out winLine))
        {
            CheckInWin();
            return;
        }

        if (GameRules.IsDraw(boardState.Cells))
        {
            gameOver = true;
            resultUI?.ShowDraw();
            audioManager?.PlayDraw();
            return;
        }
        audioManager?.PlayPlaceMark();
        UpdateTurnUI();
        if (!gameOver) BlockButton(false);
    }

    private void BlockButton(bool blocked)
    {
        boardUI?.SetButtonsBlocked(blocked, boardState.Cells);
    }

    public void PauseGame()
    {
        if (gameOver) return;

        StopBotDelay();
        BlockButton(true);
    }

    public void ResumeGame()
    {
        if (gameOver) return;

        if (currentPlayer == Mark.O && GameModeSettings.PlayWithBot && PauseCor == null)
        {
            PauseCor = StartCoroutine(BotMoveDelay());
            return;
        }

        BlockButton(false);
    }

    private void StopBotDelay()
    {
        if (PauseCor == null) return;

        StopCoroutine(PauseCor);
        PauseCor = null;
    }

    private void UpdateTurnUI()
    {
        if (currentPlayer == Mark.X) currentPlayer = Mark.O;
        else currentPlayer = Mark.X;

        turnIndicatorUI?.ShowTurn(currentPlayer);
    }

    public void ResetGameState()
    {
        gameOver = false;
        currentPlayer = Mark.X;
        PauseCor = null;
    }

    public void Restart()
    {
        audioManager?.PlayButtonClick();
        StartCoroutine(RestartWithDelay());
    }

    private IEnumerator RestartWithDelay()
    {
        yield return new WaitForSeconds(0.5f);

        StopAllCoroutines();

        ResetGameState();

        resultUI?.HideAll();
        turnIndicatorUI?.ShowTurn(currentPlayer);
        boardState.Clear();
        boardUI?.ResetBoard(boardState.Cells);
    }

    private IEnumerator BotMoveDelay()
    {
        yield return new WaitForSeconds(1f);
        BotTurn();
        PauseCor = null;
    }
}