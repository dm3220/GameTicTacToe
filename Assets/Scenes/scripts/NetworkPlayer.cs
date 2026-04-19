using Mirror;

public class NetworkPlayer : NetworkBehaviour
{
    private NetworkGameManager gameManager;
    [SyncVar(hook = nameof(OnMarkChange))]
    private Mark playerMark;
    public Mark PlayerMark => playerMark;
    [SyncVar] private string playerName;
    [SyncVar] private bool isHost;

    public string PlayerName => playerName;
    public bool IsHost => isHost;

    public override void OnStartServer()
    {
        gameManager = FindObjectOfType<NetworkGameManager>();
        gameManager.AddPlayer(this);
    }

    public override void OnStopServer()
    {
        gameManager.RemovePlayer(this);
    }

    public override void OnStartLocalPlayer()
    {
        BoardUI board = FindObjectOfType<BoardUI>();
        if (board == null) return;
        board.SetLocalPlayer(this);
    }

    private void OnMarkChange(Mark oldValue, Mark newValue)
    {
        BoardUI board = FindObjectOfType<BoardUI>();
        if (board == null) return;

        board.BlockCell();
    }

    public void SetMark(Mark mark)
    {
        if (!isServer) return;
        playerMark = mark;
    }

    public void RequestMove(int index)
    {
        if (isLocalPlayer == false) return;
        CmdRequestMove(index);
    }
    [Command]
    private void CmdRequestMove(int index)
    {
        if (gameManager == null) return;
        gameManager.TryMakeMove(this, index);
    }

    [Server]
    public void SetupFromLobby(string newName, bool newIsHost)
    {
        playerName = newName;
        isHost = newIsHost;
    }
}
