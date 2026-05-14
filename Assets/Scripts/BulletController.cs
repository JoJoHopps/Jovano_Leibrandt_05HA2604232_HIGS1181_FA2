using UnityEngine;

public class BulletController : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            // Tell game manager an enemy died
            GameManager.instance.OnEnemyDestroyed();

            // Destroy the enemy
            Destroy(other.gameObject);

            // Destroy the bullet
            Destroy(gameObject);
        }

    }
}