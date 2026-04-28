public static class GameModeSettings
{
    public static bool PlayWithBot { get; private set; }

    public static void SetPlayWithBot(bool value)
    {
        PlayWithBot = value;
    }
}