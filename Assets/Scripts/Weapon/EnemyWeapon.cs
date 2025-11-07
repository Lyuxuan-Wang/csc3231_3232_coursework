using UnityEngine;

public class EnemyWeapon : WeaponManager
{
    private EnemyManager _enemyManager;
    [Header("Aiming Settings")]
    public float aimPredictionFactor = 0.6f;
    public float maxAimAngle = 30f;
    public LayerMask obstacleLayers;
    public bool showAimDebug = false;

    private Quaternion initLocalRot;
    protected override void Awake()
    {
        base.Awake();
        _enemyManager = GetComponentInParent<EnemyManager>();

        initLocalRot = transform.localRotation;

        if (obstacleLayers.value == 0) obstacleLayers = ~LayerMask.GetMask("Enemy", "Ignore Raycast");
    }
    protected override void Update()
    {
        base.Update();
        if(_enemyManager && _enemyManager.CanAttack()) UpdateWeaponAim();
    }
    private void UpdateWeaponAim()
    {
        if (!_enemyManager || !_enemyManager.player) return;
        Vector3 playerPos = _enemyManager.player.transform.position;

        AimAtPl(playerPos);
    }
    private void AimAtPl(Vector3 playerPos)
    {
        transform.localRotation = initLocalRot;
        Vector3 dirToPl = transform.parent.InverseTransformDirection(playerPos - transform.position);

        Quaternion targetRotation = Quaternion.LookRotation(dirToPl);
        transform.localRotation = Quaternion.RotateTowards(transform.localRotation, targetRotation, 10f * Time.deltaTime);
    }
    protected override bool CanShoot()
    {
        return _enemyManager && _enemyManager.CanAttack() && HasLineOfSight();
    }
    private bool HasLineOfSight()
    {
        if (!_enemyManager && !_enemyManager.player) return false;
        Vector3 playerPosition = _enemyManager.player.transform.position;
        Vector3 directionToPlayer = (playerPosition - bulletSpawn.position).normalized;
        float distanceToPlayer = Vector3.Distance(bulletSpawn.position, playerPosition);

        RaycastHit hit;
        if (Physics.Raycast(bulletSpawn.position, directionToPlayer, out hit, distanceToPlayer, obstacleLayers))
        {
            if (hit.collider.gameObject != _enemyManager.player)
            {
                if (showAimDebug) Debug.DrawLine(bulletSpawn.position, hit.point, Color.red);
                return false;
            }
        }
        if (showAimDebug) Debug.DrawLine(bulletSpawn.position, hit.point, Color.green);
        return true;
    }
    
    public override void Shoot()
    {
        if (!_enemyManager || !_enemyManager.player)
        {
            base.Shoot();
            return;
        }
        Vector3 predPlayerPos = GetPredPlayerPos();
        Vector3 shootDir = (predPlayerPos - bulletSpawn.position).normalized;

        Vector3 currentForward = bulletSpawn.forward;
        float angle = Vector3.Angle(currentForward, shootDir);

        if (angle > maxAimAngle)
        {
            shootDir = Vector3.RotateTowards(currentForward, shootDir, maxAimAngle * Mathf.Deg2Rad, 0f);
        }

        bulletsLeft--;
        GameObject bullet = Instantiate(bulletPrefabs, bulletSpawn.position, Quaternion.LookRotation(shootDir));
        bullet.GetComponent<Rigidbody>().AddForce(shootDir * bulletVelocity, ForceMode.Impulse);
        BulletManager bulletManager = bullet.GetComponent<BulletManager>();
        bulletManager.owner = BulletOwner.Enemy;

        StartCoroutine(DestroyBulletAfterTime(bullet, bulletPrefabLifetime));

        if (showAimDebug)
        {
            Debug.DrawRay(bulletSpawn.position, shootDir * 10f, Color.blue, 1f);
            Debug.DrawLine(bulletSpawn.position, predPlayerPos, Color.yellow, 1f);
        }
    }
    private Vector3 GetPredPlayerPos()
    {
        if (!_enemyManager.player || !_enemyManager) return bulletSpawn.position + bulletSpawn.forward * 10f;
        GameObject player = _enemyManager.player;
        Vector3 playerPos = player.transform.position;

        Rigidbody plRb = player.GetComponent<Rigidbody>();
        Vector3 playerVel = Vector3.zero;

        if (plRb) playerVel = plRb.linearVelocity;

        float disToPlayer = Vector3.Distance(bulletSpawn.position, playerPos);
        float timeToPlayer = disToPlayer / bulletVelocity;

        Vector3 predPlPos = playerPos + playerVel * timeToPlayer * aimPredictionFactor;
        return predPlPos;
    }
    public override void Reload()
    {
        if (bulletsLeft >= magazineSize) return;
        base.Reload();
    }
}
