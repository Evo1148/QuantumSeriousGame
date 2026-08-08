using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class PopupIntroUI : MonoBehaviour
{
    [SerializeField] private float startScale = 0.95f;
    [SerializeField] private float speed = 12f;

    private CanvasGroup cg;
    private Vector3 finalScale;
    private bool playing;

    private void Awake()
    {
        cg = GetComponent<CanvasGroup>();
        finalScale = transform.localScale;
    }

    private void OnEnable()
    {
        Play();
    }

    // Llama a esto cada vez que abras el popup (garantiza que se reinicia)
    public void Play()
    {
        cg.alpha = 0f;
        transform.localScale = finalScale * startScale;
        playing = true;
    }

    private void Update()
    {
        if (!playing) return;

        cg.alpha = Mathf.Lerp(cg.alpha, 1f, Time.deltaTime * speed);
        transform.localScale = Vector3.Lerp(transform.localScale, finalScale, Time.deltaTime * speed);

        // Corte para que no se quede "casi" y jamás llegue
        if (cg.alpha > 0.99f)
        {
            cg.alpha = 1f;
            transform.localScale = finalScale;
            playing = false;
        }
    }
}
