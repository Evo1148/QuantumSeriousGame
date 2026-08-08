using TMPro;
using UnityEngine;

public class StatsPopupUI : MonoBehaviour
{
    [SerializeField] private GameObject popupRoot; // el panel StatsPopup (este mismo o su root)
    [SerializeField] private TMP_Text bodyText;

    private void Awake()
    {
        if (popupRoot != null) popupRoot.SetActive(false);
    }

    public void Open()
    {
        RefreshText();
        popupRoot.SetActive(true);
    }

    public void Close()
    {
        popupRoot.SetActive(false);
    }

    public void Toggle()
    {
        if (popupRoot.activeSelf) Close();
        else Open();
    }

    public void ResetStats()
    {
        StatsDatabase.ResetAll();
        RefreshText();
    }

    private void RefreshText()
    {
        var sp = StatsDatabase.Get("SP");
        var ent = StatsDatabase.Get("ENT");
        var med = StatsDatabase.Get("MED");

        bodyText.text =
            FormatBlock("Superposición", sp, "Colapsos") + "\n\n" +
            FormatBlock("Entrelazamiento", ent, "Reinicios") + "\n\n" +
            FormatBlock("Medición", med, "Mediciones");
    }

    private string FormatBlock(string title, MiniGameStats s, string metricName)
    {
        string completed = s.completed ? "✔ Completado" : "✘ No completado";
        string bestTime = s.bestTime < 0 ? "-" : $"{s.bestTime:0.00}s";
        string bestMetric = s.bestMetric < 0 ? "-" : s.bestMetric.ToString();

        return
            $"<b>{title}</b>\n" +
            $"{completed}\n" +
            $"Mejor tiempo: {bestTime}\n" +
            $"Mejor {metricName}: {bestMetric}\n" +
            $"Victorias: {s.totalWins}";
    }
}
