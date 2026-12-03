using Unity.Services.Authentication;
using UnityEngine;
using Unity.Services.Multiplayer;
using System;
using Unity.Netcode;
using System.Threading;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class MatchmakingController : MonoBehaviour
{
    private ISession currentSession;
    private bool isMatchmaking;
    private bool isMatchStarting;
    private bool isLeavingSession;
    private CancellationTokenSource matchmakingCts;
    private static MatchmakingController instance;
    [SerializeField] private string gameSceneName;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        DontDestroyOnLoad(gameObject);
        instance = this;
    }

    public async void StartMatchmaking()
    {
        if (isMatchmaking) 
        {
            Debug.Log("Поиск уже начат!");
            return;
        }
        if (!AuthenticationService.Instance.IsSignedIn)
        {
            Debug.Log("Игрок не авторизован!");
            return;
        }
        else Debug.Log("Начинаем поиск соперника");

        var sessionOptions = new SessionOptions
        {
            MaxPlayers = 2
        }.WithRelayNetwork();
        var quickJoinOptions = new QuickJoinOptions
        {
            Timeout = TimeSpan.FromSeconds(5),
            CreateSession = true
        };

        isMatchmaking = true;
        matchmakingCts = new CancellationTokenSource();

        try
        {
            currentSession = await MultiplayerService.Instance.MatchmakeSessionAsync(
                quickJoinOptions,
                sessionOptions,
                matchmakingCts.Token
            );
            Debug.Log($"{currentSession.Id}");
            if (NetworkManager.Singleton == null) throw new Exception("NetworkManager is null.");
            if (NetworkManager.Singleton.IsHost) NetworkManager.Singleton.OnClientConnectedCallback += OnPlayerJoined;
            if (currentSession.IsHost) Debug.Log("Я Host сессии.");
            else Debug.Log("Я Client сессии.");
            currentSession.PlayerJoined += OnPlayerJoined;
            CheckMatchReady();
            Debug.Log($"Игроков в сессии: {currentSession.PlayerCount}/{currentSession.MaxPlayers}");
            Debug.Log($"Состояние сети: {currentSession.Network.State}");
        }
        catch (OperationCanceledException)
        {
            Debug.Log("Поиск отменен пользователем.");
            isMatchmaking = false;
        }
        catch (Exception ex)
        {
            Debug.LogError(ex);
            isMatchmaking = false;
        }
        finally
        {
            matchmakingCts?.Dispose();
            matchmakingCts = null;
        }
    }

    private void OnPlayerJoined(string playerId)
    {
        Debug.Log($"Присоединился игрок: {playerId}");
    }

    private void OnPlayerJoined(ulong playerId)
    {
        if (NetworkManager.Singleton == null) return;
        CheckMatchReady();
        Debug.Log($"Присоединился игрок: {playerId}");
        Debug.Log($"Количество подключённых клиентов: {NetworkManager.Singleton.ConnectedClientsIds.Count}");
    }
    public async void CancelMatchmaking()
    {
        if (isLeavingSession) return;
        if (currentSession == null && isMatchmaking)
        {
            matchmakingCts?.Cancel();
            return;
        }
        if (currentSession == null) return;

        isLeavingSession = true;
        try
        {
            NetworkManager networkManager = NetworkManager.Singleton;
            ISession session = currentSession;
            await session.LeaveAsync();
            if (networkManager != null) networkManager.OnClientConnectedCallback -= OnPlayerJoined;
            session.PlayerJoined -= OnPlayerJoined;
            Debug.Log("Успешно вышли из сессии");
            currentSession = null;
            isMatchmaking = false;
            isMatchStarting = false;
        }
        catch ( Exception ex )
        {
            Debug.LogError(ex);
        }
        finally
        {
            isLeavingSession = false;
        }
    }

    private void CheckMatchReady()
    {
        if (NetworkManager.Singleton == null) return;
        if (currentSession == null) return;
        if (isLeavingSession) return;
        if (!NetworkManager.Singleton.IsHost) return;
        if (NetworkManager.Singleton.ConnectedClientsIds.Count != currentSession.MaxPlayers) return;
        if (isMatchStarting) return;
        isMatchStarting = true;
        NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += OnGameSceneLoaded;
        var result = NetworkManager.Singleton.SceneManager.LoadScene(gameSceneName, LoadSceneMode.Single);
        if (SceneEventProgressStatus.Started != result)
        {
            NetworkManager.Singleton.SceneManager.OnLoadEventCompleted -= OnGameSceneLoaded;
            isMatchStarting = false;
            return;
        }
        Debug.Log($"Статус запуска загрузки сцены: {result}");
        Debug.Log("Оба игрока подключены. Можно начинать матч.");
    }

    private void OnGameSceneLoaded(string sceneName, LoadSceneMode loadSceneMode, 
        List<ulong> clientsCompleted, List<ulong> clientsTimedOut)
    {
        if (sceneName != gameSceneName) return;
        NetworkManager.Singleton.SceneManager.OnLoadEventCompleted -= OnGameSceneLoaded;
        if (currentSession == null) return;
        if (clientsTimedOut.Count > 0) return;
        if (clientsCompleted.Count != currentSession.MaxPlayers) return;
        OnlineGameController gameController = FindFirstObjectByType<OnlineGameController>();
        if (gameController == null) Debug.LogError("Контроллер онлайн игры не найден.");
        if (!gameController.IsSpawned) Debug.LogError("Контроллер онлайн игры не зарегестрирован в сети.");
        gameController.StartMatch();
        Debug.Log("Оба игрока загрузили сцену. Матч готов к запуску.");
    }
}
