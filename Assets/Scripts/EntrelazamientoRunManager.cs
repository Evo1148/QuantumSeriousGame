using UnityEngine;

public class EntrelazamientoRunManager : MonoBehaviour
{
    void Start()
    {
        // Solo inicializamos si NO existe un run activo
        if (!PlayerPrefs.HasKey("ENT_RunActive") || PlayerPrefs.GetInt("ENT_RunActive", 0) == 0)
        {
            PlayerPrefs.SetInt("ENT_RunActive", 1);
            PlayerPrefs.SetFloat("ENT_StartTime", Time.time);
            PlayerPrefs.SetInt("ENT_Restarts", 0);
            PlayerPrefs.Save();
        }
    }
}
