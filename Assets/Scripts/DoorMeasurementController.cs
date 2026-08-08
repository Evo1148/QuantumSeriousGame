using UnityEngine;

public class DoorMeasurementController : MonoBehaviour
{
    [SerializeField] private PedestalRequireQubitState pedestal0;
    [SerializeField] private PedestalRequireQubitState pedestal1;

    [SerializeField] private BoxCollider2D doorCollider;
    [SerializeField] private SpriteRenderer doorRenderer;

    [SerializeField] private bool stayOpenOnceUnlocked = true;
    private bool unlocked = false;

    void Update()
    {
        if (unlocked && stayOpenOnceUnlocked) return;

        // ✅ Solo importa si estás en el pedestal correcto
        bool openNow = pedestal0.satisfied || pedestal1.satisfied;

        if (openNow) unlocked = true;

        SetDoorOpen(openNow);
    }

    private void SetDoorOpen(bool open)
    {
        if (doorCollider != null) doorCollider.enabled = !open;
        if (doorRenderer != null) doorRenderer.enabled = !open;
    }
}
