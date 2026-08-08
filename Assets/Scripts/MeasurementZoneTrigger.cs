using UnityEngine;

public class MeasurementZoneTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        var super = other.GetComponent<SuperpositionAbility>();
        if (super != null && super.IsInSuperposition())
        {
            SuperposicionStats.CollapseCount++;
            super.CollapseRandom();
            Debug.Log("Medición: colapso ejecutado.");
        }
    }
}
