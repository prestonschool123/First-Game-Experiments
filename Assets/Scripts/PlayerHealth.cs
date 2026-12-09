
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;

    [SerializeField]
    private float currentHealth;

    [Header("Health Bar")]
    public Slider healthBar;

    private bool isDead = false;

    public DeathScreenFade deathScreenFade;

    public CrosshairUI crosshair;

    private void Start()
    {
        currentHealth = maxHealth;

        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }
    }
    public void TakeDamage(float damage)
    {
        if (isDead || damage <= 0f)
            return;

        currentHealth = Mathf.Clamp(currentHealth - damage, 0f, maxHealth);

        if (currentHealth <= 0f)
        {
            currentHealth = 0f;
            Die();
        }

        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            healthBar.value = currentHealth;
        }
    }


    private void Die()
    {
        if (isDead)
            return;

        isDead = true;
        currentHealth = 0f;

        if (crosshair != null)
            crosshair.HideCrosshair();

        if (deathScreenFade != null)
            deathScreenFade.ShowDeathScreen();

        // Hide the health bar but keep its background and frame.
        if (healthBar != null)
        {
            healthBar.gameObject.SetActive(false);
        }

        Debug.Log("Player has died!");

        // Stop the player's movement.
        Rigidbody rb = GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.velocity = Vector3.zero;
            rb.isKinematic = true;
        }

        // Unlock the cursor.
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

}
