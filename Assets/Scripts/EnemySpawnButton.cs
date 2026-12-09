
using UnityEngine;

public class EnemySpawnButton : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform spawnPoint;

    private void OnTriggerEnter(Collider other)
    {
        // Find the player's controller.
        PlayerController player =
            other.GetComponentInParent<PlayerController>();

        if (player == null)
            return;

        // Find the player's Rigidbody.
        Rigidbody playerRb =
            player.GetComponent<Rigidbody>();

        if (playerRb == null)
            return;

        // Spawn an enemy every time the player enters the button.
        Instantiate(
            enemyPrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        Debug.Log("Enemy spawned by landing on the button!");
    }
}
