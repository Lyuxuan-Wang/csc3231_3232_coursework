using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.AI;
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public List<EnemyManager> allEnemies = new List<EnemyManager>();
    public GameObject EnemyPrefab;
    private List<GameObject> spawnedEnemy = new List<GameObject>();
    private Vector3 SharedPlayerPosition;
    private float lastEventCheckTime;
    public float reinforcementProb = 0.1f;
    public float reinforcemenSpawnOffset = 2f;
    public float strengthenProb = 0.2f;
    
    void Awake()
    {
        Instance = this;
        lastEventCheckTime = Time.time;
    }
    public void RegisterEnemy(EnemyManager enemy)
    {
        if (!allEnemies.Contains(enemy))
        {
            allEnemies.Add(enemy);
            Debug.Log($"Registered enemy: {enemy.name}");
        }
    }
    public void OnPlayerDetectedBy(EnemyManager enemy)
    {
        allEnemies.RemoveAll(enemy => enemy == null);

        SharedPlayerPosition = enemy.player.transform.position;
        List<EnemyManager> fellows = new List<EnemyManager>(allEnemies);
        fellows.Remove(enemy);

        fellows.Sort((a, b) =>{
            if (a == null) return 1;
            if (b == null) return -1;
            return Vector3.Distance(a.transform.position, SharedPlayerPosition).CompareTo(
            Vector3.Distance(b.transform.position, SharedPlayerPosition));
        });
        
        int count = Mathf.Min(2, fellows.Count);
        for (int i = 0; i < count; i++)
        {
            fellows[i].ReceiveSignal(SharedPlayerPosition);
        }
    }
    public void EventCheck(char Event, EnemyManager targetEnemy)
    {
        if(targetEnemy.isRf || targetEnemy.isScaled || targetEnemy.onceStrengthened) return;
        if(Event is 'R') TriggerReinforcement(targetEnemy);
        if(Event is 'S') TriggerStrenthen(targetEnemy);
    }
    public void TriggerReinforcement(EnemyManager targetEnemy)
    {
        DialogueManager.Instance.ShowDialog(2f, "Enemy: Request for Reinforcement!");

        Vector3 playerPos = PlayerManager.Instance.transform.position;

        Vector3 spawnPos = FindValidPos(playerPos, 6f, 10f);
        if (spawnPos != Vector3.zero)
        {
            GameObject enemyObj = Instantiate(EnemyPrefab, spawnPos, Random.rotation);
            EnemyManager RFenemy = enemyObj.GetComponent<EnemyManager>();
            RFenemy.isRf = true;
            spawnedEnemy.Add(enemyObj);
        }
        
        StartCoroutine(DestroyREAfterDelay(10f));
        targetEnemy.AddReward(5f);
    }
    IEnumerator DestroyREAfterDelay(float duration)
    {
        yield return new WaitForSeconds(duration);
        foreach (GameObject enemy in spawnedEnemy)
        {
            Destroy(enemy);
        }
        spawnedEnemy.Clear();
    }
    public void TriggerStrenthen(EnemyManager targetEnemy)
    {
        DialogueManager.Instance.ShowDialog(2f, "Enemy: I need more power!");
        if(allEnemies.Count == 0) return;

        float playerHP_Factor = PlayerManager.Instance.Health / PlayerManager.Instance.maxHealth;
        // player has lower hp, the enemies are more likely to be strengthened
        float adjustedProb = strengthenProb * (1 - playerHP_Factor); 

        targetEnemy.ScaleUp(1.5f);
        targetEnemy.isScaled = true;
        targetEnemy.onceStrengthened = true;
        targetEnemy.AddReward(5f);
        
    }
    public float CalculateProb(string targetState, string currentState, EnemyManager enemy)
    {
        if(!enemy.stateValues.ContainsKey(currentState)) enemy.stateValues[currentState] = 0f;
        if(!enemy.stateValues.ContainsKey(targetState)) enemy.stateValues[targetState] = 0f;
        float currentValue = enemy.stateValues[currentState];
        float targetValue = enemy.stateValues[targetState];
        float baseProb = 0.5f;

        float valueDiff = (targetValue - currentValue) * 0.1f;
        return Mathf.Clamp(baseProb + valueDiff, 0.2f, 0.8f);
    }
    private Vector3 FindValidPos(Vector3 center, float min, float max)
    {
        for(int i = 0; i < 20; i++)
        {
            float angel = Random.Range(0,360f);
            float distance = Random.Range(min, max);

            Vector3 direction = new Vector3(Mathf.Cos(angel * Mathf.Deg2Rad), 0, Mathf.Sin(angel * Mathf.Deg2Rad));
            Vector3 candidatePos = center + direction * distance;

            if(NavMesh.SamplePosition(candidatePos, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            {
                if(!Physics.Linecast(center, hit.position, LayerMask.GetMask("Obstacle")))
                {
                    return hit.position;
                }
            }
        }
        return Vector3.zero;
    }
}
