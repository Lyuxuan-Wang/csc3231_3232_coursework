using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
public abstract class WeaponManager : MonoBehaviour
{
    public GameObject bulletPrefabs;
    public Transform bulletSpawn;
    public float bulletVelocity = 20f;
    public float bulletPrefabLifetime = 2f;

    [Header("Normal Fire")]
    public float normalFireCd = 0.7f;
    protected float lastNormalFireTime = 0f;

    [Header("Reload")]
    public float reloadTime;
    public int magazineSize, bulletsLeft;
    public bool isReloading = false;
    protected virtual void Awake()
    {
        bulletsLeft = magazineSize;
    }
    protected virtual void Update()
    {
        // base shooting logic
        if (CanShoot() && Time.time >= lastNormalFireTime + normalFireCd && !isReloading && bulletsLeft > 0)
        {
            Shoot();
            lastNormalFireTime = Time.time;
        }

        if (bulletsLeft <= 0 && !isReloading)
        {
            Reload();
        }
    }

    protected abstract bool CanShoot();
    public bool CanShootNow()
    {
        return CanShoot() && Time.time >= lastNormalFireTime + normalFireCd && !isReloading && bulletsLeft > 0;
    }
    public virtual void Shoot()
    {
        bulletsLeft--;
        GameObject bullet = Instantiate(bulletPrefabs, bulletSpawn.position, bulletSpawn.rotation);
        bullet.GetComponent<Rigidbody>().AddForce(bulletSpawn.forward.normalized * bulletVelocity, ForceMode.Impulse);
        bullet.tag = "Bullet";
        StartCoroutine(DestroyBulletAfterTime(bullet, bulletPrefabLifetime));
    }
    protected IEnumerator DestroyBulletAfterTime(GameObject bullet, float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        Destroy(bullet);
    }
    public virtual void Reload()
    {
        isReloading = true;
        Debug.Log("Reloading...");
        Invoke("ReloadCompleted", reloadTime);
    }
    protected virtual void ReloadCompleted()
    {
        bulletsLeft = magazineSize;
        isReloading = false;
    }

    public virtual void ResetWeapon()
    {
        Debug.Log("Reset Weapon");
        bulletsLeft = magazineSize;
        isReloading = false;
        lastNormalFireTime = 0f;
    }
}