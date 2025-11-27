using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.AI;
using TMPro;

public class BossPoint : MonoBehaviour
{
    public float maxHP = 2000f;
    public float currentHP;
    public BossPointType pointType;
    private BossManager bossManager;
    private PlayerManager playerManager;
    public bool isDestroyed = false;
    public float effectInterval = 2f;
    public ParticleSystem poisonEffect;
    public float poisonDamagePerSecond = 3f;
    public float healAmount = 50f;
    public float platformDisableTime = 5f;

    void Start()
    {
        currentHP = maxHP;
    }
    public void Initialize(BossManager bossRef)
    {
        bossManager = bossRef;
        playerManager = PlayerManager.Instance;
        StartCoroutine(ApplyEffect());
    }
    private IEnumerator ApplyEffect()
    {
        while (!isDestroyed)
        {
            switch (pointType)
            {
                case BossPointType.Poison:
                    playerManager.Health -= poisonDamagePerSecond * effectInterval;
                    playerManager.UpdateHP(playerManager.Health, playerManager.maxHealth);
                    if (poisonEffect != null)
                    {
                        poisonEffect.Play();
                    }
                    break;
                case BossPointType.Heal:
                    bossManager.TakeDamage(-healAmount);
                    bossManager.UpdateHP(bossManager.maxHP, bossManager.currentHP);
                    break;
                case BossPointType.Shield:
                    if(bossManager.currentWPHealth < bossManager.maxWPHealth)
                    {
                        bossManager.currentWPHealth += 10f;
                        bossManager.UpdateWP(bossManager.maxWPHealth, bossManager.currentWPHealth);
                    }
                    break;
                case BossPointType.PlatformAttack:
                    AttackPlatform();
                    break;
            }
            yield return new WaitForSeconds(effectInterval);
        }
    }
    private void AttackPlatform()
    {
        if(!playerManager) return;

    }

    public void TakeDamage(float damage)
    {
        if (isDestroyed) return;
        currentHP -= damage;
        if (currentHP <= 0)
        {
            isDestroyed = true;
            gameObject.SetActive(false);
        }
    }
}
