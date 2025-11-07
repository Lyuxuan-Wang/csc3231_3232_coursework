using UnityEngine;

public class BulletManager : MonoBehaviour
{
    public float damage = 50f;
    void OnTriggerEnter(Collider other)
    {
        PlayerManager player = PlayerManager.Instance;
        if (other.CompareTag("weakPoint"))
        {
            EnemyManager enemy = other.GetComponentInParent<EnemyManager>();
            if (!player.isPowerUp3)
            {
                Debug.Log("Hit weak point");
                enemy.TakeDamage(damage, "weakPoint");
            }
            else
            {
                enemy.TakeDamage(damage * 2, "weakPoint");
            }
            Destroy(gameObject);
        }
        else if (other.CompareTag("EnemyBody"))
        {
            EnemyManager enemy = other.GetComponentInParent<EnemyManager>();
            if (!player.isPowerUp3)
            {
                enemy.TakeDamage(damage, "enemyBody");
            }
            else
            {
                enemy.TakeDamage(damage * 2, "enemyBody");
            }
            Destroy(gameObject);
        }
        else if (other.CompareTag("Obstacle"))
        {
            ObstacleManager obstacle = other.GetComponent<ObstacleManager>();
            if (!player.isPowerUp3)
            {
                obstacle.TakeDamage(damage);
            }
            else
            {
                obstacle.TakeDamage(damage * 2);
            }
            Destroy(gameObject);
        }
        else if (other.CompareTag("Player"))
        {
            player.TakeDamage(damage);
            Destroy(gameObject);
        }
        else if (other.CompareTag("Box"))
        {
            BoxManager box = other.GetComponent<BoxManager>();
            if (!player.isPowerUp3 && !box.isScaled)
            {
                box.TakeDamage(damage);
            }
            else if(!box.isScaled)
            {
                box.TakeDamage(damage * 2);
            }
            Destroy(gameObject);
        }else if (!other.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}
