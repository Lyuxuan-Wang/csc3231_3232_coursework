using UnityEngine;

public class EnemyWeapon : WeaponManager
{
    private EnemyManager _enemyManager;
    [Header("Aiming Settings")]
    public float aimPredictionFactor = 0.6f;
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
        Vector3 dirToPl = playerPos - transform.position;

        Vector3 localDir = transform.parent.InverseTransformDirection(dirToPl);

        float verticalAngle = Mathf.Atan2(localDir.y, localDir.z) * Mathf.Rad2Deg;

        verticalAngle = Mathf.Clamp(verticalAngle, -45f, 45f);

        transform.localRotation = initLocalRot * Quaternion.Euler(verticalAngle, 0f, 0f);
    }
    protected override bool CanShoot()
    {
        return _enemyManager && _enemyManager.CanAttack() && HasLineOfSight();
    }
    private bool HasLineOfSight()
    {
        if (!_enemyManager && !_enemyManager.player) return false;
        Vector3 playerPosition = _enemyManager.player.transform.position;

        Vector3 rayStart = bulletSpawn.position;
        Vector3 rayEnd = playerPosition;
        float heighDiff = Mathf.Abs(playerPosition.y - rayStart.y);
        if(heighDiff > 2f) rayEnd = playerPosition + Vector3.up * 0.3f;

        Vector3 directionToPlayer = (rayEnd - rayStart).normalized;
        float distanceToPlayer = Vector3.Distance(rayStart, rayEnd);

        RaycastHit hit;
        if (Physics.Raycast(rayStart, directionToPlayer, out hit, distanceToPlayer, obstacleLayers))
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

        bulletsLeft--;
        GameObject bullet = Instantiate(bulletPrefabs, bulletSpawn.position, Quaternion.LookRotation(shootDir));
        bullet.GetComponent<Rigidbody>().AddForce(shootDir * bulletVelocity, ForceMode.Impulse);
        BulletManager bulletManager = bullet.GetComponent<BulletManager>();
        bulletManager.owner = BulletOwner.Enemy;
        bulletManager.SetShooterEnemy(_enemyManager);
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
        Vector3 playerVel = plRb ? plRb.linearVelocity : Vector3.zero;

        // Predict player position based on their movement
        float horizontalDis = Vector3.Distance(
            new Vector3(bulletSpawn.position.x, 0f, bulletSpawn.position.z),
            new Vector3(playerPos.x, 0f, playerPos.z)
        );
        float timeToTarget = horizontalDis / bulletVelocity;
        Vector3 predictedPos = playerPos + playerVel * timeToTarget * aimPredictionFactor;

        // calculate bullet drop using SUVAT equation
        float verticalDrop = 0.5f * 9.81f * Mathf.Pow(timeToTarget, 2);
        Vector3 adjustedTargetPos = predictedPos + Vector3.up * verticalDrop;

        // Random offset to lower hit rate
        float accuracy = 0.8f;
        if(Random.value > accuracy)
        {
            float angleOffset = Random.Range(5f, 15f);
            float randomAngle = Random.Range(5f, 30);

            Vector3 dirToTarget = adjustedTargetPos - bulletSpawn.position;
            Quaternion offsetRot = Quaternion.Euler(0f, randomAngle, 0f) * Quaternion.Euler(angleOffset, 0f, 0f);
            Vector3 offsetDir = offsetRot * dirToTarget.normalized;

            adjustedTargetPos = bulletSpawn.position + offsetDir * dirToTarget.magnitude;
        }
        return adjustedTargetPos;
    }
    public override void Reload()
    {
        if (bulletsLeft >= magazineSize) return;
        base.Reload();
    }

    private void OnDrawGizmos()
{
    if (!showAimDebug || !_enemyManager || !_enemyManager.player) return;
    
    Vector3 predPos = GetPredPlayerPos();
    Gizmos.color = Color.yellow;
    Gizmos.DrawLine(bulletSpawn.position, predPos);
    Gizmos.DrawWireSphere(predPos, 0.3f);
    
    if (HasLineOfSight())
    {
        Gizmos.color = Color.green;
        Gizmos.DrawLine(bulletSpawn.position, _enemyManager.player.transform.position);
    }
    else
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(bulletSpawn.position, _enemyManager.player.transform.position);
    }
}
}
