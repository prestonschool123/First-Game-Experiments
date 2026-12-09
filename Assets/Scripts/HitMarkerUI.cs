
using System.Collections;
using UnityEngine;

public class HitMarkerUI : MonoBehaviour
{
    public static HitMarkerUI Instance;

    public CanvasGroup canvasGroup;
    public float displayTime = 0.12f;
    public float fadeTime = 0.12f;

    private Coroutine hitMarkerCoroutine;

    private void Awake()
    {
        Instance = this;

        if (canvasGroup == null)
            canvasGroup = GetComponent<CanvasGroup>();

        canvasGroup.alpha = 0f;
    }

    public void ShowHitMarker()
    {
        if (hitMarkerCoroutine != null)
            StopCoroutine(hitMarkerCoroutine);

        hitMarkerCoroutine = StartCoroutine(ShowMarker());
    }

    private IEnumerator ShowMarker()
    {
        canvasGroup.alpha = 1f;

        yield return new WaitForSeconds(displayTime);

        float elapsed = 0f;

        while (elapsed < fadeTime)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = 1f - Mathf.Clamp01(elapsed / fadeTime);
            yield return null;
        }

        canvasGroup.alpha = 0f;
        hitMarkerCoroutine = null;
    }
}
