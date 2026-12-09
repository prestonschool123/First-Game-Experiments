
using System.Collections;
using UnityEngine;

public class PistolSlide : MonoBehaviour
{
    [Header("Slide Movement")]
    public Vector3 slideDirection = new Vector3(0f, 0f, -1f);
    public float slideDistance = 0.06f;

    [Header("Animation Timing")]
    public float slideBackTime = 0.04f;
    public float slideForwardTime = 0.07f;

    private Vector3 originalPosition;
    private Coroutine slideCoroutine;
    private bool isLockedBack;

    void Start()
    {
        originalPosition = transform.localPosition;
    }

    // Normal firing animation.
    public void PlaySlide()
    {
        if (isLockedBack)
            return;

        if (slideCoroutine != null)
            StopCoroutine(slideCoroutine);

        slideCoroutine = StartCoroutine(AnimateSlide());
    }

    // Lock the slide backward when the magazine becomes empty.
    public void LockBack()
    {
        if (slideCoroutine != null)
        {
            StopCoroutine(slideCoroutine);
            slideCoroutine = null;
        }

        isLockedBack = true;

        transform.localPosition =
            originalPosition + slideDirection.normalized * slideDistance;
    }

    // Release the slide and return it to its original position.
    public void ReleaseSlide()
    {
        if (!isLockedBack)
            return;

        isLockedBack = false;

        if (slideCoroutine != null)
            StopCoroutine(slideCoroutine);

        slideCoroutine = StartCoroutine(ReturnSlide());
    }

    IEnumerator AnimateSlide()
    {
        Vector3 direction = slideDirection.normalized;

        Vector3 backPosition =
            originalPosition + direction * slideDistance;

        // Move backward.
        float elapsed = 0f;

        while (elapsed < slideBackTime)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / slideBackTime);
            t = Mathf.SmoothStep(0f, 1f, t);

            transform.localPosition = Vector3.Lerp(
                originalPosition,
                backPosition,
                t
            );

            yield return null;
        }

        transform.localPosition = backPosition;

        // Move forward.
        elapsed = 0f;

        while (elapsed < slideForwardTime)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / slideForwardTime);
            t = Mathf.SmoothStep(0f, 1f, t);

            transform.localPosition = Vector3.Lerp(
                backPosition,
                originalPosition,
                t
            );

            yield return null;
        }

        transform.localPosition = originalPosition;
        slideCoroutine = null;
    }

    IEnumerator ReturnSlide()
    {
        Vector3 startingPosition = transform.localPosition;

        float elapsed = 0f;

        while (elapsed < slideForwardTime)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / slideForwardTime);
            t = Mathf.SmoothStep(0f, 1f, t);

            transform.localPosition = Vector3.Lerp(
                startingPosition,
                originalPosition,
                t
            );

            yield return null;
        }

        transform.localPosition = originalPosition;
        slideCoroutine = null;
    }
}
