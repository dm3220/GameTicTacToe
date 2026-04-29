using System;
using System.Collections;
using UnityEngine;

public class OfflineGameController : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioManager audioManager;

    [Header("Animation")]
    [SerializeField] private CellsAnimator cellAnimator;
    [SerializeField] private ButtonAnimator buttonAnimator;
    [SerializeField] private WinLineAnimator winLineAnimator;

    [Header("UI")]
    [SerializeField] private OfflineBoardUI boardUI;
    [SerializeField] private OfflineGameResultUI resultUI;
    [SerializeField] private TurnIndicatorUI turnIndicatorUI;

    [Header("Health and setting for healths")]
    [SerializeField] private HealthUI healthUI;
    [SerializeField] private DiceUI diceUI;
    [SerializeField] private int lineDamage = 25;
    [SerializeField] private int healAmount = 15;
    [SerializeField] private int diceDamage = 10;
    [SerializeField] private int turnsToRandomDice = 6;
    [SerializeField] private PlayerHealth xHealth;
    [SerializeField] private PlayerHealth oHealth;

    private BoardState boardState;
    private Mark currentPlayer = Mark.X;
    private bool gameOver = false;
    private int[] winLine = new int[3];
    private SimpleBotAI bot;
    private Coroutine PauseCor;
    private DiceRoller diceRoller;
    private DiceEventSystem diceEventSystem;
    private MatchEffects matchEffects;
    private int turnsWithoutLine;

    private void Start()
    {
        bot = new SimpleBotAI();
        boardState = new BoardState();
        diceRoller = new DiceRoller();
        matchEffects = new MatchEffects();
        diceEventSystem = new DiceEventSystem();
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
            HandleLineCompleted(currentPlayer);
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
            HandleLineCompleted(Mark.O);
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

    private void HandleLineCompleted(Mark attacker)
    {
        BlockButton(true);
        int damage = CalculateDamage(attacker);
        Mark defender = GetDefender(attacker);
        turnsWithoutLine = 0;
        winLineAnimator?.AnimateWinLine(boardUI.CellButtons, winLine);
        if (defender == Mark.X)
        {
            ApplyDamageToPlayer(Mark.X, damage);
            if (xHealth.IsDead())
            {
                gameOver = true;
                resultUI?.ShowWin(attacker);
            }
        }   
        if (defender == Mark.O)
        {
            ApplyDamageToPlayer(Mark.O, damage);
            if (oHealth.IsDead())
            {
                gameOver = true;
                resultUI?.ShowWin(attacker);
            }
        }
        if (gameOver) return;
        diceEventSystem.GetEventByRoll(diceRoller.Roll());
        StartCoroutine(StartNextRoundAfterDelay());
    }

    private Mark GetDefender(Mark attacker)
    {
        if (attacker == Mark.X) return Mark.O;
        return Mark.X;
    }

    private void ApplyDamageToPlayer(Mark target, int damage)
    {
        if (target == Mark.O) oHealth.TakeDamage(damage);
        if (target == Mark.X) xHealth.TakeDamage(damage);

        healthUI?.Refresh(xHealth.CurrentHealth, oHealth.CurrentHealth);
    }

    private int CalculateDamage(Mark attacker)
    {
        int damage = lineDamage;

        if (matchEffects.ConsumeDoubleDamage(attacker)) damage *= 2;

        return damage;
    }

    private IEnumerator StartNextRoundAfterDelay()
    {
        yield return new WaitForSeconds(1f);

        if (gameOver) yield break;
        boardState?.Clear();
        boardUI?.ResetBoard(boardState.Cells);
        turnIndicatorUI?.ShowTurn(currentPlayer);
        if (GameModeSettings.PlayWithBot && currentPlayer == Mark.O)
        {
            BlockButton(true);
            PauseCor = StartCoroutine(BotMoveDelay());
        }
        else BlockButton(false);
    }
}