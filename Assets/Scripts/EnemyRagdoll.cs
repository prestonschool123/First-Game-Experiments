
using UnityEngine;

public class EnemyRagdoll : MonoBehaviour
{
    private Animator animator;
    private Rigidbody mainRigidbody;
    private Collider mainCollider;

    private Rigidbody[] ragdollBodies;
    private Collider[] ragdollColliders;

    private bool isRagdoll = false;

    private void Awake()
    {
        animator = GetComponentInChildren<Animator>(true);

        mainRigidbody = GetComponent<Rigidbody>();
        mainCollider = GetComponent<Collider>();

        ragdollBodies = GetComponentsInChildren<Rigidbody>(true);
        ragdollColliders = GetComponentsInChildren<Collider>(true);

        // Keep bone physics disabled while alive.
        foreach (Rigidbody rb in ragdollBodies)
        {
            if (rb == mainRigidbody)
                continue;

            rb.isKinematic = true;
            rb.useGravity = false;
        }

        foreach (Collider col in ragdollColliders)
        {
            if (col == mainCollider)
                continue;

            col.enabled = false;
        }
    }

    public void ActivateRagdoll()
    {
        if (isRagdoll)
            return;

        isRagdoll = true;

        // Stop animation.
        if (animator != null)
            animator.enabled = false;

        // Disable the main enemy collider.
        if (mainCollider != null)
            mainCollider.enabled = false;

        // Stop the main Rigidbody.
        if (mainRigidbody != null)
        {
            mainRigidbody.velocity = Vector3.zero;
            mainRigidbody.angularVelocity = Vector3.zero;
            mainRigidbody.isKinematic = true;
        }

        // Activate every ragdoll bone.
        foreach (Rigidbody rb in ragdollBodies)
        {
            if (rb == mainRigidbody)
                continue;

            rb.isKinematic = false;
            rb.useGravity = true;
            rb.WakeUp();
        }

        // Enable all ragdoll colliders.
        foreach (Collider col in ragdollColliders)
        {
            if (col == mainCollider)
                continue;

            col.enabled = true;
        }
    }
}
