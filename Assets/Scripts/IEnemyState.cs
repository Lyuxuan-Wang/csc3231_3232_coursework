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
    private Vector3 guardPosition;
    public void Enter(EnemyManager enemy)
    {  
        Debug.Log("Entering Guarding State");
        this.enemy = enemy;
        guardPosition = enemy.transform.position;
    }
    public void UpdateState()
    {
        if (Vector3.Distance(enemy.transform.position, guardPosition) > 0.1f && !enemy.agent.hasPath)
        {
            Debug.Log("Enemy returning to guard position");
            enemy.MoveTo(guardPosition, 3f);
        }
        if (enemy.isHiding())
        {
            Debug.Log("Enemy low health, switching to Hiding");
            enemy.SwitchState(new Hiding());
        }
        else if (enemy.PlayerInRange() && !enemy.isHiding())
        {
            Debug.Log("Player detected, switching to Chasing");
            enemy.SwitchState(new Chasing());
        }
    }
    public void Exit(){}
}

public class Chasing : IEnemyState
{
    private EnemyManager enemy;
    private float chaseSpeed = 5f;
    private float attackRange = 2f;
    private Vector3 lastKnownPlayerPosition;
    public void Enter(EnemyManager enemy)
    {
        Debug.Log("Entering Chasing State");
        this.enemy = enemy;
    }
    public void UpdateState()
    {
        if (enemy.player == null)
        {
            Debug.Log("No player found, switching to Guarding");
            enemy.SwitchState(new Guarding());
            return;
        }
        if(Vector3.Distance(enemy.player.transform.position, lastKnownPlayerPosition) > 0.5f)
        {
            enemy.MoveTo(enemy.player.transform.position, chaseSpeed);
            lastKnownPlayerPosition = enemy.player.transform.position;
        }
        if (enemy.isHiding())
        {
            Debug.Log("Enemy low health, switching to Hiding");
            enemy.SwitchState(new Hiding());
        }
        else if (Vector3.Distance(enemy.transform.position, enemy.player.transform.position) < attackRange)
        {
            Debug.Log("Player within attack range, switching to Attacking");
            enemy.SwitchState(new Attacking());
        }
        else if (!enemy.PlayerInRange())
        {
            Debug.Log("Player out of range, switching to Guarding");
            enemy.SwitchState(new Guarding());
        }
    }
    public void Exit() { Debug.Log("Exiting Chasing State"); }
}

public class Attacking : IEnemyState
{
    private EnemyManager enemy;
    private float attackCooldown = 1.5f;
    private float lastAttackTime = 0f;
    private Coroutine currentCoroutine;
    public void Enter(EnemyManager enemy)
    {
        Debug.Log("Entering Attacking State");
        this.enemy = enemy;
        lastAttackTime = Time.time;
        enemy.isAttacking = true;
    }

    public void UpdateState()
    {
        if (enemy.player == null)
        {
            Debug.Log("No player found, switching to Guarding");
            enemy.SwitchState(new Guarding());
            return;
        }

        if (!enemy.isAttacking)
        {
            Debug.Log("Enemy not ready to attack, waiting...");
            if (currentCoroutine == null)
            {
                currentCoroutine = enemy.StartCoroutine(WaitToResumeAttack());
            }
            return;
        }

        if (Time.time >= lastAttackTime + attackCooldown)
        {
            Debug.Log("Enemy Attacking Player");
            enemy.Attacking();
            lastAttackTime = Time.time;
        }

        if (!enemy.PlayerInRange())
        {
            Debug.Log("Player out of range, switching to Guarding");
            enemy.SwitchState(new Guarding());
        }
        else if (enemy.isHiding())
        {
            Debug.Log("Enemy low health, switching to Hiding");
            enemy.SwitchState(new Hiding());
        }
    }
    IEnumerator WaitToResumeAttack()
    {
        Debug.Log("Enemy waiting to resume attack...");
        float timeout = 5f;
        float timer = 0f;
        Debug.Log("Starting attack wait coroutine");
        while (!enemy.isAttacking && timer < timeout)
        {
            timer += Time.deltaTime;
            yield return null;
        }
        if(timer >= timeout)
        {
            Debug.Log("Attack wait timeout reached, resuming attack");
            enemy.SwitchState(new Chasing());
        }
        currentCoroutine = null;
    }

    public void Exit()
    {
        Debug.Log("Exiting Attacking State");
        enemy.isAttacking = false;
        enemy.agent.isStopped = false;
        if (currentCoroutine != null)
        {
            Debug.Log("Stopping attack wait coroutine");
            enemy.StopCoroutine(currentCoroutine);
        }
    }
}

public class Hiding : IEnemyState
{
    private EnemyManager enemy;
    private float healthRate = 2f;
    private ObstacleManager currentObstacle;
    public void Enter(EnemyManager enemy)
    {
        Debug.Log("Entering Hiding State");
        this.enemy = enemy;
        currentObstacle = enemy.FindNearestObstaclePoint();

        if(enemy.agent != null && !enemy.agent.isStopped)
        {
            Debug.Log("Stopping enemy agent for hiding");
            enemy.agent.isStopped = true;
        }
    }

    public void UpdateState()
    {
        if (currentObstacle == null)
        {
            Debug.Log("No obstacle found, switching to Guarding");
            enemy.SwitchState(new Guarding());
            return;
        }
        Debug.Log("Enemy Hiding and Healing");
        enemy.MoveTo(currentObstacle.transform.position, 4f);

        if (Vector3.Distance(enemy.transform.position, currentObstacle.transform.position) < 1f)
        {
            Debug.Log("Enemy reached obstacle, healing...");
            enemy.Heal(healthRate * Time.deltaTime);
            enemy.navObstacle.enabled = true;
        }
        
        if (!enemy.isHiding())
        {
            Debug.Log("Enemy healed enough, switching to Guarding");
            enemy.SwitchState(new Guarding());
        }
    }
    public void Exit()
    { 
        Debug.Log("Exiting Hiding State");
        enemy.navObstacle.enabled = false; 
    }
}