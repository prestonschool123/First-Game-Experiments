
using System.Collections;
using UnityEngine;

public class PistolHammer : MonoBehaviour
{
    [Header("Hammer Rotation")]
    public Vector3 hammerRotation = new Vector3(-25f, 0f, 0f);

    [Header("Animation Timing")]
    public float hammerBackTime = 0.035f;
    public float hammerForwardTime = 0.055f;

    private Quaternion originalRotation;
    private Coroutine hammerCoroutine;

    void Start()
    {
        originalRotation = transform.localRotation;
    }

    public void PlayHammer()
    {
        // Restart animation if another shot occurs.
        if (hammerCoroutine != null)
        {
            StopCoroutine(hammerCoroutine);
        }

        hammerCoroutine = StartCoroutine(AnimateHammer());
    }

    IEnumerator AnimateHammer()
    {
        Quaternion startingRotation = transform.localRotation;

        Quaternion backRotation =
            originalRotation * Quaternion.Euler(hammerRotation);

        // Pull the hammer backward.
        float elapsed = 0f;

        while (elapsed < hammerBackTime)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / hammerBackTime);
            t = Mathf.SmoothStep(0f, 1f, t);

            transform.localRotation =
                Quaternion.Slerp(startingRotation, backRotation, t);

            yield return null;
        }

        transform.localRotation = backRotation;

        // Return the hammer to its original position.
        elapsed = 0f;

        while (elapsed < hammerForwardTime)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / hammerForwardTime);
            t = Mathf.SmoothStep(0f, 1f, t);

            transform.localRotation =
                Quaternion.Slerp(backRotation, originalRotation, t);

            yield return null;
        }

        transform.localRotation = originalRotation;

        hammerCoroutine = null;
    }
}
