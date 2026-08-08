using System.Collections;
using UnityEngine;
using TMPro;

public class IntroMessage : MonoBehaviour
{
    [SerializeField] private TMP_Text introText;
    [SerializeField] private float secondsVisible = 2.5f;

    [Header("Force safe layout (optional)")]
    [SerializeField] private bool forceSafeLayout = true;

    void Start()
    {
        if (introText == null)
        {
            Debug.LogError("IntroMessage: introText no asignado.");
            return;
        }

        introText.gameObject.SetActive(true);

        if (forceSafeLayout)
        {
            var rt = introText.rectTransform;
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0f, -60f);
            rt.sizeDelta = new Vector2(1600f, 220f);
            rt.localScale = Vector3.one;
        }

        StartCoroutine(HideAfterSeconds());
    }

    private IEnumerator HideAfterSeconds()
    {
        yield return new WaitForSeconds(secondsVisible);
        introText.gameObject.SetActive(false);
    }
}
