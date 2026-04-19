using Mirror;
using System.Collections.Generic;
using UnityEngine;

public class MyNetworkManager : NetworkManager
{
    private class LobbyPlayerData
    {
        public NetworkConnectionToClient conn;
        public string playerName;
        public bool isHost;
    }
    public GameObject networkPlayerPrefab;
    public string gameSceneName = "OnlineGame";
    private List<LobbyPlayerData> cachedPlayers = new List<LobbyPlayerData>();

    [Server]
    public void CacheLobbyPlayers()
    {
        cachedPlayers.Clear();

        LobbyPlayer[] players = FindObjectsOfType<LobbyPlayer>();

        foreach (LobbyPlayer player in players)
        {
            LobbyPlayerData data = new LobbyPlayerData();
            data.conn = player.connectionToClient;
            data.playerName = player.PlayerName;
            data.isHost = player.IsHost;

            cachedPlayers.Add(data);
        }
    }

    public override void OnServerSceneChanged(string sceneName)
    {
        if (sceneName != gameSceneName) return;

        foreach (LobbyPlayerData data in cachedPlayers)
        {
            if (data.conn == null) continue;

            GameObject newPlayerObject = Instantiate(networkPlayerPrefab);
            NetworkPlayer newPlayer = newPlayerObject.GetComponent<NetworkPlayer>();

            newPlayer.SetupFromLobby(data.playerName, data.isHost);

            NetworkServer.ReplacePlayerForConnection(
                data.conn,
                newPlayerObject,
                ReplacePlayerOptions.KeepAuthority
            );
        }
        cachedPlayers.Clear();
    }
}