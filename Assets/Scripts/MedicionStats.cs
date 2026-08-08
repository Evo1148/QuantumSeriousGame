using UnityEngine;

public static class MedicionStats
{
    public static float StartTime;
    public static int Measurements;

    public static void ResetRun()
    {
        StartTime = Time.time;
        Measurements = 0;
    }

    public static float Elapsed() => Time.time - StartTime;
}
