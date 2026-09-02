using System;
using System.Collections;
using System.Collections.Generic;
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
    [SerializeField] private OfflineBoardUI boardUIOne;
    [SerializeField] private OfflineBoardUI boardUITwo;
    [SerializeField] private OfflineGameResultUI resultUI;
    [SerializeField] private TurnIndicatorUI indicatorUI;

    [Header("Health and setting for healths")]
    [SerializeField] private HealthUI healthUI;
    [SerializeField] private DiceUI diceUI;
    [SerializeField] private int lineDamage = 25;
    [SerializeField] private int healAmount = 15;
    [SerializeField] private int diceDamage = 10;
    [SerializeField] private int turnsToRandomDice = 6;
    [SerializeField] private PlayerHealth xHealth;
    [SerializeField] private PlayerHealth oHealth;

    [Header("Data")]
    [SerializeField] private List<StructureData> structureDataOne;
    [SerializeField] private List<StructureData> structureDataTwo;

    private StructureMatcher matcher;
    private PlayerMatchState playerMatchStateOne;
    private PlayerMatchState playerMatchStateTwo;
    private BoardState boardState;
    private Mark currentPlayer = Mark.X;
    private Mark playerMark;
    private Mark botMark;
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
        boardState = new BoardState(3);
        playerMatchStateOne = new PlayerMatchState(Mark.X, new BoardState(3), structureDataOne);
        playerMatchStateTwo = new PlayerMatchState(Mark.O, new BoardState(3), structureDataTwo);
        playerMatchStateOne.ChangeStructure(structureDataOne[0]);
        playerMatchStateTwo.ChangeStructure(structureDataTwo[0]);
        matcher = new StructureMatcher();
        diceRoller = new DiceRoller();
        matchEffects = new MatchEffects();
        diceEventSystem = new DiceEventSystem();
        playerMark = GameModeSettings.PlayerMark;
        if (playerMark == Mark.O) botMark = Mark.X;
        else botMark = Mark.O;
        indicatorUI?.ShowTurn(currentPlayer);
        if (GameModeSettings.PlayWithBot && botMark == Mark.X)
        {
            BlockButton(true);
            PauseCor = StartCoroutine(BotMoveDelay());
        }
        healthUI?.Initialize(xHealth.MaxHealth);
        healthUI?.Refresh(xHealth.CurrentHealth, oHealth.CurrentHealth);
        RefreshBoard();
    }

    public void ChangeActiveStructure(StructureData structureData)//изменение активной структуры
    {
        if (gameOver) return;

        PlayerMatchState currentPlayerMatchState = GetPlayerMatchState(currentPlayer);
        StructureData currentStructure = currentPlayerMatchState.CurrentStructure;

        if (currentPlayerMatchState.LastActivatedStructure == structureData) return;
        if (structureData == currentStructure) return;

        currentPlayerMatchState.ChangeStructure(structureData);
        
        UpdateTurn();
    }

    private void ApplyEffectStructure(StructureData structureData, Mark mark)//применение эффекта структуры(урона и тд)
    {
        if (structureData == null) throw new ArgumentNullException(nameof(structureData), "Значение null у данных структуры.");
        switch(structureData.EffectStructure)
        {
            case EffectStructure.Damage:
                Mark enemy = GetDefender(mark);
                int damage = structureData.EffectValue;
                ApplyDamageToPlayer(enemy, damage);
                break;
            case EffectStructure.Heal:
                int heal = structureData.EffectValue;
                HealPlayer(mark, heal);
                break;
            case EffectStructure.Defence:
                PlayerMatchState player = GetPlayerMatchState(mark);
                int defence = structureData.EffectValue;
                player.SetDefence(defence);
                break;
        }
    }

    private PlayerMatchState GetPlayerMatchState(Mark mark)//получаем текущий playerMatchState
    {
        if (mark == Mark.X) return playerMatchStateOne;
        else if (mark == Mark.O) return playerMatchStateTwo;
        else throw new ArgumentException("Неправильный аргумент.", nameof(mark));
    }

    private BoardState GetBoardStateForMark(Mark mark)//получаем текущий Mark игрока
    {
        return GetPlayerMatchState(mark).PlayerBoardState;
    }

    private OfflineBoardUI GetBoardUIForMark(Mark mark)//получаем текучий UI игрока
    {
        if (mark == Mark.X) return boardUIOne;
        else if (mark == Mark.O) return boardUITwo;
        else throw new ArgumentException("Неправильный аргумент.", nameof(mark));
    }

    private void RefreshBoard()//обновляем поле
    {
        BoardState currentBoardState = GetBoardStateForMark(currentPlayer);
        OfflineBoardUI currentBoardUI = GetBoardUIForMark(currentPlayer);
        Mark enemy = GetDefender(currentPlayer);
        BoardState enemyBoardState = GetBoardStateForMark(enemy);
        OfflineBoardUI enemyBoardUI = GetBoardUIForMark(enemy);
        currentBoardUI.SetButtonsBlocked(false, currentBoardState.Cells);
        enemyBoardUI.SetButtonsBlocked(true, enemyBoardState.Cells);
    }

    private void UpdateTurn()//смена хода игроков
    {
        if (currentPlayer == Mark.X) currentPlayer = Mark.O;
        else currentPlayer = Mark.X;

        indicatorUI.ShowTurn(currentPlayer);
        RefreshBoard();
    }

    private void IsEndMatchAfterEffect(Mark mark)//проверка на окончание матча
    {
        PlayerHealth healthEnemy;
        if (GetDefender(mark) == Mark.X) healthEnemy = xHealth;
        else healthEnemy = oHealth;
        if (healthEnemy.IsDead())
        {
            gameOver = true;
            resultUI.ShowWin(mark);
        }
    }

    public void OnCellClicked(int index)//что будет происходить при нажатии на одну клетку поля
    {
        if (gameOver) return;

        BoardState currentBoardState = GetBoardStateForMark(currentPlayer);
        OfflineBoardUI currentBoardUI = GetBoardUIForMark(currentPlayer);
        PlayerMatchState runTimePlayer = GetPlayerMatchState(currentPlayer);
        StructureData currentStructure = runTimePlayer.CurrentStructure;

        if (!currentBoardState.IsCellEmpty(index)) return;
        if (GameModeSettings.PlayWithBot && currentPlayer == botMark) return;
        if (currentStructure == runTimePlayer.LastActivatedStructure) return;

        currentBoardState.SetCell(index, currentPlayer);
        buttonAnimator?.AnimateClick(currentBoardUI.CellButtons[index]);
        currentBoardUI?.ShowMark(index, currentPlayer);
        cellAnimator?.AnimateAppear(currentBoardUI.GetCellTransform(index));
        currentBoardUI.CellButtons[index].interactable = false;
        ResultObject result = matcher.SearchStructure(currentBoardState, currentStructure, currentPlayer);

        if (result.Coincidence)// применяем эффект для структуры и удаляем найденную структуру
        {
            ApplyEffectStructure(currentStructure, currentPlayer);
            runTimePlayer.SetLastActivatedStructure(currentStructure);
            foreach (var indexFind in result.IndexFindStructure)
            {
                currentBoardState.ClearCell(indexFind);
            }
            currentBoardUI.RefreshUIEmptyCells(currentBoardState.Cells);
            IsEndMatchAfterEffect(currentPlayer);//проверка на то если хп врага меньше 0 то заканчиваем матч
        }
        if (gameOver) return;

        UpdateTurn();//смена игроков
        audioManager.PlayPlaceMark();

        if (!gameOver && currentPlayer == botMark && GameModeSettings.PlayWithBot)
        {
            BlockButton(true);
            PauseCor = StartCoroutine(BotMoveDelay());
        }
    }

    private void BotTurn()
    {
        int move = bot.GetMove(boardState.Cells, GameModeSettings.Difficulty, botMark, playerMark);

        if (gameOver) return;
        if (move == -1) return;
        if (!boardState.IsCellEmpty(move)) return;

        boardState.SetCell(move, botMark);
        boardUI?.ShowMark(move, botMark);
        cellAnimator?.AnimateAppear(boardUI.GetCellTransform(move));
        boardUI.CellButtons[move].interactable = false;

        if (GameRules.CheckWin(boardState.Cells, botMark, out winLine))
        {
            GameModeSettings.SetWinStreak(1);
            StartCoroutine(HandleLineCompleted(botMark));
            return;
        }

        if (GameRules.IsDraw(boardState.Cells))
        {
            GameModeSettings.SetWinStreak(0);
            StartCoroutine(HandleDrawRound());
            return;
        }
        audioManager?.PlayPlaceMark();
        UpdateTurn();

        if (!gameOver) BlockButton(false);
    }

    private void BlockButton(bool blocked)//блокировка кнопок
    {
        boardUI?.SetButtonsBlocked(blocked, boardState.Cells);
    }

    public void PauseGame()//пауза игры
    {
        if (gameOver) return;

        StopBotDelay();
        BlockButton(true);
    }

    public void ResumeGame()//возобноление игры
    {
        if (gameOver) return;

        if (currentPlayer == botMark && GameModeSettings.PlayWithBot && PauseCor == null)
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

    public void ResetGameState()
    {
        gameOver = false;
        currentPlayer = Mark.X;
        PauseCor = null;
    }

    public void Restart()//рестарт игры
    {
        audioManager?.PlayButtonClick();
        StartCoroutine(RestartWithDelay());
    }

    private IEnumerator RestartWithDelay()//обнуление всех данных для предоставления новых полей для игры
    {
        yield return new WaitForSeconds(0.5f);

        StopAllCoroutines();
        ResetGameState();

        BoardState boardOne = GetBoardStateForMark(Mark.X);
        BoardState boardTwo = GetBoardStateForMark(Mark.O);
        turnsWithoutLine = 0;
        xHealth.ResetHealth();
        oHealth.ResetHealth();
        healthUI.Refresh(xHealth.CurrentHealth, oHealth.CurrentHealth);
        diceUI.Hide();
        resultUI?.HideAll();
        indicatorUI?.ShowTurn(currentPlayer);
        boardOne.Clear();
        boardTwo.Clear();
        boardUIOne?.ResetBoard(boardOne.Cells);
        boardUITwo?.ResetBoard(boardTwo.Cells);
        RefreshBoard();
        if (GameModeSettings.PlayWithBot && currentPlayer == botMark)
        {
            BlockButton(true);
            PauseCor = StartCoroutine(BotMoveDelay());
        }
    }

    private IEnumerator HandleDrawRound()
    {
        turnsWithoutLine++;
        BlockButton(true);
        audioManager?.PlayDraw();
        if (turnsWithoutLine >= turnsToRandomDice)
        {
            turnsWithoutLine = 0;

            Mark randomPlayer = GetRandomPlayer();

            int number = diceRoller.Roll();
            DET diceEvent = diceEventSystem.GetEventByRoll(number);
            string description = diceEventSystem.GetDescription(diceEvent);

            yield return StartCoroutine(diceUI.PlayRoll(number, description));

            ApplyDiceEvent(randomPlayer, diceEvent);
        }
        yield return new WaitForSeconds(2f);
        boardState.Clear();
        boardUI?.ResetBoard(boardState.Cells);
        diceUI.Hide();
        if (GameModeSettings.PlayWithBot && currentPlayer == botMark) PauseCor = StartCoroutine(BotMoveDelay());
        else BlockButton(false);
    }

    private IEnumerator BotMoveDelay()
    {
        yield return new WaitForSeconds(1f);
        BotTurn();
        PauseCor = null;
    }

    private IEnumerator HandleLineCompleted(Mark attacker)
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
        if (gameOver) yield break;

        int number = diceRoller.Roll();
        DET diceEvent = diceEventSystem.GetEventByRoll(number);
        string description = diceEventSystem.GetDescription(diceEvent);
        yield return StartCoroutine(diceUI.PlayRoll(number, description));

        ApplyDiceEvent(attacker, diceEvent);
        StartCoroutine(StartNextRoundAfterDelay());
    }

    private void ApplyDiceEvent(Mark player, DET eventType)
    {
        Mark randomPlayer = GetRandomPlayer();
        switch (eventType)
        {
            case DET.DamageSelf:
                ApplyDamageToPlayer(player, diceDamage);
                break;
            case DET.SkipEnemyTurn:
                matchEffects.SetSkipTurn(randomPlayer);
                break;
            case DET.DamageEnemy:
                ApplyDamageToPlayer(GetDefender(player), diceDamage);
                break;
            case DET.DoubleNextDamage:
                matchEffects.SetDoubleDamage(player);
                break;
            case DET.HealSelf:
                HealPlayer(player, healAmount);
                break;
            case DET.Nothing:
                break;
        }
    }

    private Mark GetRandomPlayer()
    {
        int number = UnityEngine.Random.Range(0, 2);
        if (number == 0) return Mark.X;
        return Mark.O;
    }

    private Mark GetDefender(Mark attacker)
    {
        if (attacker == Mark.X) return Mark.O;
        return Mark.X;
    }

    private void ApplyDamageToPlayer(Mark target, int damage)
    {
        if (target == Mark.Empty) throw new ArgumentException("Mark равен Empty.", nameof(target));

        PlayerMatchState conditionPlayer = GetPlayerMatchState(target);
        int currentDamage = conditionPlayer.CalculateDamageWithDefence(damage);

        if (target == Mark.O) oHealth.TakeDamage(currentDamage);
        else if (target == Mark.X) xHealth.TakeDamage(currentDamage);

        healthUI?.Refresh(xHealth.CurrentHealth, oHealth.CurrentHealth);
    }

    private void HealPlayer(Mark target, int amount)
    {
        if (target == Mark.O) oHealth.Heal(amount);
        if (target == Mark.X) xHealth.Heal(amount);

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
        yield return new WaitForSeconds(3f);

        if (gameOver) yield break;
        boardState?.Clear();
        boardUI?.ResetBoard(boardState.Cells);

        diceUI.Hide();
        if (GameModeSettings.PlayWithBot && currentPlayer == botMark)
        {
            BlockButton(true);
            PauseCor = StartCoroutine(BotMoveDelay());
        }
        else BlockButton(false);
    }
}