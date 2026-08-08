using UnityEngine;
using UnityEngine.SceneManagement;

public class ExitZoneTriggerSuperposicion : MonoBehaviour
{
    [SerializeField] private string winSceneName = "WinSuperposicion";
    private bool finished = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (finished) return;
        if (!other.CompareTag("Player")) return;

        finished = true;

        SuperposicionStats.FinishTime = Time.time;

        float elapsed = SuperposicionStats.GetElapsed();
        int collapses = SuperposicionStats.CollapseCount;

        // Run actual (WinScene)
        PlayerPrefs.SetFloat("SP_Time", elapsed);
        PlayerPrefs.SetInt("SP_Collapses", collapses);
        PlayerPrefs.Save();

        // BD (progreso / mejores marcas)
        StatsDatabase.RegisterWin("SP", elapsed, collapses);

        SceneManager.LoadScene(winSceneName);
    }
}
