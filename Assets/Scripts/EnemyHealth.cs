
using UnityEngine;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    public float maxHealth = 100f;
    public Slider healthBar;
    public GameObject healthBarContainer;

    private float currentHealth;
    private bool hasBeenDamaged = false;
    private bool isBeingLookedAt = false;
    private bool isDead = false;

    private void Start()
    {
        currentHealth = maxHealth;

        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }

        if (healthBarContainer != null)
        {
            healthBarContainer.SetActive(false);
        }
    }

    public void TakeDamage(float damage)
    {
        if (isDead)
            return;

        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0f, maxHealth);

        hasBeenDamaged = true;

        if (healthBar != null)
        {
            healthBar.value = currentHealth;
        }

        UpdateHealthBarVisibility();

        if (currentHealth <= 0f)
        {
            Die();
        }
    }

    public void SetBeingLookedAt(bool lookedAt)
    {
        isBeingLookedAt = lookedAt;
        UpdateHealthBarVisibility();
    }

    private void UpdateHealthBarVisibility()
    {
        if (healthBarContainer == null)
            return;

        bool shouldShow =
            hasBeenDamaged &&
            isBeingLookedAt &&
            !isDead;

        healthBarContainer.SetActive(shouldShow);
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        if (healthBarContainer != null)
            healthBarContainer.SetActive(false);

        // Tell EnemyAI the enemy has died.
        EnemyAI enemyAI = GetComponent<EnemyAI>();

        if (enemyAI != null)
            enemyAI.Die();

        // Activate the ragdoll.
        EnemyRagdoll ragdoll = GetComponent<EnemyRagdoll>();

        if (ragdoll != null)
            ragdoll.ActivateRagdoll();

        // Remove the corpse after 5 seconds.
        Destroy(gameObject, 5f);
    }
}
