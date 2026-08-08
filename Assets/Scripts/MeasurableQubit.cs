using UnityEngine;

public class MeasurableQubit : MonoBehaviour
{
    public int state = -1; // -1 = no medido, 0/1 medido

    public void Measure()
    {
        state = Random.value < 0.5f ? 0 : 1;

        // feedback funcional: 0 azul, 1 rojo
        var sr = GetComponent<SpriteRenderer>();
        if (sr != null)
            sr.color = (state == 0) ? new Color(0.2f, 0.8f, 1f, sr.color.a) : new Color(1f, 0.3f, 0.3f, sr.color.a);
    }
}
