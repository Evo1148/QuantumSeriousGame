public static class SuperposicionStats
{
    public static float StartTime = 0f;
    public static float FinishTime = 0f;
    public static int CollapseCount = 0;

    public static void ResetRun()
    {
        StartTime = UnityEngine.Time.time;
        FinishTime = 0f;
        CollapseCount = 0;
    }

    public static float GetElapsed()
    {
        if (FinishTime <= 0f) return UnityEngine.Time.time - StartTime;
        return FinishTime - StartTime;
    }
}
