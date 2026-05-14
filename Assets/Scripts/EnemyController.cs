using UnityEngine;

public class EnemyController : MonoBehaviour
{
    private Transform playerTransform;

    void Start()
    {
        // Find the player automatically in the scene
        GameObject player = GameObject.FindWithTag("Player");

        if (player != null)
        {
            playerTransform = player.transform;
        }
        else
        {
            Debug.LogWarning("Enemy cant find player! Make sure Player tag is set!");
        }
    }

    void Update()
    {
        if (playerTransform != null)
        {
            FacePlayer();
        }
    }

    void FacePlayer()
    {
        // Get direction from enemy to player
        Vector2 direction = (playerTransform.position - transform.position).normalized;

        // Calculate angle
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Apply rotation
        // Minus 90 because sprites face up by default
        transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f);
    }
}