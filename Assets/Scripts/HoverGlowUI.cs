using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class HoverGlowUI : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private float hoverAlpha = 1f;      // alpha cuando haces hover
    [SerializeField] private float normalAlpha = 0.75f;  // alpha normal
    [SerializeField] private float speed = 10f;

    private Image img;
    private float targetAlpha;

    private void Awake()
    {
        img = GetComponent<Image>();

        // Forzamos estado inicial SIN hover
        var c = img.color;
        c.a = normalAlpha;
        img.color = c;

        targetAlpha = normalAlpha;
    }


    private void Update()
    {
        var c = img.color;
        c.a = Mathf.Lerp(c.a, targetAlpha, Time.deltaTime * speed);
        img.color = c;
    }

    public void OnPointerEnter(PointerEventData eventData) => targetAlpha = hoverAlpha;
    public void OnPointerExit(PointerEventData eventData) => targetAlpha = normalAlpha;
}
