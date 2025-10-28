using UnityEngine;

public class BulletManager : MonoBehaviour
{
    public float damage = 50f;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("weakPoint"))
        {
            EnemyManager enemy = other.GetComponentInParent<EnemyManager>();
            if (enemy != null)
            {
                Debug.Log("Hit weak point for " + damage + " damage.");
                enemy.TakeDamage(damage);
            }
            Destroy(gameObject);
        }
        else if (other.CompareTag("EnemyBody"))
        {
            EnemyManager enemy = other.GetComponentInParent<EnemyManager>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage * 0.1f); // -90% damage
            }
            Destroy(gameObject);
        }
        else if(other.CompareTag("Obstacle"))
        {
            ObstacleManager obstacle = other.GetComponent<ObstacleManager>();
            if (obstacle != null)
            {
                obstacle.TakeDamage((int)damage);
            }
            Destroy(gameObject);
        }
    }
}
