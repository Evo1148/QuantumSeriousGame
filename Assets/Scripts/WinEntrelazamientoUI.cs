using TMPro;
using UnityEngine;

public class WinEntrelazamientoUI : MonoBehaviour
{
    [SerializeField] private TMP_Text infoText;

    void Start()
    {
        float time = PlayerPrefs.GetFloat("ENT_Time", -1f);
        int restarts = PlayerPrefs.GetInt("ENT_Restarts", -1);

        string edu = "📘 Entrelazamiento: al fijar el estado de un qubit, el del otro queda determinado por correlación.";

        if (infoText == null)
        {
            Debug.LogError("WinEntrelazamientoUI: infoText no asignado.");
            return;
        }

        infoText.text =
            $"⏱️ Tiempo: {(time < 0 ? "N/A" : time.ToString("0.00") + " s")}\n" +
            $"🔁 Reinicios: {(restarts < 0 ? "N/A" : restarts.ToString())}\n\n" +
            edu;
    }
}
