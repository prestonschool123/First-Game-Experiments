using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletProjectile : MonoBehaviour
{
    public float speed = 35f;
    public float lifetime = 3f;
    public float damage = 25f;

    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Start()
    {
        rb.velocity = transform.forward * speed;
        Destroy(gameObject, lifetime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("Bullet hit: " + collision.gameObject.name);

        if (collision.collider.GetComponentInParent<EnemyHealth>() != null)
        {
            if (HitMarkerUI.Instance != null)
                HitMarkerUI.Instance.ShowHitMarker();
        }

        EnemyHealth enemyHealth =
            collision.gameObject.GetComponent<EnemyHealth>();

        if (enemyHealth != null)
        {
            // Stop the bullet from transferring momentum to the enemy.
            Rigidbody enemyRb = collision.gameObject.GetComponent<Rigidbody>();

            if (enemyRb != null)
            {
                enemyRb.velocity = Vector3.zero;
                enemyRb.angularVelocity = Vector3.zero;
            }

            enemyHealth.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}
