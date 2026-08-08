public enum PlayMode
{
    Local,
    Online
}

public static class GameSession
{
    public static string SelectedMinigameScene = ""; // "Superposicion", "Entrelazamiento", "Medicion"
    public static int PlayerCount = 1;               // 1..4
    public static PlayMode Mode = PlayMode.Local;    // Local / Online
}
