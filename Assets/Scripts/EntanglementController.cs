using UnityEngine;

public class EntanglementController : MonoBehaviour
{
    [Header("Qubits")]
    [SerializeField] private SimplePlayerMove qubitAMove;
    [SerializeField] private SimplePlayerMove qubitBMove;

    [Header("Input")]
    [SerializeField] private KeyCode switchKey = KeyCode.Tab;

    private int active = 0; // 0=A, 1=B

    void Start()
    {
        SetActive(0);
    }

    void Update()
    {
        if (Input.GetKeyDown(switchKey))
        {
            active = 1 - active;
            SetActive(active);
        }
    }

    private void SetActive(int idx)
    {
        bool aActive = (idx == 0);

        qubitAMove.enabled = aActive;
        qubitBMove.enabled = !aActive;

        // Opcional: feedback visual (alpha)
        SetAlpha(qubitAMove.gameObject, aActive ? 1f : 0.4f);
        SetAlpha(qubitBMove.gameObject, aActive ? 0.4f : 1f);
    }

    private void SetAlpha(GameObject go, float a)
    {
        var sr = go.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            Color c = sr.color;
            c.a = a;
            sr.color = c;
        }
    }
}
