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
    }

    private void OnDestroy()
    {
        NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
    }
    public int GetConnectedPlayerCount(NetworkManager networkManager)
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

    private void TryLoadGameScene()
    {
        if (GetConnectedPlayerCount(NetworkManager.Singleton) != requiredPlayerCount) return;
        if (isGameSceneLoadStarted) return;
        var loadScene = NetworkManager.Singleton.SceneManager.LoadScene(gameSceneName, LoadSceneMode.Single);
        if (loadScene == SceneEventProgressStatus.Started) isGameSceneLoadStarted = true;
        else isGameSceneLoadStarted = false;
    }
}