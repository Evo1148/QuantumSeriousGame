using UnityEngine;

public class SuperpositionAbility : MonoBehaviour
{
    [Header("Clone Prefab (Tag = QubitClone)")]
    [SerializeField] private GameObject clonePrefab;

    [Header("Settings")]
    [SerializeField] private float cloneOffset = 3f;
    [SerializeField] private KeyCode toggleKey = KeyCode.Space;

    [SerializeField] private Vector2 splitDirection = Vector2.up; // up=arriba/abajo, right=izq/der

    private GameObject cloneA;
    private GameObject cloneB;
    private bool inSuperposition = false;

    void Start()
    {
        if (!CompareTag("Player"))
            gameObject.tag = "Player";
    }

    void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            if (!inSuperposition) EnterSuperposition();
            else ExitSuperposition();
        }

        if (inSuperposition && cloneA != null && cloneB != null)
        {
            Vector3 pos = transform.position;
            Vector3 dir = ((Vector3)splitDirection).normalized;

            cloneA.transform.position = pos + dir * cloneOffset;
            cloneB.transform.position = pos - dir * cloneOffset;
        }
    }

    private void EnterSuperposition()
    {
        if (clonePrefab == null)
        {
            Debug.LogError("SuperpositionAbility: clonePrefab NO asignado.");
            return;
        }

        if (inSuperposition) return;
        inSuperposition = true;

        Vector3 pos = transform.position;
        Vector3 dir = ((Vector3)splitDirection).normalized;

        cloneA = Instantiate(clonePrefab, pos + dir * cloneOffset, Quaternion.identity);
        cloneB = Instantiate(clonePrefab, pos - dir * cloneOffset, Quaternion.identity);

        cloneA.tag = "QubitClone";
        cloneB.tag = "QubitClone";
    }

    public void CollapseRandom()
    {
        if (!inSuperposition) return;

        bool keepA = Random.value < 0.5f;
        Vector3 targetPos = keepA ? cloneA.transform.position : cloneB.transform.position;

        transform.position = targetPos;
        ExitSuperposition();
    }

    private void ExitSuperposition()
    {
        inSuperposition = false;

        if (cloneA != null) Destroy(cloneA);
        if (cloneB != null) Destroy(cloneB);

        gameObject.tag = "Player";
    }

    public bool IsInSuperposition()
    {
        return inSuperposition;
    }
}
