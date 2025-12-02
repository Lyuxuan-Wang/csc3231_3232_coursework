using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.AI;
using TMPro;
public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance { get; private set; }
    private WeaponManager weaponManager;
    
    [Header("Enemy Status")]
    private Vector3 initialGuardPos;
    public float health;
    public float maxHealth;
    public float maxWPHealth;
    public float currentWPtHealth;
    public float detectionRange;
    public bool isAttacking = false;
    public bool isDead = false;
    public IEnemyState currentState;
    public Rigidbody enemyRb;
    public GameObject player;
    [SerializeField] private Image _hp;
    [SerializeField] private Image _wp;
    public NavMeshAgent agent;
    public NavMeshObstacle navObstacle;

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

    [Header("Random Event")]
    public bool isRf = false;
    public bool isStrengthened = false;
    public bool onceStrengthened = false;

    [Header("Reinforcement Learning")]
    public float reward = 0f;
    public float gamma  =0.9f;
    public float learningRate = 0.1f;
    public Dictionary<string, float> stateValues = new Dictionary<string, float>();

    [Header("Spacing")]
    public float minEnemyDis = 1f;

    void Awake()
    {
        Instance = this;
        player = GameObject.FindWithTag("Player");
        agent = GetComponent<NavMeshAgent>();
        navObstacle = GetComponent<NavMeshObstacle>();
        navObstacle.enabled = false;
        enemyRb = GetComponent<Rigidbody>();
        if(enemyRb != null)
        {
            enemyRb.isKinematic = false;
            enemyRb.useGravity = true;
            enemyRb.maxAngularVelocity = 0f;
        }
        weaponManager = GetComponentInChildren<WeaponManager>();
        health = maxHealth;
        currentWPtHealth = maxWPHealth;
        UpdateWP(maxWPHealth, currentWPtHealth);
        UpdateHP(maxHealth, health);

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
        }

        isRf = false;
        isStrengthened = false;
        onceStrengthened = false;

        // Register with GameManager
        if(this.isRf == false) GameManager.Instance.RegisterEnemy(this);
        stateValues.Add("Guarding", 0f);
        stateValues.Add("Chasing", 0f);
        stateValues.Add("Attacking", 0f);
        stateValues.Add("Hiding", 0f);
    }
    void Update()
    {
        if (currentState != null)
        {
            currentState.UpdateState();
        }
        MaintainEnemySpacing();
    }
    public void AddReward(float value)
    {
        reward += value;
        UpdateStateValue(currentState.GetType().Name);
    }
    private void UpdateStateValue(string state)
    {
        if (stateValues.ContainsKey(state))
        {
            float oldValue = stateValues[state];
            stateValues[state] = oldValue + learningRate * (reward + gamma * GetMaxFutureValue() - oldValue);
        }
        reward = 0;
    }
    private float GetMaxFutureValue()
    {
        float max = float.MinValue;
        foreach (var value in stateValues.Values)
        {
            if (value > max) max = value;
        }
        return max;
    }
    
    public void MaintainEnemySpacing()
    {
        if(agent == null || !agent.enabled || !agent.isOnNavMesh) return;
        List<EnemyManager> currentEnemies = new List<EnemyManager>(GameManager.Instance.allEnemies);
        foreach (var other in currentEnemies)
        {
            if(other == null) continue;
            float distance = Vector3.Distance(transform.position, other.transform.position);
            if(other == this || other.currentState is Hiding || distance > minEnemyDis) continue;

            if(distance < minEnemyDis && distance > 0)
            {
                Vector3 pushDir = (transform.position - other.transform.position).normalized;
                Vector3 targetPosition = transform.position + pushDir * (minEnemyDis - distance);
                if(NavMesh.SamplePosition(targetPosition, out NavMeshHit hit, 2f, NavMesh.AllAreas)) agent.SetDestination(hit.position);
            }
            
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
    public void ReceiveSignal(Vector3 playerPos)
    {
        Debug.Log($"Enemy {name} received signal, current state: {currentState.GetType().Name}");
        if (!(currentState is Chasing) && !(currentState is Attacking))
        {
            SwitchState(new Chasing());
            if(currentState is Chasing chasingState)
            {
                chasingState.SetTargetPosition(playerPos);
                Debug.Log($"Switched to Chasing state towards position: {playerPos}");
            }
        }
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
            AddReward(7f);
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
            currentWPtHealth -= damage;
            if (currentWPtHealth <= 0f)
            {
                isBroken = true;
                WeaknessBreak();
            }
            AddReward(-damage * 0.3f);
        }
        else if (hitPoint == "enemyBody" && !isBroken)
        {
            health -= damage * 0.1f; // -90% damage
            currentWPtHealth -= damage * 0.5f;
            AddReward(-damage * 0.1f);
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
        
        UpdateHP(maxHealth, health);
        UpdateWP(maxWPHealth, currentWPtHealth);
    }
    public void WeaknessBreak()
    {
        isAttacking = false;
        //play weak point break reaction animation
        brokenDisplay.enabled = true;
        StartCoroutine(ResumeAttackAfterDelay(1.5f));
    }
    public void UpdateHP(float maxHP, float currentHP)
    {
        _hp.fillAmount = currentHP / maxHP;
    }
    public void UpdateWP(float maxWPHealth, float currentWPHealth)
    {
        _wp.fillAmount = currentWPHealth / maxWPHealth;
    }
    IEnumerator ResumeAttackAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        isAttacking = true;
    }
    public bool isHiding()
    {
        ObstacleManager nearbyObstacle = FindNearestObstaclePoint();
        if(nearbyObstacle != null) return !isScaled && health <= maxHealth * 0.5f;
        else return false;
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
        GameManager.Instance.allEnemies.Remove(this);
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
