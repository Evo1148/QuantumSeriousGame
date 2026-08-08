using UnityEngine;

public class PedestalRequireState : MonoBehaviour
{
    [SerializeField] private int requiredState = 0; // 0 o 1
    public bool satisfied = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        var q = other.GetComponent<EntangledQubit>();
        if (q != null && q.state == requiredState)
            satisfied = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        var q = other.GetComponent<EntangledQubit>();
        if (q != null)
            satisfied = false;
    }
}
