using UnityEngine;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;

public class NetworkConnectionController : MonoBehaviour
{

    private void Start()
    {
        #if UNITY_SERVER
            StartLocalServer();
        #endif
    }
    public void StartLocalServer()
    {
        UnityTransport ut;
        if (!TryGetTransport(out ut)) return;

        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback += OnClientDisconnected;

        ut.SetConnectionData("127.0.0.1", 7777);

        if (NetworkManager.Singleton.StartServer())
            Debug.Log("Сервер запущен");
        else
        {
            Debug.LogError("Не удалось запустить сервер");
            NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
            NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnected;
        }
    }

    public void StartLocalClient()
    {
        UnityTransport ut;
        if (!TryGetTransport(out ut)) return;

        ut.SetConnectionData("127.0.0.1", 7777);

        NetworkManager.Singleton.OnClientConnectedCallback += OnClientConnected;

        if (NetworkManager.Singleton.StartClient())
            Debug.Log("Клиент запущен");
        else
        {
            Debug.LogError("Не удалось запустить клиент");
            NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
        }
    }

    private void OnClientConnected(ulong clientId)
    {
        Debug.Log($"Подключился клиент: {clientId}");
    }

    private void OnClientDisconnected(ulong clientId)
    {
        Debug.Log($"Отключился клиент: {clientId}");
    }

    public void StopNetwork()
    {
        if (NetworkManager.Singleton == null)
        {
            Debug.LogError("NetworkManager is null!");
            return;
        }

        if (!NetworkManager.Singleton.IsListening)
        {
            Debug.LogWarning("Сеть не запущена!");
            return;
        }

        NetworkManager.Singleton.OnClientConnectedCallback -= OnClientConnected;
        NetworkManager.Singleton.OnClientDisconnectCallback -= OnClientDisconnected;

        NetworkManager.Singleton.Shutdown();

        Debug.Log("Начата остановка сети!");
    }

    private bool TryGetTransport(out UnityTransport ut)
    {
        ut = null;

        if (NetworkManager.Singleton == null)
        {
            Debug.LogError("NetworkManager is null!");
            return false;
        }

        if (NetworkManager.Singleton.IsListening)
        {
            Debug.LogWarning("Сеть запущена!");
            return false;
        }

        ut = NetworkManager.Singleton.GetComponent<UnityTransport>();

        if (ut == null)
        {
            Debug.LogError("UnityTransport is null!");
            return false;
        }

        return true;
    }
}