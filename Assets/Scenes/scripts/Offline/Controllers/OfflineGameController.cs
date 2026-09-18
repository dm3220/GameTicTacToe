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

    [Header("UI")]
    [SerializeField] private OfflineBoardUI boardUIOne;
    [SerializeField] private OfflineBoardUI boardUITwo;
    [SerializeField] private OfflineGameResultUI resultUI;
    [SerializeField] private TurnIndicatorUI indicatorUI;

    [Header("Health and setting for healths")]
    [SerializeField] private HealthUI healthUI;
    [SerializeField] private PlayerHealth xHealth;
    [SerializeField] private PlayerHealth oHealth;

    [Header("Data")]
    [SerializeField] private List<StructureData> structureDataOne;
    [SerializeField] private List<StructureData> structureDataTwo;

    private StructureMatcher matcher;
    private PlayerMatchState playerMatchStateOne;
    private PlayerMatchState playerMatchStateTwo;
    private Mark currentPlayer = Mark.X;
    private Mark playerMark;
    private Mark botMark;
    private bool gameOver = false; 
    private SimpleBotAI bot;
    private Coroutine PauseCor;
    private CurrentMoveType currentMoveType;
    
    private void Start()
    {
        bot = new SimpleBotAI();
        playerMatchStateOne = new PlayerMatchState(Mark.X, new BoardState(3), structureDataOne);
        playerMatchStateTwo = new PlayerMatchState(Mark.O, new BoardState(3), structureDataTwo);
        playerMatchStateOne.ChangeStructure(structureDataOne[0]);
        playerMatchStateTwo.ChangeStructure(structureDataTwo[0]);
        playerMatchStateOne.PlayerBoardState.SetCellType(0, CellType.Power);
        playerMatchStateTwo.PlayerBoardState.SetCellType(0, CellType.Power);
        matcher = new StructureMatcher();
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
        currentMoveType = CurrentMoveType.Build;
        Debug.Log(playerMatchStateOne.PlayerBoardState.GetCellType(0));
        Debug.Log(playerMatchStateTwo.PlayerBoardState.GetCellType(0));
        RefreshBoard();
    }

    public void SetBlock()
    {
        if (gameOver) return;
        PlayerMatchState runTimePlayer = GetPlayerMatchState(currentPlayer);
        if (!runTimePlayer.CanInterfere) return;
        currentMoveType = CurrentMoveType.Block;
        RefreshBoard();
    }

    public void SetRemove()
    {
        if (gameOver) return;
        PlayerMatchState runTimePlayer = GetPlayerMatchState(currentPlayer);
        if (!runTimePlayer.CanInterfere) return;
        currentMoveType = CurrentMoveType.Remove;
        RefreshBoard();
    }

    private void AddProgressForStructure(StructureData structureData, PlayerMatchState playerMatchState)
    {
        if (structureData == null) throw new ArgumentNullException(nameof(structureData), "structureData null.");
        if (playerMatchState == null) throw new ArgumentNullException(nameof(playerMatchState), "playerMatchState null.");
        switch (structureData.StructureType)
        {
            case StructureType.Basic:
                playerMatchState.AddProgress(1);
                break;
            case StructureType.Special:
                playerMatchState.AddProgress(2);
                break;
        }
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

    private int CalculateEndValueEffect(BoardState boardState, StructureData structureData, IReadOnlyList <int> indexFindStructure)
    {
        if (boardState == null) throw new ArgumentNullException(nameof(boardState), "Значение boardState null");
        if (structureData == null) throw new ArgumentNullException(nameof(structureData), "Значение structureData null");
        if (indexFindStructure == null) throw new ArgumentNullException(nameof(indexFindStructure), "Значение indexFindStructure null");
        int value = structureData.EffectValue;
        foreach (int i in indexFindStructure)
        {
            if (boardState.GetCellType(i) == CellType.Power && !boardState.IsCellBlocked(i))
            {
                value = value + value * 1 / 2;
                break;
            }
        }
        return value;
    }

    private void ApplyEffectStructure(StructureData structureData, Mark mark, int value)//применение эффекта структуры(урона и тд)
    {
        if (structureData == null) throw new ArgumentNullException(nameof(structureData), "Значение null у данных структуры.");
        switch(structureData.EffectStructure)
        {
            case EffectStructure.Damage:
                Mark enemy = GetDefender(mark);
                ApplyDamageToPlayer(enemy, value);
                break;
            case EffectStructure.Heal:
                HealPlayer(mark, value);
                break;
            case EffectStructure.Defence:
                PlayerMatchState player = GetPlayerMatchState(mark);
                player.SetDefence(value);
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

        if (currentMoveType == CurrentMoveType.Build)
        {
            currentBoardUI.SetButtonsBlocked(false, currentBoardState.Cells);
            enemyBoardUI.SetButtonsBlocked(true, enemyBoardState.Cells);
        }
        else if (currentMoveType == CurrentMoveType.Block)
        {
            currentBoardUI.SetButtonsBlocked(true, currentBoardState.Cells);
            enemyBoardUI.SetButtonsBlocked(false, enemyBoardState.Cells);
        }
        else if (currentMoveType == CurrentMoveType.Remove)
        {
            currentBoardUI.SetButtonsBlocked(true, currentBoardState.Cells);
            enemyBoardUI.SetButtonsRemoved(enemyBoardState.Cells);
        }

        currentBoardUI.RefreshBlockedCells(currentBoardState);
        enemyBoardUI.RefreshBlockedCells(enemyBoardState);
    }

    private void UpdateTurn()//смена хода игроков
    {
        GetBoardStateForMark(currentPlayer).ReduceTimeToBlock();

        if (currentPlayer == Mark.X) currentPlayer = Mark.O;
        else currentPlayer = Mark.X;

        indicatorUI.ShowTurn(currentPlayer);
        RefreshBoard();

        if (!gameOver && currentPlayer == botMark && GameModeSettings.PlayWithBot)
        {
            BlockButton(true);
            PauseCor = StartCoroutine(BotMoveDelay());
        }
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

    private void ProcessBlockEnemy(int index, Mark player)//процесс блокировки клетки
    {
        Mark enemy = GetDefender(player);
        BoardState boardStateEnemy = GetBoardStateForMark(enemy);
        PlayerMatchState runTimePlayer = GetPlayerMatchState(player);

        if (!runTimePlayer.CanInterfere) return;
        if (!boardStateEnemy.IsCellEmpty(index)) return;
        if (boardStateEnemy.IsCellBlocked(index)) return;

        boardStateEnemy.SetCellBlock(index, 2);
        runTimePlayer.ResetProgress();
        currentMoveType = CurrentMoveType.Build;

        UpdateTurn();
    }

    private void ProcessRemoveEnemy(int index, Mark player)//процесс удаления знака
    {
        Mark enemy = GetDefender(player);
        BoardState boardStateEnemy = GetBoardStateForMark(enemy);
        OfflineBoardUI offlineBoardUIEnemy = GetBoardUIForMark(enemy);
        PlayerMatchState runTimePlayer = GetPlayerMatchState(player);

        if (!runTimePlayer.CanInterfere) return;
        if (boardStateEnemy.IsCellEmpty(index)) return;

        boardStateEnemy.ClearCell(index);
        runTimePlayer.ResetProgress();
        currentMoveType = CurrentMoveType.Build;

        offlineBoardUIEnemy.RefreshUIEmptyCells(boardStateEnemy.Cells);
    }

    private void ProcessingActiveStructure(Mark player, ResultObject result)
    {
        BoardState currentBoardState = GetBoardStateForMark(player);
        OfflineBoardUI currentBoardUI = GetBoardUIForMark(player);
        PlayerMatchState runTimePlayer = GetPlayerMatchState(player);
        if (runTimePlayer == null) return;
        StructureData currentStructure = runTimePlayer.CurrentStructure;

        if (result.Coincidence)// применяем эффект для структуры и удаляем найденную структуру
        {
            int resultValue = CalculateEndValueEffect(currentBoardState, currentStructure, result.IndexFindStructure);
            ApplyEffectStructure(currentStructure, player, resultValue);
            runTimePlayer.SetLastActivatedStructure(currentStructure);
            AddProgressForStructure(currentStructure, runTimePlayer);
            foreach (var indexFind in result.IndexFindStructure)
            {
                currentBoardState.ClearCell(indexFind);
            }
            currentBoardUI.RefreshUIEmptyCells(currentBoardState.Cells);
            IsEndMatchAfterEffect(player);//проверка на то если хп врага меньше 0 то заканчиваем матч
        }
    }

    public void OnCellClicked(int index)//что будет происходить при нажатии на одну клетку поля
    {
        if (gameOver) return;
        if (currentMoveType == CurrentMoveType.Block)
        {
            ProcessBlockEnemy(index, currentPlayer);
            return;
        }
        if (currentMoveType == CurrentMoveType.Remove)
        {
            ProcessRemoveEnemy(index, currentPlayer);
            return;
        }

        BoardState currentBoardState = GetBoardStateForMark(currentPlayer);
        OfflineBoardUI currentBoardUI = GetBoardUIForMark(currentPlayer);
        PlayerMatchState runTimePlayer = GetPlayerMatchState(currentPlayer);
        StructureData currentStructure = runTimePlayer.CurrentStructure;

        if (!currentBoardState.IsCellEmpty(index)) return;
        if (GameModeSettings.PlayWithBot && currentPlayer == botMark) return;
        if (currentStructure == runTimePlayer.LastActivatedStructure) return;
        if (currentBoardState.IsCellBlocked(index)) return;

        currentBoardState.SetCell(index, currentPlayer);
        buttonAnimator?.AnimateClick(currentBoardUI.CellButtons[index]);
        currentBoardUI?.ShowMark(index, currentPlayer);
        cellAnimator?.AnimateAppear(currentBoardUI.GetCellTransform(index));
        currentBoardUI.CellButtons[index].interactable = false;
        ResultObject result = matcher.SearchStructure(currentBoardState, currentStructure, currentPlayer);
        ProcessingActiveStructure(currentPlayer, result);

        if (gameOver) return;
        Debug.Log($"{currentPlayer}: {runTimePlayer.CurrentProgress}");

        UpdateTurn();//смена игроков
        audioManager.PlayPlaceMark();
    }

    private void BotTurn()
    {
        if (gameOver) return;

        PlayerMatchState botMatchState = GetPlayerMatchState(botMark);
        StructureData botStructureData = botMatchState.CurrentStructure;
        BoardState boardstateBot = GetBoardStateForMark(botMark);
        OfflineBoardUI offlineboardUIBot = GetBoardUIForMark(botMark);
        BotMove move = GetBotMove(botStructureData, boardstateBot, botMatchState);

        if (move.Index == -1) return;
        if (move.CurrentMoveType == CurrentMoveType.Remove)
        {
            ProcessRemoveEnemy(move.Index, botMark);
            BotMove newMove = GetBotMove(botStructureData, boardstateBot, botMatchState);
            if (newMove.Index == -1) return;
            BuildBot(botMatchState, botStructureData, boardstateBot, offlineboardUIBot, newMove);
            return;
        }
        if (!boardstateBot.IsCellEmpty(move.Index)) return;

        BuildBot(botMatchState, botStructureData, boardstateBot, offlineboardUIBot, move);

        if (!gameOver) BlockButton(false);
    }

    private BotMove GetBotMove(StructureData botStructureData, BoardState boardstateBot, PlayerMatchState botMatchState)
    {
        return bot.GetMove(GameModeSettings.Difficulty, botMark, playerMark, botStructureData, boardstateBot, GetBoardStateForMark(playerMark), botMatchState);
    }

    private void BuildBot(PlayerMatchState botMatchState, StructureData botStructureData, BoardState boardstateBot, OfflineBoardUI offlineboardUIBot, BotMove move)
    {
        boardstateBot.SetCell(move.Index, botMark);
        offlineboardUIBot.ShowMark(move.Index, botMark);
        cellAnimator?.AnimateAppear(offlineboardUIBot.GetCellTransform(move.Index));
        offlineboardUIBot.CellButtons[move.Index].interactable = false;
        ResultObject result = matcher.SearchStructure(boardstateBot, botStructureData, botMark);
        ProcessingActiveStructure(botMark, result);

        if (gameOver) return;
        if (result.Coincidence) bot.GetNextStructure(botMatchState);

        Debug.Log(botMatchState.CurrentStructure);
        Debug.Log(botMatchState.LastActivatedStructure);
        audioManager?.PlayPlaceMark();
        UpdateTurn();
    }

    private void BlockButton(bool blocked)//блокировка кнопок
    {
        GetBoardUIForMark(currentPlayer)?.SetButtonsBlocked(blocked, GetBoardStateForMark(currentPlayer).Cells);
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
        currentMoveType = CurrentMoveType.Build;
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
        xHealth.ResetHealth();
        oHealth.ResetHealth();
        healthUI.Refresh(xHealth.CurrentHealth, oHealth.CurrentHealth);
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

    private IEnumerator BotMoveDelay()
    {
        yield return new WaitForSeconds(1f);
        BotTurn();
        PauseCor = null;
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
}