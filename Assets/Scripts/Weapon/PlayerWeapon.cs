using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class PlayerWeapon : WeaponManager
{
    [Header("Sepcial Fire")]
    public GameObject specBulletPrefab;
    public float specFireCd = 4.5f;
    public Image _SpecCd;
    private float lastSpecFireTime = 0f;

    [Header("UI")]
    public TextMeshProUGUI ammoDisplay;
    public TextMeshProUGUI reloadDisplay;
    protected override void Awake()
    {
        base.Awake();
        reloadDisplay.enabled = false;
    }
    protected override void Update()
    {
        base.Update();
        // Special Shoot
        if (Input.GetKeyDown(KeyCode.Mouse1)
            && Time.time >= lastSpecFireTime + specFireCd
            && !isReloading)
        {
            SpecialShoot();
            lastSpecFireTime = Time.time;
        }

        if (Input.GetKeyDown(KeyCode.R) && bulletsLeft < magazineSize && !isReloading)
        {
            Reload();
        }

        UpdateAmmoDisplay();
        UpdateSpecCd();
    }
    protected override bool CanShoot()
    {
        return Input.GetKey(KeyCode.Mouse0);
    }
    public override void Shoot()
    {
        bulletsLeft--;
        GameObject bullet = Instantiate(bulletPrefabs, bulletSpawn.position, bulletSpawn.rotation);
        bullet.GetComponent<Rigidbody>().AddForce(bulletSpawn.forward.normalized * bulletVelocity, ForceMode.Impulse);
        bullet.tag = "Bullet";
        BulletManager bulletManager = bullet.GetComponent<BulletManager>();
        bulletManager.owner = BulletOwner.Player;
        StartCoroutine(DestroyBulletAfterTime(bullet, bulletPrefabLifetime));
    }
    public void SpecialShoot()
    {
        GameObject specBullet = Instantiate(specBulletPrefab, bulletSpawn.position, bulletSpawn.rotation); //using same spawn position
        specBullet.GetComponent<Rigidbody>().AddForce(bulletSpawn.forward.normalized * bulletVelocity, ForceMode.Impulse);
        specBullet.tag = "SpecialBullet";
        BulletManager bulletManager = specBullet.GetComponent<BulletManager>();
        bulletManager.owner = BulletOwner.Player;
        StartCoroutine(DestroyBulletAfterTime(specBullet, bulletPrefabLifetime));
    }
    public void UpdateSpecCd()
    {
        if(lastSpecFireTime <= 0)
        {
            _SpecCd.fillAmount = 1f;
            return;
        }
        float remainingSCd = lastSpecFireTime + specFireCd - Time.time;
        _SpecCd.fillAmount = remainingSCd > 0 ? remainingSCd / specFireCd : 1f;
    }
    public override void Reload()
    {
        base.Reload();
        reloadDisplay.enabled = true;
    }
    protected override void ReloadCompleted()
    {
        base.ReloadCompleted();
        reloadDisplay.enabled = false;
        UpdateAmmoDisplay();
    }
    private void UpdateAmmoDisplay()
    {
        ammoDisplay.text = bulletsLeft + "/" + magazineSize;
    }
    public override void ResetWeapon()
    {
        base.ResetWeapon();
        lastSpecFireTime = 0f;
        ammoDisplay.enabled = true;
        _SpecCd.enabled = true;
        reloadDisplay.enabled = false;
        UpdateAmmoDisplay();
        StopAllCoroutines();
        isReloading = false;
    }
}
