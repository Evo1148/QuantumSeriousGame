using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitZoneTriggerMedicion : MonoBehaviour
{
    [SerializeField] private string winSceneName = "WinMedicion";
    private bool finished = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (finished) return;
        if (!other.CompareTag("Player")) return;

        finished = true;

        float elapsed = MedicionStats.Elapsed();
        int measurements = MedicionStats.Measurements;

        // Run actual (WinScene)
        PlayerPrefs.SetFloat("MED_Time", elapsed);
        PlayerPrefs.SetInt("MED_Measurements", measurements);
        PlayerPrefs.Save();

        // BD (progreso / mejores marcas)
        StatsDatabase.RegisterWin("MED", elapsed, measurements);

        SceneManager.LoadScene(winSceneName);
    }
}
