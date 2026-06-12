public static class GameModeSettings
{
    public static bool PlayWithBot { get; private set; }
    public static BotDifficulty Difficulty = BotDifficulty.Normal;
    public static int BotWinStreak { get ; private set; }

    public static int BotMistakeChance
    {
        get
        {
            if (BotWinStreak == 2) return 20;
            if (BotWinStreak > 3) return 35;
            return 0;
        }
    }

    public static void SetPlayWithBot(bool value)
    {
        PlayWithBot = value;
    }

    public static void SetDifficulty(BotDifficulty _Difficulty)
    {
        Difficulty = _Difficulty;
    }

    public static void SetWinStreak(int value)
    {
        if (value < 0) return;
        if (value == 0) BotWinStreak = 0;
        BotWinStreak += value;
    }
}