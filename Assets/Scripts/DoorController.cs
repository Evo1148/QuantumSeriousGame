using UnityEngine;

public class DoorController : MonoBehaviour
{
    [Header("Switches")]
    public SwitchPlate switchA;
    public SwitchPlate switchB;

    [Header("Door")]
    public BoxCollider2D doorCollider;
    public SpriteRenderer doorRenderer;

    [Header("Behavior")]
    public bool stayOpenOnceUnlocked = true;

    private bool unlocked = false;

    void Update()
    {
        // Si ya está desbloqueada y queremos que se quede abierta, no volvemos a cerrarla
        if (unlocked && stayOpenOnceUnlocked)
            return;

        bool shouldOpen = switchA.isPressed && switchB.isPressed;

        if (shouldOpen)
            unlocked = true;

        SetDoorOpen(shouldOpen);
    }

    private void SetDoorOpen(bool open)
    {
        if (doorCollider != null) doorCollider.enabled = !open;
        if (doorRenderer != null) doorRenderer.enabled = !open;
    }

    // Llamable desde otro script si quieres cerrarla después
    public void ForceClose()
    {
        unlocked = false;
        SetDoorOpen(false);
    }

    public void ForceOpen()
    {
        unlocked = true;
        SetDoorOpen(true);
    }
}
