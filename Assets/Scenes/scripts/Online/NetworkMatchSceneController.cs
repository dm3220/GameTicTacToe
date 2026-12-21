using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;

public class NetworkMatchSceneController : MonoBehaviour
{
    [SerializeField] private string gameSceneName;
    private bool isGameSceneLoadStarted;
    private const int requiredPlayerCount = 2;

    private void Start()
    {
        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
        NetworkManager.Singleton.OnServerStarted += HandleServerStarted;
    }

    private void OnDestroy()
    {
        if (NetworkManager.Singleton == null) return;
        NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
        NetworkManager.Singleton.OnServerStarted -= HandleServerStarted;
        NetworkManager.Singleton.SceneManager.OnLoadEventCompleted -= OnGameSceneLoadCompleted;
    }
    public int GetConnectedPlayerCount(NetworkManager networkManager)//считаем кол-во подключенных игроков исключая сервер
    {
        int count = 0;
        foreach (var connectedClients in networkManager.ConnectedClients)
        {
            if (NetworkManager.ServerClientId == connectedClients.Key) continue;
            count++;
        }
        return count;
    }

    private void OnClientConnected(ulong clienId)
    {
        if (!NetworkManager.Singleton.IsServer) return;
        TryLoadGameScene();
    }

    private void TryLoadGameScene()//пробуем загрузить сцену онлайна
    {
        if (GetConnectedPlayerCount(NetworkManager.Singleton) != requiredPlayerCount) return;
        if (isGameSceneLoadStarted) return;
        var loadScene = NetworkManager.Singleton.SceneManager.LoadScene(gameSceneName, LoadSceneMode.Single);
        if (loadScene == SceneEventProgressStatus.Started) isGameSceneLoadStarted = true;
        else isGameSceneLoadStarted = false;
    }

    private void OnGameSceneLoadCompleted(string sceneName, LoadSceneMode loadSceneMode, List<ulong> clientsCompleted,
    List<ulong> clientsTimedOut)
    {
        if (!NetworkManager.Singleton.IsServer) return;
        if (sceneName != gameSceneName) return;
        if (clientsTimedOut.Count > 0) return;
        int count = 0;
        foreach (var client in clientsCompleted)
        {
            if (NetworkManager.ServerClientId == client) continue;
            count++;
        }
        if (count != requiredPlayerCount) return;
        Debug.Log("Оба игрока загрузили сцену. Матч готов к запуску.");
        var onlineGC = FindFirstObjectByType<OnlineGameController>();
        if (onlineGC == null) return;
        if (!onlineGC.IsSpawned) return;
        onlineGC.StartMatch();
    }
    private void HandleServerStarted()
    {
        NetworkManager.Singleton.SceneManager.OnLoadEventCompleted += OnGameSceneLoadCompleted;
    }
}