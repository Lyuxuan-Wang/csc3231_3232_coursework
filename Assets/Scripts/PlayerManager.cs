using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class PlayerManager : MonoBehaviour
{
    public float Health;
    public float maxHealth = 300f;
    // Respawn
    public Vector3 initPos;
    private WeaponManager weaponManager;
    private EnemyManager enemyManager;
    private bool isDead;
    void Start()
    {
        initPos = this.transform.position;
        ResetPlayer();
    }

    void Update()
    {
        if (Health <= 0) isDead = true;
        if (isDead) ResetPlayer();
    }
    
    public void ResetPlayer()
    {
        // dont reset key collections
        Health = maxHealth;
        isDead = false;

        weaponManager.ResetWeapon();
        enemyManager.ResetEnemy();
        
    }
}
