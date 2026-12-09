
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

        // Find all ragdoll physics components.
        Rigidbody[] allBodies = GetComponentsInChildren<Rigidbody>(true);
        Collider[] allColliders = GetComponentsInChildren<Collider>(true);

        // Exclude the main enemy Rigidbody and collider.
        ragdollBodies = System.Array.FindAll(
            allBodies, rb => rb != mainRigidbody
        );

        ragdollColliders = System.Array.FindAll(
            allColliders, col => col != mainCollider
        );

        Debug.Log("Enemy ragdoll found " + ragdollBodies.Length + " bone Rigidbodies.");
        Debug.Log("Enemy ragdoll found " + ragdollColliders.Length + " bone Colliders.");

        // Disable ragdoll physics while alive.
        foreach (Rigidbody rb in ragdollBodies)
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        foreach (Collider col in ragdollColliders)
        {
            col.enabled = false;
        }
    }

    public void ActivateRagdoll()
    {
        if (isRagdoll)
            return;

        isRagdoll = true;

        Debug.Log("Activating enemy ragdoll!");

        // Stop the walking animation.
        if (animator != null)
            animator.enabled = false;
        else
            Debug.LogWarning("Enemy ragdoll could not find an Animator!");

        // Stop the main enemy physics.
        if (mainRigidbody != null)
        {
            mainRigidbody.velocity = Vector3.zero;
            mainRigidbody.angularVelocity = Vector3.zero;
            mainRigidbody.isKinematic = true;
        }

        // Enable the ragdoll colliders.
        foreach (Collider col in ragdollColliders)
        {
            col.enabled = true;
        }

        // Enable physics on all character bones.
        foreach (Rigidbody rb in ragdollBodies)
        {
            rb.isKinematic = false;
            rb.useGravity = true;
            rb.WakeUp();
        }

        // Disable the original capsule collider last.
        if (mainCollider != null)
            mainCollider.enabled = false;

        Debug.Log("Enemy ragdoll activated with " + ragdollBodies.Length + " bodies.");
    }
}
