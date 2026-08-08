using TMPro;
using UnityEngine;

public class WinSuperposicionUI : MonoBehaviour
{
    [SerializeField] private TMP_Text infoText;

    void Start()
    {
        float time = PlayerPrefs.GetFloat("SP_Time", 0f);
        int collapses = PlayerPrefs.GetInt("SP_Collapses", 0);

        string edu = "📘 Medición cuántica: al medir, la superposición colapsa a un único resultado.";

        if (infoText != null)
        {
            infoText.text =
                $"⏱️ Tiempo: {time:0.00} s\n" +
                $"💥 Colapsos: {collapses}\n\n" +
                $"{edu}";
        }
    }
}
