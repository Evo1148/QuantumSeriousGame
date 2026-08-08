public static class EntrelazamientoStats
{
    public static float StartTime = 0f;
    public static float FinishTime = 0f;
    public static int RestartCount = 0;

    public static void ResetRun()
    {
        StartTime = UnityEngine.Time.time;
        FinishTime = 0f;
        RestartCount = 0;
    }

    public static float Elapsed()
    {
        if (FinishTime <= 0f) return UnityEngine.Time.time - StartTime;
        return FinishTime - StartTime;
    }
}
