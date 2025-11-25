using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.AI;
using TMPro;
public class EnemyManager : MonoBehaviour
{
    private WeaponManager weaponManager;
    [Header("Enemy Status")]
    private Vector3 initialGuardPos;
    public float health;
    public float maxHealth;
    public float weakPointHealth;
    [SerializeField] private HPcontroller _hp;
    public float detectionRange;
    public bool isAttacking = false;
    public IEnemyState currentState;
    public Rigidbody enemyRb;
    public GameObject player;
    public UnityEngine.AI.NavMeshAgent agent;
    public UnityEngine.AI.NavMeshObstacle navObstacle;
    [Header("Attack Settings")]
    public float attackRange = 5f;
    public float attackCd = 3f;
    private float lastATtime = 0f;
    public float preferredAtkDistance = 5f;
    public float minAtkDistance = 3f;
    public float maxAtkDistance = 10f;
    [Header("Shooting Accuracy")]
    public float aimPredictionFactor = 0.6f;
    public float maxAimAngle;
    public bool advancedAiming = true;
    [Header("Weakness System")]
    bool isBroken = false;
    public TextMeshProUGUI brokenDisplay;
    [Header("Scale")]
    public bool isScaled = false;
    private Vector3 originalScale;
    private CapsuleCollider enemyCollider;
    private float originalColHeight;
    private float originalCenterY;
    void Awake()
    {
        player = GameObject.FindWithTag("Player");
        agent = GetComponent<UnityEngine.AI.NavMeshAgent>();
        navObstacle = GetComponent<UnityEngine.AI.NavMeshObstacle>();
        navObstacle.enabled = false;
        enemyRb = GetComponent<Rigidbody>();
        if(enemyRb != null)
        {
            enemyRb.isKinematic = false;
            enemyRb.useGravity = true;
            enemyRb.maxAngularVelocity = 0f;
        }
        health = maxHealth - weakPointHealth;
        _hp.UpdateHP(maxHealth, weakPointHealth + health);
        weaponManager = GetComponentInChildren<WeaponManager>();

        // State
        SwitchState(new Guarding());
        brokenDisplay.enabled = false;
        initialGuardPos = this.transform.position;

        // Scale
        originalScale = transform.localScale;
        enemyCollider = GetComponent<CapsuleCollider>();
        originalColHeight = enemyCollider.height;
        originalCenterY = enemyCollider.center.y;

        // Set aiming parameters
        EnemyWeapon enemyWeapon = weaponManager as EnemyWeapon;
        if(enemyWeapon)
        {
            enemyWeapon.aimPredictionFactor = aimPredictionFactor;
            enemyWeapon.maxAimAngle = maxAimAngle;
        }
    }
    void Update()
    {
        if (currentState != null)
        {
            currentState.UpdateState();
        }
    }
    public Vector3 GetInitialGuardPos()
    {
        return initialGuardPos;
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
            Vector3 targetDir = new Vector3(target.x - transform.position.x+1, transform.position.y, target.z - transform.position.z+1).normalized;
            if(agent.remainingDistance > agent.stoppingDistance)
            {
                transform.forward = Vector3.Slerp(transform.forward, targetDir, Time.deltaTime * speed);
            }
        }
    }
    public bool PlayerInDtcRange()
    {
        float distance = Vector3.Distance(transform.position, player.transform.position);
        return distance <= detectionRange;
    }
    public bool PlayerInAtkRange()
    {
        float distance = Vector3.Distance(transform.position, player.transform.position);
        return distance <= attackRange;
    }
    public bool CanAttack()
    {
        if(!(currentState is Attacking) && !(currentState is Chasing)) return false;
        float dis = Vector3.Distance(transform.position, player.transform.position);
        return Time.time >= lastATtime + attackCd && dis <= attackRange;
    }
    public void EAttacking()
    {
        if (weaponManager && weaponManager.CanShootNow())
        {
            weaponManager.Shoot();
            lastATtime = Time.time;
        }
        else
        {
            MeleeAttack();
            lastATtime = Time.time;
        }
    }
    public void MaintainAtkDistance()
    {
        if (!player) return;
        float distance = Vector3.Distance(transform.position, player.transform.position);

        Vector3 dirToPlayer = (player.transform.position - transform.position).normalized;
        Vector3 idealPos = player.transform.position - dirToPlayer * preferredAtkDistance;
        if (distance < minAtkDistance)
        {
            // Move backward
            Vector3 dirAwayFromPlayer = -dirToPlayer;
            Vector3 targetPos = transform.position + dirAwayFromPlayer * (minAtkDistance - distance + 1f);
            MoveTo(targetPos, 3f);
        }
        else if (distance > maxAtkDistance)
        {
            // Move closer
            MoveTo(idealPos, 3f);
        }
        else
        {
            MoveTo(idealPos, 2f);
        }
    }
    public void MeleeAttack()
    {
        // Melee attack logic to be implemented
    }
    public void RotateTowardsPl()
    {
        if (!player) return;
        Vector3 dirToPl = player.transform.position - transform.position;
        dirToPl.y = 0f;

        if(dirToPl != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(dirToPl);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 5f * Time.deltaTime);
        }
    }
    public void TakeDamage(float damage, string hitPoint)
    {
        if (hitPoint == "weakPoint" && !isBroken)
        {
            weakPointHealth -= damage;
            if (weakPointHealth <= 0f)
            {
                isBroken = true;
                WeaknessBreak();
            }
        }
        else if (hitPoint == "enemyBody" && !isBroken)
        {
            health -= damage * 0.1f; // -90% damage
        }
        else
        {
            Debug.Log("Broken Enemy took " + damage + " damage.");
            health -= damage;
        }
        if (health <= 0f)
        {
            Die();
        }
        
        _hp.UpdateHP(maxHealth, weakPointHealth + health);
    }
    public void WeaknessBreak()
    {
        isAttacking = false;
        //play weak point break reaction animation
        brokenDisplay.enabled = true;
        StartCoroutine(ResumeAttackAfterDelay(1.5f));
    }
    IEnumerator ResumeAttackAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        isAttacking = true;
    }
    public bool isHiding()
    {
        return !isScaled && health <= maxHealth * 0.5f;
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
        this.gameObject.SetActive(false);
        if(brokenDisplay != null)
        {
            brokenDisplay.enabled = false;
        }
    }
    public void ScaleUp(float scaleMultiplier)
    {
        if (isScaled) return;
        if (currentState is Attacking) SwitchState(new Chasing());
        if (!agent && agent.enabled) agent.enabled = false;
        Vector3 originalPos = transform.position;
        transform.localScale = originalScale * scaleMultiplier;

        if (enemyCollider)
        {
            float newHeight = originalColHeight * scaleMultiplier;
            float heightOffset = (newHeight - originalColHeight) / 2f;
            transform.position = new Vector3(originalPos.x, originalPos.y + heightOffset, originalPos.z);

            enemyCollider.height = newHeight;
            enemyCollider.center = new Vector3(0, originalCenterY * scaleMultiplier, 0);
        }
        isScaled = true;

        agent.enabled = true;
        agent.Warp(transform.position);
    }
    public void ScaleDown()
    {
        if (!isScaled) return;
        if (!agent && agent.enabled) agent.enabled = false;
        Vector3 originalPos = transform.position;
        transform.localScale = originalScale;

        if (enemyCollider)
        {
            float heightOffset = (originalColHeight - enemyCollider.height) / 2f;
            transform.position = new Vector3(originalPos.x, originalPos.y + heightOffset, originalPos.z);

            enemyCollider.height = originalColHeight;
            enemyCollider.center = new Vector3(0, originalCenterY, 0);
        }
        isScaled = false;
        
        agent.enabled = true;
        agent.Warp(transform.position);
    }
    public void ResetEnemy()
    {
        health = maxHealth;
        transform.position = initialGuardPos;
        transform.localScale = originalScale;
        SwitchState(new Guarding());
        this.gameObject.SetActive(true);
        if (brokenDisplay) brokenDisplay.enabled = false;
    }
    void OnDrawGizmos()
    {
        Gizmos.color = new Color(1, 0, 0, 0.3f);
        Gizmos.DrawSphere(transform.position, detectionRange);

        bool playerInRange = PlayerInDtcRange();
        Gizmos.color = playerInRange ? Color.green : Color.red;
        Gizmos.DrawLine(transform.position, player.transform.position);
    }
}
