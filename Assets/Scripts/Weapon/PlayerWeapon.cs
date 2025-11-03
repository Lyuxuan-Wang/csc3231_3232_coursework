using UnityEngine;
using TMPro;
public class PlayerWeapon : WeaponManager
{
    [Header("Sepcial Fire")]
    public GameObject specBulletPrefab;
    public float specFireCd = 4.5f;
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
    }
    protected override bool CanShoot()
    {
        return Input.GetKey(KeyCode.Mouse0);
    }
    public void SpecialShoot()
    {
        GameObject specBullet = Instantiate(specBulletPrefab, bulletSpawn.position, bulletSpawn.rotation); //using same spawn position
        specBullet.GetComponent<Rigidbody>().AddForce(bulletSpawn.forward.normalized * bulletVelocity, ForceMode.Impulse);
        StartCoroutine(DestroyBulletAfterTime(specBullet, bulletPrefabLifetime));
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

        reloadDisplay.enabled = false;
        UpdateAmmoDisplay();
    }
}
