using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public interface IEnemyState
{
    void Enter(EnemyManager enemy);
    void UpdateState();
    void Exit();
}

public class Guarding: IEnemyState
{
    private EnemyManager enemy;
    private bool isReturningToGuard = false;

    public void Enter(EnemyManager enemy)
    {
        this.enemy = enemy;
        isReturningToGuard = false;
    }
    public void UpdateState()
    {
        if (enemy.agent == null || !enemy.agent.enabled || !enemy.agent.isOnNavMesh) return;

        Vector3 initialGuardPos = enemy.GetInitialGuardPos();
        if (Vector3.Distance(enemy.transform.position, initialGuardPos) > 0.3f && !enemy.agent.hasPath && !isReturningToGuard)
        {
            enemy.MoveTo(initialGuardPos, 3f);
            isReturningToGuard = true;
        }

        if (isReturningToGuard && enemy.agent.remainingDistance <= enemy.agent.stoppingDistance) isReturningToGuard = false;

        if (enemy.isHiding())
        {
            enemy.SwitchState(new Hiding());
        }
        else if (enemy.PlayerInDtcRange() && !enemy.isHiding())
        {
            GameManager.Instance.OnPlayerDetectedBy(enemy);
            DialogueManager.Instance.ShowDialog(3f, "Enemy detected! Target their weakness to take them down faster!");
            enemy.SwitchState(new Chasing());
        }
    }
    public void Exit(){}
}

public class Chasing : IEnemyState
{
    private EnemyManager enemy;
    private float chaseSpeed = 5f;
    private float scaledSpeed = 2.5f;
    private Vector3 lastKnownPlayerPosition;
    private float checkInterval = 10f;
    private float lastCheckTime;
    public void Enter(EnemyManager enemy)
    {
        this.enemy = enemy;
    }
    public void SetTargetPosition(Vector3 position)
    {
        lastKnownPlayerPosition = position;
    }
    public void UpdateState()
    {
        if (enemy.player == null)
        {
            enemy.SwitchState(new Guarding());
            return;
        }
        float currentSpeed = enemy.isScaled ? scaledSpeed : chaseSpeed;

        if (lastKnownPlayerPosition != null) enemy.MoveTo(lastKnownPlayerPosition, currentSpeed);

        if(enemy.PlayerInAtkRange() && !enemy.isScaled)
        {
            enemy.MaintainAtkDistance();
        }
        else
        {
            if(Vector3.Distance(enemy.player.transform.position, lastKnownPlayerPosition) > 0.5f)
            {
                lastKnownPlayerPosition = enemy.player.transform.position;
                enemy.MoveTo(lastKnownPlayerPosition, currentSpeed);
            }
        }
        if(Time.time - lastCheckTime > checkInterval)
        {
            lastCheckTime = Time.time;
            if(Random.value < GameManager.Instance.reinforcementProb) GameManager.Instance.EventCheck('R', enemy);
        }
        
        if (enemy.isHiding())
        {
            DialogueManager.Instance.ShowDialog(3f, "They're weakened! Finished them off quickly!");
            enemy.SwitchState(new Hiding());
        }
        else if (enemy.PlayerInAtkRange() && !enemy.isScaled)
        {
            float attackProb = GameManager.Instance.CalculateProb("Attacking", "Chasing");
            if(Random.value < attackProb) enemy.SwitchState(new Attacking());
        }
        else if (!enemy.PlayerInDtcRange())
        {
            enemy.SwitchState(new Guarding());
        }
    }
    public void Exit() {}
}

public class Attacking : IEnemyState
{
    private EnemyManager enemy;
    private float attackCooldown = 1.5f;
    private float lastAttackTime = 0f;
    private Coroutine currentCoroutine;
    private float lastCheckTime;
    private float checkInterval = 30f;
    public void Enter(EnemyManager enemy)
    {
        this.enemy = enemy;
        lastAttackTime = Time.time;
        enemy.isAttacking = true;
    }

    public void UpdateState()
    {
        if (enemy.isScaled)
        {
            enemy.SwitchState(new Chasing());
            return;
        }
        if (enemy.player == null)
        {
            enemy.SwitchState(new Guarding());
            return;
        }
        if(Time.time - lastCheckTime > checkInterval)
        {
            lastCheckTime = Time.time;
            if(Random.value < GameManager.Instance.strengthenProb) GameManager.Instance.EventCheck('S', enemy);
        }
        if (!enemy.isAttacking)
        {
            if (currentCoroutine == null)
            {
                currentCoroutine = enemy.StartCoroutine(WaitToResumeAttack());
            }
            return;
        }

        enemy.MaintainAtkDistance();

        if (Time.time >= lastAttackTime + attackCooldown)
        {
            enemy.EAttacking();
            lastAttackTime = Time.time;
        }
        enemy.RotateTowardsPl();
        
        if (!enemy.PlayerInAtkRange() && enemy.PlayerInDtcRange())
        {
            enemy.SwitchState(new Chasing());
        }

        if (!enemy.PlayerInDtcRange())
        {
            enemy.SwitchState(new Guarding());
        }
        else if (enemy.isHiding())
        {
            DialogueManager.Instance.ShowDialog(3f, "They're trying to heal! Destroy obstacles to cut off their hiding spots!");
            enemy.SwitchState(new Hiding());
        }
    }
    IEnumerator WaitToResumeAttack()
    {
        float timeout = 5f;
        float timer = 0f;
        while (!enemy.isAttacking && timer < timeout)
        {
            timer += Time.deltaTime;
            yield return null;
        }
        if(timer >= timeout)
        {
            enemy.SwitchState(new Chasing());
        }
        currentCoroutine = null;
    }

    public void Exit()
    {
        enemy.isAttacking = false;
        enemy.agent.isStopped = false;
        if (currentCoroutine != null)
        {
            enemy.StopCoroutine(currentCoroutine);
        }
    }
}

public class Hiding : IEnemyState
{
    private EnemyManager enemy;
    private float healthRate = 5f;
    private ObstacleManager currentObstacle;
    private bool hasReachedObstacle = false;
    private float lastCheckTime;
    private float checkInterval = 30f;
    public void Enter(EnemyManager enemy)
    {
        this.enemy = enemy;
        currentObstacle = enemy.FindNearestObstaclePoint();
        if (currentObstacle == null)
        {
            if (enemy.PlayerInDtcRange())
            {
                enemy.SwitchState(new Chasing());
            }
            else
            {
                enemy.SwitchState(new Guarding());
            }
            return;
        }

        if (enemy.agent != null)
        {
            enemy.agent.enabled = true;
            enemy.agent.isStopped = false;
        }
        if (enemy.navObstacle != null)
        {
            enemy.navObstacle.enabled = false;
        }
    }

    public void UpdateState()
    {
        if (!hasReachedObstacle)
        {
            enemy.MoveTo(currentObstacle.transform.position, 4f);

            if (Vector3.Distance(enemy.transform.position, currentObstacle.transform.position) < 2.5f)
            {
                hasReachedObstacle = true;

                enemy.agent.isStopped = true;
                enemy.agent.enabled = false;

                enemy.enemyRb.isKinematic = false;
                enemy.enemyRb.linearVelocity = Vector3.zero;
                enemy.enemyRb.angularVelocity = Vector3.zero;

                enemy.navObstacle.enabled = true;
            }
        }
        else
        {
            enemy.Heal(healthRate * Time.deltaTime);
            
            if(Time.time - lastCheckTime > checkInterval)
            {
                lastCheckTime = Time.time;
                if(Random.value < GameManager.Instance.reinforcementProb) GameManager.Instance.EventCheck('R', enemy);
            }
        }

        if (!enemy.isHiding())
        {
            enemy.SwitchState(new Guarding());
        }
    }
    public void Exit()
    {
        if(enemy.agent != null && enemy.agent.isOnNavMesh)
        {
            enemy.agent.enabled = true;
            enemy.agent.isStopped = false;
        }
        enemy.navObstacle.enabled = false;
        
        hasReachedObstacle = false;
    }
}

