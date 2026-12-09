
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    public Transform player;
    public float moveSpeed = 3f;

    [Header("Player Damage")]
    public float contactDamage = 10f;
    public float damageCooldown = 1f;

    private float nextDamageTime = 0f;
    private bool isDead = false;

    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();

        GameObject playerObject = GameObject.Find("Player");

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
    }

    private void FixedUpdate()
    {
        // Dead enemies must not chase the player.
        if (isDead || player == null || rb == null)
            return;

        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            direction.Normalize();

            rb.MovePosition(
                rb.position + direction * moveSpeed * Time.fixedDeltaTime
            );

            transform.forward = direction;
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        // Dead enemies cannot deal damage.
        if (isDead)
            return;

        if (Time.time < nextDamageTime)
            return;

        PlayerHealth playerHealth =
            collision.gameObject.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null)
            return;

        playerHealth.TakeDamage(contactDamage);
        nextDamageTime = Time.time + damageCooldown;
    }

    public void Die()
    {
        // Prevent the death logic from running more than once.
        if (isDead)
            return;

        isDead = true;

        // Stop the enemy from moving or dealing damage.
        enabled = false;
    }
}
