using Unity.Netcode;

public struct MatchStartData : INetworkSerializable
{
    public bool IsMatchStarted;
    public ulong XClienId;
    public ulong OClienId;

    public void NetworkSerialize<T>(BufferSerializer<T> serializer)
    where T : IReaderWriter
    {

    }
}