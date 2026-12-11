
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

        EnemyHealth enemyHealth =
            collision.collider.GetComponentInParent<EnemyHealth>();

        if (enemyHealth != null)
        {
            if (HitMarkerUI.Instance != null)
                HitMarkerUI.Instance.ShowHitMarker();

            enemyHealth.TakeDamage(damage);
        }

        Destroy(gameObject);
    }
}
