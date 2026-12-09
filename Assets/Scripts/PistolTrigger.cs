
using System.Collections;
using UnityEngine;

public class PistolTrigger : MonoBehaviour
{
    [Header("Trigger Rotation")]
    public Vector3 triggerRotation = new Vector3(-12f, 0f, 0f);

    [Header("Animation Timing")]
    public float triggerPullTime = 0.035f;
    public float triggerReleaseTime = 0.09f;

    private Quaternion originalRotation;
    private Coroutine triggerCoroutine;

    void Start()
    {
        originalRotation = transform.localRotation;
    }

    public void PlayTrigger()
    {
        // Restart animation if another shot occurs.
        if (triggerCoroutine != null)
        {
            StopCoroutine(triggerCoroutine);
        }

        triggerCoroutine = StartCoroutine(AnimateTrigger());
    }

    IEnumerator AnimateTrigger()
    {
        Quaternion startingRotation = transform.localRotation;

        Quaternion pulledRotation =
            originalRotation * Quaternion.Euler(triggerRotation);

        // Pull the trigger backward.
        float elapsed = 0f;

        while (elapsed < triggerPullTime)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / triggerPullTime);
            t = Mathf.SmoothStep(0f, 1f, t);

            transform.localRotation =
                Quaternion.Slerp(startingRotation, pulledRotation, t);

            yield return null;
        }

        transform.localRotation = pulledRotation;

        // Release the trigger.
        elapsed = 0f;

        while (elapsed < triggerReleaseTime)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / triggerReleaseTime);
            t = Mathf.SmoothStep(0f, 1f, t);

            transform.localRotation =
                Quaternion.Slerp(pulledRotation, originalRotation, t);

            yield return null;
        }

        transform.localRotation = originalRotation;

        triggerCoroutine = null;
    }
}
