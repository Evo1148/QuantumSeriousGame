using UnityEngine;

public class SuperposicionRunManager : MonoBehaviour
{
    void Awake()
    {
        // Reset SIEMPRE que se cargue la escena
        SuperposicionStats.ResetRun();
        Time.timeScale = 1f; // por si vienes de una WinScene que pausaba
        Debug.Log("Superposicion: ResetRun()");
    }
}
