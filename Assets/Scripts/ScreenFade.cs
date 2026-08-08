using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class ScreenFade : MonoBehaviour
{
    public static ScreenFade Instance;

    [SerializeField] private float fadeDuration = 0.3f; // 0.3s

    private CanvasGroup cg;
    private bool busy = false;

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        cg = GetComponent<CanvasGroup>();
    }

    private void Start()
    {
        // Al entrar al juego: empieza en negro y hace fade-in
        cg.alpha = 1f;
        StartCoroutine(FadeTo(0f));
    }

    public void LoadScene(string sceneName)
    {
        if (!busy) StartCoroutine(FadeOutAndLoad(sceneName));
    }

    IEnumerator FadeOutAndLoad(string sceneName)
    {
        busy = true;
        yield return FadeTo(1f);              // fade a negro
        SceneManager.LoadScene(sceneName);    // carga
        busy = false;
    }

    IEnumerator FadeTo(float target)
    {
        float start = cg.alpha;
        float t = 0f;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            cg.alpha = Mathf.Lerp(start, target, t / fadeDuration);
            yield return null;
        }

        cg.alpha = target;
    }
}
