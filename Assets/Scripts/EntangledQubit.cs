using UnityEngine;

public class EntangledQubit : MonoBehaviour
{
    public string qubitName = "A"; // "A" o "B"
    public int state = -1;         // -1 = no medido, 0 o 1 = medido

    public void SetState(int s)
    {
        state = s;
        UpdateColor();
    }

    public void ResetState()
    {
        state = -1;
        UpdateColor();
    }

    private void UpdateColor()
    {
        var sr = GetComponent<SpriteRenderer>();
        if (sr == null) return;

        if (state == -1) sr.color = new Color(sr.color.r, sr.color.g, sr.color.b, sr.color.a); // deja color base
        else if (state == 0) sr.color = new Color(0.2f, 0.8f, 1f, sr.color.a);
        else sr.color = new Color(1f, 0.3f, 0.3f, sr.color.a);
    }
}
