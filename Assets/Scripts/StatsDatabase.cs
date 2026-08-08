using System;
using System.IO;
using UnityEngine;

[Serializable]
public class MiniGameStats
{
    public bool completed;
    public float bestTime = -1f;
    public int bestMetric = -1;   // menor = mejor
    public int totalWins = 0;
}

[Serializable]
public class GameStatsDB
{
    public MiniGameStats superposicion = new MiniGameStats();
    public MiniGameStats entrelazamiento = new MiniGameStats();
    public MiniGameStats medicion = new MiniGameStats();
}

public static class StatsDatabase
{
    private static GameStatsDB _db;
    private static string FilePath => Path.Combine(Application.persistentDataPath, "stats.json");

    public static GameStatsDB DB
    {
        get
        {
            if (_db == null) Load();
            return _db;
        }
    }

    public static void Load()
    {
        if (File.Exists(FilePath))
        {
            var json = File.ReadAllText(FilePath);
            _db = JsonUtility.FromJson<GameStatsDB>(json);
        }
        else
        {
            _db = new GameStatsDB();
            Save();
        }
    }

    public static void Save()
    {
        var json = JsonUtility.ToJson(DB, true);
        File.WriteAllText(FilePath, json);
    }

    public static MiniGameStats Get(string id)
    {
        switch (id)
        {
            case "SP": return DB.superposicion;
            case "ENT": return DB.entrelazamiento;
            case "MED": return DB.medicion;
            default: throw new Exception("MinigameId no válido: " + id);
        }
    }

    public static void RegisterWin(string id, float time, int metric)
    {
        var s = Get(id);

        s.completed = true;
        s.totalWins++;

        if (s.bestTime < 0f || time < s.bestTime) s.bestTime = time;
        if (s.bestMetric < 0 || metric < s.bestMetric) s.bestMetric = metric;

        Save();
    }

    public static void ResetAll()
    {
        _db = new GameStatsDB();
        Save();
    }
}
