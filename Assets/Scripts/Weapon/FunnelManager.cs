using UnityEngine;

public class FunnelManager : WeaponManager
{
    private PlayerManager playerManager;

    protected override void Awake()
    {
        base.Awake();
        playerManager = PlayerManager.Instance;
    }

    protected override bool CanShoot()
    {
        return playerManager && Vector3.Distance(transform.position, playerManager.transform.position) > 0;
    }
    public override void Shoot()
    {
        if(!playerManager) return;

        bulletsLeft--;
        Vector3 shootDir = (playerManager.transform.position - bulletSpawn.position).normalized;
        GameObject bullet = Instantiate(bulletPrefabs, bulletSpawn.position, Quaternion.LookRotation(shootDir));
        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        rb.linearVelocity = shootDir * bulletVelocity; // no bullet drop
        BulletManager bulletManager = bullet.GetComponent<BulletManager>();
        bulletManager.owner = BulletOwner.Enemy;

        StartCoroutine(DestroyBulletAfterTime(bullet, bulletPrefabLifetime));
    }
}
