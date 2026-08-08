using UnityEngine;

public class PedestalRequireQubitState : MonoBehaviour
{
    [SerializeField] private int requiredState = 0;
    public bool satisfied = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        var q = other.GetComponent<MeasurableQubit>();
        if (q != null && q.state == requiredState)
            satisfied = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        var q = other.GetComponent<MeasurableQubit>();
        if (q != null)
            satisfied = false;
    }
}
