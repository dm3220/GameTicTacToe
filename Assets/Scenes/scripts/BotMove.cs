public class BotMove
{
    private readonly CurrentMoveType currentMoveType;
    private readonly int index;
    public CurrentMoveType CurrentMoveType {  get { return currentMoveType; } }
    public int Index { get { return index; } }

    public BotMove(CurrentMoveType moveType, int index)
    {
        currentMoveType = moveType;
        this.index = index;
    }
}