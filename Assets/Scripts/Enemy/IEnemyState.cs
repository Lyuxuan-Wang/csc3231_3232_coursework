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
        Debug.Log("1.Entering Guarding State");
        this.enemy = enemy;
        isReturningToGuard = false;
    }
    public void UpdateState()
    {
        if (enemy.agent == null || !enemy.agent.enabled || !enemy.agent.isOnNavMesh) return;

        Vector3 initialGuardPos = enemy.GetInitialGuardPos();
        if (Vector3.Distance(enemy.transform.position, initialGuardPos) > 0.3f && !enemy.agent.hasPath && !isReturningToGuard)
        {
            //Debug.Log("2.Enemy returning to guard position");
            enemy.MoveTo(initialGuardPos, 3f);
            isReturningToGuard = true;
        }

        if (isReturningToGuard && enemy.agent.remainingDistance <= enemy.agent.stoppingDistance) isReturningToGuard = false;

        if (enemy.isHiding())
        {
            Debug.Log("3.Enemy low health, switching to Hiding");
            enemy.SwitchState(new Hiding());
        }
        else if (enemy.PlayerInDtcRange() && !enemy.isHiding())
        {
            Debug.Log("4.Player detected, switching to Chasing");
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
    public void Enter(EnemyManager enemy)
    {
        Debug.Log("5.Entering Chasing State");
        this.enemy = enemy;
    }
    public void UpdateState()
    {
        if (enemy.player == null)
        {
            Debug.Log("6.No player found, switching to Guarding");
            enemy.SwitchState(new Guarding());
            return;
        }
        float currentSpeed = enemy.isScaled ? scaledSpeed : chaseSpeed;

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

        if (enemy.isHiding())
        {
            Debug.Log("7.Enemy low health, switching to Hiding");
            enemy.SwitchState(new Hiding());
        }
        else if (enemy.PlayerInAtkRange() && !enemy.isScaled)
        {
            Debug.Log("8.Player within attack range, switching to Attacking");
            enemy.SwitchState(new Attacking());
        }
        else if (!enemy.PlayerInDtcRange())
        {
            Debug.Log("9.Player out of detection range, switching to Guarding");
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
    public void Enter(EnemyManager enemy)
    {
        Debug.Log("10.Entering Attacking State");
        this.enemy = enemy;
        lastAttackTime = Time.time;
        enemy.isAttacking = true;
    }

    public void UpdateState()
    {
        if (enemy.isScaled)
        {
            Debug.Log("11.1 Enemy is scaled, exit Attacking");
            enemy.SwitchState(new Chasing());
            return;
        }
        if (enemy.player == null)
        {
            Debug.Log("11.No player found, switching to Guarding");
            enemy.SwitchState(new Guarding());
            return;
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
            Debug.Log("12.Enemy Attacking Player");
            enemy.EAttacking();
            lastAttackTime = Time.time;
        }
        enemy.RotateTowardsPl();

        if (!enemy.PlayerInAtkRange() && enemy.PlayerInDtcRange())
        {
            Debug.Log("13.Player out of attack range, switching to Chasing");
            enemy.SwitchState(new Chasing());
        }

        if (!enemy.PlayerInDtcRange())
        {
            Debug.Log("13.Player out of detection range, switching to Guarding");
            enemy.SwitchState(new Guarding());
        }
        else if (enemy.isHiding())
        {
            Debug.Log("14.Enemy low health, switching to Hiding");
            enemy.SwitchState(new Hiding());
        }
    }
    IEnumerator WaitToResumeAttack()
    {
        float timeout = 5f;
        float timer = 0f;
        Debug.Log("15.Starting attack wait coroutine");
        while (!enemy.isAttacking && timer < timeout)
        {
            timer += Time.deltaTime;
            yield return null;
        }
        if(timer >= timeout)
        {
            Debug.Log("16.Attack wait timeout reached, resuming attack");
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
            Debug.Log("17.Stopping attack wait coroutine");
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
    public void Enter(EnemyManager enemy)
    {
        Debug.Log("18.Entering Hiding State");
        this.enemy = enemy;
        currentObstacle = enemy.FindNearestObstaclePoint();
        if (currentObstacle == null)
        {
            if (enemy.PlayerInDtcRange())
            {
                Debug.Log("19.No obstacle found, switching to Chasing");
                enemy.SwitchState(new Chasing());
            }
            else
            {
                Debug.Log("20.No obstacle found, switching to Guarding");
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
                Debug.Log("21.Enemy reached obstacle and is now hiding");
            }
        }
        else
        {
            enemy.Heal(healthRate * Time.deltaTime);
        }

        if (!enemy.isHiding())
        {
            Debug.Log("22.Enemy healed enough, switching to Guarding");
            enemy.SwitchState(new Guarding());
        }
    }
    public void Exit()
    {
        Debug.Log("23.Exiting Hiding State");

        enemy.navObstacle.enabled = false;
        enemy.agent.enabled = true;
        enemy.agent.isStopped = false;

        hasReachedObstacle = false;
    }
}

