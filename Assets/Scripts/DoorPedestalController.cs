using UnityEngine;

public class DoorPedestalController : MonoBehaviour
{
    [SerializeField] private PedestalRequireState pedestal0;
    [SerializeField] private PedestalRequireState pedestal1;

    [SerializeField] private BoxCollider2D doorCollider;
    [SerializeField] private SpriteRenderer doorRenderer;

    [SerializeField] private bool stayOpenOnceUnlocked = true;
    private bool unlocked = false;

    void Update()
    {
        if (unlocked && stayOpenOnceUnlocked) return;

        bool open = pedestal0.satisfied && pedestal1.satisfied;
        if (open) unlocked = true;

        if (doorCollider != null) doorCollider.enabled = !open;
        if (doorRenderer != null) doorRenderer.enabled = !open;
    }
}
