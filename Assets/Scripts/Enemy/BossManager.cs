using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.AI;
using TMPro;

public enum BossState { Active, Hidden, Stunned, Dead}
public enum BossPointType { Poison, Heal, Shield, PlatformAttack}

public class BossManager : MonoBehaviour
{
    [Header("Boss Status")]
    public float maxHP = 20000f;
    public float currentHP;
    public float maxWPHealth = 3000f;
    public float currentWPHealth;

    public Transform[] funnelPositions;
    public GameObject funnelPrefab;
    public GameObject[] wallPoints;

    public Transform ground;
    public float groundDamagePerSecond = 27f;
    public Material safeGroundMaterial;
    public ParticleSystem deathEffect;

    [Header("State Management")]
    public BossState currentState;
    private bool hasReachedHalfHP = false;
    private bool isWPBroken = false;
    private List<GameObject> activeFunnels = new List<GameObject>();
    private List<BossPoint> activeBossPoints = new List<BossPoint>();
    private PlayerManager playerManager;

    [SerializeField] private Image _wp;
    [SerializeField] private Image _hp;

    void Start()
    {
        currentHP = maxHP;
        UpdateHP(maxHP, currentHP);
        currentWPHealth = maxWPHealth;
        UpdateWP(maxWPHealth, currentWPHealth);

        playerManager = PlayerManager.Instance;
        currentState = BossState.Active;

        StartCoroutine(SummonFunnel());
        //StartCoroutine(GroundDamage());
    }

    void Update()
    {
        switch (currentState)
        {
            case BossState.Active:
                CheckHalfHP();
                break;
            case BossState.Hidden:
                CheckAllPointsDestroyed();
                break;
            case BossState.Stunned:
                break;
        }
    }

    public void TakeDamage(float damage)
    {
        if (currentState == BossState.Dead) return;

        float actualDamage = isWPBroken ? damage : damage * 0.1f;
        currentWPHealth -= damage * 0.5f;
        currentHP = Mathf.Max(currentHP - actualDamage, 0);
        if (currentHP < 0) Die();
        UpdateHP(maxHP, currentHP);
        UpdateWP(maxWPHealth, currentWPHealth);
    }
    public void TakeWPDamage(float damage)
    {
        if (currentState == BossState.Dead) return;

        currentWPHealth = Mathf.Max(currentWPHealth - damage, 0);
        if (currentWPHealth <= 0 && !isWPBroken)
        {
            isWPBroken = true;
            StartCoroutine(ResetWPAfterDelay(10f));
        }
    }
    private IEnumerator ResetWPAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        currentWPHealth = maxWPHealth;
        isWPBroken = false;
        UpdateWP(maxWPHealth, currentWPHealth);
    }
    private void CheckHalfHP()
    {
        if (!hasReachedHalfHP && currentHP <= maxHP / 2)
        {
            hasReachedHalfHP = true;
            EnterHiddenState();
        }
    }
    private void EnterHiddenState()
    {
        currentState = BossState.Hidden;
        //DestroyActiveFunnels();
        gameObject.SetActive(false);
        ActiveWallPoints();
    }
    private void ActiveWallPoints()
    {
        foreach (var point in wallPoints)
        {
            point.SetActive(true);
            BossPoint points = point.GetComponent<BossPoint>();
            if (points != null)
            {
                activeBossPoints.Add(points);
                points.Initialize(this);
            }
        }
    }
    private void CheckAllPointsDestroyed()
    {
        if(activeBossPoints.FindAll(p => !p.isDestroyed).Count == 0)
        {
            ExitHiddenState();
        }
    }
    private void ExitHiddenState()
    {
        currentState = BossState.Stunned;
        gameObject.SetActive(true);
        StartCoroutine(StunRoutine(5f));
    }
    private IEnumerator StunRoutine(float duration)
    {
        yield return new WaitForSeconds(duration);
        currentState = BossState.Active;
        StartCoroutine(SummonFunnel());
    }
    private IEnumerator SummonFunnel()
    {
        while (currentState == BossState.Active)
        {
            DestoryAllFunnels();
            SummonFunnelsAtRandomPositions(5);
            yield return new WaitForSeconds(9f);
        }
    }
    private void SummonFunnelsAtRandomPositions(int count)
    {
        List<int> usedIndices = new List<int>();
        while (usedIndices.Count < count)
        {
            int index = Random.Range(0, funnelPositions.Length);
            if (!usedIndices.Contains(index))
            {
                usedIndices.Add(index);
                GameObject funnel = Instantiate(funnelPrefab, funnelPositions[index].position, Quaternion.identity);
                //GameObject funnel = Instantiate(funnelPrefab, funnelPositions[index].position, funnelPositions[index].rotation);
                activeFunnels.Add(funnel);
            }
        }
    }
    private void DestoryAllFunnels()
    {
        foreach (var funnel in activeFunnels)
        {
            Destroy(funnel);
        }
        activeFunnels.Clear();
    }
    /*private IEnumerator GroundDamage()
    {
        while (currentState != BossState.Dead)
        {
            if (playerManager != null && playerManager.IsOnGround(ground))
            {
                playerManager.TakeDamage(groundDamagePerSecond * Time.deltaTime);
            }
            yield return null;
        }
    }*/
    public void UpdateHP(float maxHP, float currentHP)
    {
        _hp.fillAmount = currentHP / maxHP;
    }
    public void UpdateWP(float maxWPHealth, float currentWPHealth)
    {
        _wp.fillAmount = currentWPHealth / maxWPHealth;
    }
    void Die()
    {
        currentState = BossState.Dead;
        //deathEffect.Play();
        ground.GetComponent<Renderer>().material = safeGroundMaterial;
        Debug.Log("Boss Defeated!");
        DestoryAllFunnels();
        Destroy(gameObject, 2f);
    }
}
