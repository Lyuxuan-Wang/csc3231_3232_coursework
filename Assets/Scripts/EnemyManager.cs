using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.AI;
public class EnemyManager : MonoBehaviour
{
    public float health;
    public float maxHealth;
    public float detectionRange;
    public GameObject player;
    public UnityEngine.AI.NavMeshAgent agent;
    public UnityEngine.AI.NavMeshObstacle navObstacle;
    public bool isAttacking = false;
    public IEnemyState currentState;
    Rigidbody enemyRb;
    void Awake()
    {
        player = GameObject.FindWithTag("Player");
        agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        navObstacle = GetComponent<UnityEngine.AI.NavMeshObstacle>();
        navObstacle.enabled = false;
        enemyRb = GetComponent<Rigidbody>();
        health = maxHealth;
        SwitchState(new Guarding());
    }
    void Update()
    {
        if (currentState != null)
        {
            currentState.UpdateState();
        }
    }
    public void SwitchState(IEnemyState newState)
    {
        if (currentState != null) currentState.Exit();
        currentState = newState;
        currentState.Enter(this);
    }
    public void MoveTo(Vector3 target, float speed)
    {
        if(agent != null && agent.isOnNavMesh)
        {
            agent.SetDestination(target);
            Vector3 targetDir = new Vector3(target.x - transform.position.x, transform.position.y, target.z - transform.position.z).normalized;
            if(agent.remainingDistance > agent.stoppingDistance)
            {
                transform.forward = Vector3.Slerp(transform.forward, targetDir, Time.deltaTime * speed);
            }
        }
    }
    public bool PlayerInRange()
    {
        float distance = Vector3.Distance(transform.position, player.transform.position);
        return distance <= detectionRange;
    }
    public void Attacking()
    {
        WeaponManager weapon = GetComponent<WeaponManager>();
        if (weapon != null)
        {
            weapon.Shoot();
        }
        else
        {
            MeleeAttack();
        }
        // more Attack logic to be implemented
    }
    public void MeleeAttack()
    {
        // Melee attack logic to be implemented
    }
    public void TakeDamage(float damage)
    {
        Debug.Log("Enemy took " + damage + " damage.");
        health -= damage;
        if (health <= 0f)
        {
            Die();
        }
    }
    public void WeaknessBreak()
    {
        isAttacking = false;
        //play weak point break reaction animation
        StartCoroutine(ResumeAttackAfterDelay(1f));
    }
    IEnumerator ResumeAttackAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        isAttacking = true;
    }
    public bool isHiding()
    {
        return health <= maxHealth * 0.4f;
    }
    public ObstacleManager FindNearestObstaclePoint()
    {
        ObstacleManager[] obstaclePoints = FindObjectsOfType<ObstacleManager>();
        if(obstaclePoints.Length == 0) return null;
        ObstacleManager nearestObstacle = null;
        float minDistance = Mathf.Infinity;

        foreach (ObstacleManager obstacle in obstaclePoints)
        {
            float distance = Vector3.Distance(transform.position, obstacle.transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                nearestObstacle = obstacle;
            }
        }
        return nearestObstacle;
    }
    public void Heal(float amount)
    {
        health = Mathf.Min(health + amount, maxHealth);
    }
    void Die()
    {
        Destroy(gameObject);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = new Color(1, 0, 0, 0.3f);
        Gizmos.DrawSphere(transform.position, detectionRange);

        bool playerInRange = PlayerInRange();
        Gizmos.color = playerInRange ? Color.green : Color.red;
        Gizmos.DrawLine(transform.position, player.transform.position);
    }
}
