using UnityEngine;

public class MeasurementZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        var q = other.GetComponent<MeasurableQubit>();
        if (q == null) return;

        q.Measure();
        MedicionStats.Measurements++;

        Debug.Log($"Medición realizada. Estado={q.state} | Mediciones={MedicionStats.Measurements}");
    }
}
