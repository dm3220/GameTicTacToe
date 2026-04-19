using Mirror;
using UnityEngine;

public class LobbyPlayer : NetworkBehaviour
{
    [SyncVar(hook = nameof(OnNameChanged))]
    private string playerName;
    public string PlayerName => playerName;
    [SyncVar(hook = nameof(OnReadyChanged))]
    private bool isReady;
    [SyncVar]
    private bool isHost;
    public bool IsHost => isHost;
    public bool IsReady => isReady;

    public override void OnStartServer()
    {
        LobbyPlayer[] players = FindObjectsOfType<LobbyPlayer>();

        if (players.Length == 1) SetHost(true);
        else SetHost(false);
    }

    private void OnNameChanged(string oldValue, string newValue)
    {
        LobbyUI lobbyUI = FindObjectOfType<LobbyUI>();
        if (lobbyUI == null) return;

        lobbyUI.RefreshLobby();
    }

    private void OnReadyChanged(bool oldValue, bool newValue)
    {
        LobbyUI lobbyUI = FindObjectOfType<LobbyUI>();
        if (lobbyUI == null) return;

        lobbyUI.RefreshLobby();
    }

    public override void OnStartLocalPlayer()
    {
        string nickname = PlayerPrefs.GetString("PlayerNickName", "guest");
        CmdSetName(nickname);

        LobbyUI lobbyUI = FindObjectOfType<LobbyUI>();
        if (lobbyUI == null) return;

        lobbyUI.RefreshLobby();
    }

    public void StartGame()
    {
        LobbyUI lobbyUI = FindObjectOfType<LobbyUI>();
        if (lobbyUI == null) return;

        CmdStartGame();
    }

    [Server]
    public void SetHost(bool value)
    {
        isHost = value;
    }

    [Command]
    private void CmdSetName(string newName)
    {
        playerName = newName;
    }

    [Command]
    private void CmdToggleReady()
    {
        isReady = !isReady;
    }

    [Command]
    private void CmdStartGame()
    {
        LobbyPlayer[] players = FindObjectsOfType<LobbyPlayer>();

        if (!isHost) return;

        if (players.Length != 2) return;
        if (!players[0].IsReady || !players[1].IsReady) return;

        MyNetworkManager manager = NetworkManager.singleton as MyNetworkManager;
        if (manager == null) return;

        manager.CacheLobbyPlayers();

        NetworkManager.singleton.ServerChangeScene("OnlineGame");
    }

    public void ToggleReady()
    {
        if (!isLocalPlayer) return;
        CmdToggleReady();
    }
}
