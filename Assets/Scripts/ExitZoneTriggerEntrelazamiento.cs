using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitZoneTriggerEntrelazamiento : MonoBehaviour
{
    [SerializeField] private string winSceneName = "WinEntrelazamiento";
    private bool finished = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (finished) return;
        if (!other.CompareTag("Player")) return;

        finished = true;

        float start = PlayerPrefs.GetFloat("ENT_StartTime", Time.time);
        float elapsed = Time.time - start;

        // Run actual (WinScene)
        PlayerPrefs.SetFloat("ENT_Time", elapsed);

        // Cerramos el run
        PlayerPrefs.SetInt("ENT_RunActive", 0);
        PlayerPrefs.Save();

        // BD (progreso / mejores marcas)
        int restarts = PlayerPrefs.GetInt("ENT_Restarts", 0);
        StatsDatabase.RegisterWin("ENT", elapsed, restarts);

        SceneManager.LoadScene(winSceneName);
    }
}
