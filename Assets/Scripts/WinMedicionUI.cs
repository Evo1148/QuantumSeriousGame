using TMPro;
using UnityEngine;

public class WinMedicionUI : MonoBehaviour
{
    [SerializeField] private TMP_Text infoText;

    void Start()
    {
        float time = PlayerPrefs.GetFloat("MED_Time", -1f);
        int measurements = PlayerPrefs.GetInt("MED_Measurements", -1);

        string edu = "📘 Medición: al medir un qubit en superposición, el estado colapsa a 0 o 1.";

        if (infoText == null)
        {
            Debug.LogError("WinMedicionUI: infoText no asignado.");
            return;
        }

        infoText.text =
            $"⏱️ Tiempo: {(time < 0 ? "N/A" : time.ToString("0.00") + " s")}\n" +
            $"🧪 Mediciones: {(measurements < 0 ? "N/A" : measurements.ToString())}\n\n" +
            edu;
    }
}
