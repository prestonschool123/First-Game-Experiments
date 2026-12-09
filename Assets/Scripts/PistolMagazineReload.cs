
using System.Collections;
using UnityEngine;

public class PistolMagazineReload : MonoBehaviour
{
    [Header("Magazine References")]
    public Transform magazine;
    public GameObject magazinePrefab;

    [Header("Magazine Drop")]
    public float dropImpulse = 1.5f;
    public float dropTorque = 0.4f;
    public float despawnTime = 5f;

    [Header("Reload Animation")]
    public float ejectDelay = 0.35f;
    public float insertionDuration = 0.55f;
    public float insertionOffset = 0.35f;

    [Header("Fade")]
    public float fadeDuration = 0.3f;

    private bool isAnimating;

    public IEnumerator PlayReload(float totalReloadTime)
    {
        if (isAnimating || magazine == null || magazinePrefab == null)
            yield break;

        isAnimating = true;

        float reloadStartTime = Time.time;

        Transform oldMagazine = magazine;
        Transform magazineParent = oldMagazine.parent;

        // Save the original magazine transform.
        Vector3 targetPosition = oldMagazine.localPosition;
        Quaternion targetRotation = oldMagazine.localRotation;
        Vector3 targetScale = oldMagazine.localScale;

        // Create a physical copy of the magazine.
        GameObject droppedMagazine = Instantiate(
            magazinePrefab,
            oldMagazine.position,
            oldMagazine.rotation
        );

        droppedMagazine.transform.SetParent(null);
        droppedMagazine.transform.localScale = oldMagazine.lossyScale;

        // Make the dropped magazine visible.
        SetAlpha(droppedMagazine, 1f);

        // Enable its colliders.
        Collider[] dropColliders =
            droppedMagazine.GetComponentsInChildren<Collider>();

        foreach (Collider col in dropColliders)
        {
            col.enabled = true;
        }

        // Add physics.
        Rigidbody rb = droppedMagazine.GetComponent<Rigidbody>();

        if (rb == null)
            rb = droppedMagazine.AddComponent<Rigidbody>();

        rb.mass = 0.08f;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        // Give the magazine a little downward and sideways movement.
        Vector3 dropDirection =
            Vector3.down + Random.insideUnitSphere * 0.25f;

        rb.AddForce(
            dropDirection.normalized * dropImpulse,
            ForceMode.Impulse
        );

        rb.AddTorque(
            Random.insideUnitSphere * dropTorque,
            ForceMode.Impulse
        );

        // Destroy the dropped magazine after five seconds.
        Destroy(droppedMagazine, despawnTime);

        // Hide the magazine still attached to the pistol.
        Renderer[] oldRenderers =
            oldMagazine.GetComponentsInChildren<Renderer>();

        foreach (Renderer rend in oldRenderers)
        {
            rend.enabled = false;
        }

        Collider[] oldColliders =
            oldMagazine.GetComponentsInChildren<Collider>();

        foreach (Collider col in oldColliders)
        {
            col.enabled = false;
        }

        // Wait before inserting the new magazine.
        yield return new WaitForSeconds(ejectDelay);

        // Create the replacement magazine.
        GameObject newMagazine = Instantiate(
            magazinePrefab,
            magazineParent
        );

        Transform newTransform = newMagazine.transform;

        newTransform.localPosition =
            targetPosition + Vector3.down * insertionOffset;

        newTransform.localRotation = targetRotation;
        newTransform.localScale = targetScale;

        // Disable colliders on the replacement.
        Collider[] newColliders =
            newMagazine.GetComponentsInChildren<Collider>();

        foreach (Collider col in newColliders)
        {
            col.enabled = false;
        }

        // Start fully transparent.
        SetAlpha(newMagazine, 0f);

        Vector3 startingPosition = newTransform.localPosition;
        float elapsed = 0f;

        // Slide upward while fading in.
        while (elapsed < insertionDuration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / insertionDuration);

            float smoothT = Mathf.SmoothStep(0f, 1f, t);

            newTransform.localPosition = Vector3.Lerp(
                startingPosition,
                targetPosition,
                smoothT
            );

            float alpha = Mathf.Clamp01(elapsed / fadeDuration);

            SetAlpha(newMagazine, alpha);

            yield return null;
        }

        // Ensure exact final position and visibility.
        newTransform.localPosition = targetPosition;
        newTransform.localRotation = targetRotation;

        SetAlpha(newMagazine, 1f);

        // Remove the old hidden magazine.
        Destroy(oldMagazine.gameObject);

        // Remember the replacement for the next reload.
        magazine = newTransform;

        // Preserve the configured total reload duration.
        float remainingTime =
            totalReloadTime - (Time.time - reloadStartTime);

        if (remainingTime > 0f)
            yield return new WaitForSeconds(remainingTime);

        isAnimating = false;
    }

    void SetAlpha(GameObject obj, float alpha)
    {
        Renderer[] renderers =
            obj.GetComponentsInChildren<Renderer>();

        foreach (Renderer rend in renderers)
        {
            foreach (Material mat in rend.materials)
            {
                if (mat.HasProperty("_Color"))
                {
                    Color color = mat.color;
                    color.a = alpha;
                    mat.color = color;
                }

                if (mat.HasProperty("_BaseColor"))
                {
                    Color color = mat.GetColor("_BaseColor");
                    color.a = alpha;
                    mat.SetColor("_BaseColor", color);
                }
            }
        }
    }
}
