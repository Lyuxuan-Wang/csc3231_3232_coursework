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
                Debug.Log("Hit weak point");
                enemy.TakeDamage(damage, "weakPoint");
            }
            Destroy(gameObject);
        }
        else if (other.CompareTag("EnemyBody"))
        {
            EnemyManager enemy = other.GetComponentInParent<EnemyManager>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage, "enemyBody");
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
