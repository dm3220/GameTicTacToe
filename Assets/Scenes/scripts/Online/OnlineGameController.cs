using System.Collections.Generic;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Netcode;
using UnityEngine;

public class OnlineGameController : NetworkBehaviour
{
    private NetworkVariable<bool> isMatchStarted = new NetworkVariable<bool> (false);
    private NetworkVariable<ulong> xClientId = new NetworkVariable<ulong>(ulong.MaxValue);
    private NetworkVariable<ulong> oClientId = new NetworkVariable<ulong>(ulong.MaxValue);

    private readonly Dictionary <ulong, Mark> playerMarks = new Dictionary<ulong, Mark>();
    public override void OnNetworkSpawn()
    {
        isMatchStarted.OnValueChanged += OnMatchStartedChanged;
    }

    public override void OnNetworkDespawn()
    {
        isMatchStarted.OnValueChanged -= OnMatchStartedChanged;
    }

    public void StartMatch()
    {
        if (!IsServer) return;
        if (isMatchStarted.Value) return;
        foreach (var clientId in NetworkManager.Singleton.ConnectedClientsIds)
        {
            if (clientId == NetworkManager.ServerClientId)
            {
                xClientId.Value = clientId;
                playerMarks.Add(clientId, Mark.X);
            }
            else
            {
                oClientId.Value = clientId;
                playerMarks.Add(clientId, Mark.O);
            }
        }
        isMatchStarted.Value = true;
        Debug.Log("Сервер запустил матч.");
        foreach (var client in playerMarks)
        {
            Debug.Log(client);
        }
    }

    public Mark GetLocalMark()
    {
        if (NetworkManager.LocalClientId == xClientId.Value) return Mark.X;
        else if (NetworkManager.LocalClientId == oClientId.Value) return Mark.O;
        else return Mark.Empty;
    }

    private void OnMatchStartedChanged(bool previousValue, bool newValue)
    {
        if (!newValue) return;
        Debug.Log($"LocalMark: {GetLocalMark()}");
    }
}
