using UnityEngine;

public enum BulletOwner
{
    Player,
    Enemy
}
public class BulletManager : MonoBehaviour
{
    public float damage = 50f;
    private Rigidbody rb;
    public BulletOwner owner;
    [Header("Gravity Settings")]
    public float gravityAcceleration = 9.81f;
    private Vector3 gravityForce;
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        gravityForce = Vector3.down * gravityAcceleration;
    }
    private void FixedUpdate()
    {
        rb.AddForce(gravityForce, ForceMode.Acceleration);
    }
    void OnTriggerEnter(Collider other)
    {
        PlayerManager player = PlayerManager.Instance;
        EnemyManager enemy = other.GetComponentInParent<EnemyManager>();
        if (other.CompareTag("weakPoint"))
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
            Destroy(gameObject);
        }
        else if (other.CompareTag("EnemyBody"))
        {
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
            if(owner == BulletOwner.Enemy)
            {
                player.TakeDamage(damage);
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
