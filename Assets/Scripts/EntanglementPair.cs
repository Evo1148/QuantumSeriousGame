using UnityEngine;

public class EntanglementPair : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EntangledQubit qubitA;
    [SerializeField] private EntangledQubit qubitB;

    [Header("Entanglement Mode")]
    [SerializeField] private bool antiCorrelated = true; // true => B = 1-A

    void Start()
    {
        // Al empezar el nivel, se produce la medición automáticamente
        MeasureInitialState();
    }

    private void MeasureInitialState()
    {
        int result = Random.value < 0.5f ? 0 : 1;

        qubitA.SetState(result);
        qubitB.SetState(antiCorrelated ? 1 - result : result);

        Debug.Log($"Entrelazamiento inicial: A={result}, B={(antiCorrelated ? 1 - result : result)}");
    }
}
