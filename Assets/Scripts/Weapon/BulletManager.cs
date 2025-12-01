using UnityEngine;

public enum BulletOwner
{
    Player,
    Enemy
}
public class BulletManager : MonoBehaviour
{
    public float damage = 50f;
    public BulletOwner owner;
    void OnTriggerEnter(Collider other)
    {
        PlayerManager player = PlayerManager.Instance;
        EnemyManager enemy = other.GetComponentInParent<EnemyManager>();
        if (other.CompareTag("weakPoint"))
        {
            if(enemy != null)
            {
                if (!player.isPowerUp3)
                {
                    Debug.Log("Hit weak point");
                    enemy.TakeDamage(damage, "weakPoint");
                }
                else
                {
                    enemy.TakeDamage(damage * 2, "weakPoint");
                }
            }
            Destroy(gameObject);
        }
        else if (other.CompareTag("EnemyBody"))
        {
            if(enemy != null)
            {
                if (!player.isPowerUp3)
                {
                    enemy.TakeDamage(damage, "enemyBody");
                }
                else
                {
                    enemy.TakeDamage(damage * 2, "enemyBody");
                }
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
            if(owner == BulletOwner.Enemy)
            {
                player.TakeDamage(damage);
                if(enemy.isStrengthened) player.TakeDamage(damage);
                EnemyManager.Instance.AddReward(13f);
                Destroy(gameObject);
            }
            else
            {
                return;
            }
            Destroy(gameObject);
        }
        else if (other.CompareTag("Box"))
        {
            BoxManager box = other.GetComponent<BoxManager>();
            if (!player.isPowerUp3 && !box.isScaled)
            {
                box.TakeDamage(damage);
            }
            else if (!box.isScaled)
            {
                box.TakeDamage(damage * 2);
            }
            Destroy(gameObject);
        }
        else if (!other.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}
