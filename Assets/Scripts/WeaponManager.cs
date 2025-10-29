using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
public class WeaponManager : MonoBehaviour
{
    public GameObject bulletPrefabs;
    public Transform bulletSpawn;
    public float bulletVelocity = 20f;
    public float bulletPrefabLifetime = 2f;
    private float fireRate = 0.3f;
    private float lastFire = 0f;
    // Reloading
    public float reloadTime;
    public int magazineSize, bulletsLeft;
    public bool isReloading = false;
    // UI
    public TextMeshProUGUI ammoDisplay;
    public TextMeshProUGUI reloadDisplay;
    void Awake()
    {
        bulletsLeft = magazineSize;
        reloadDisplay.enabled = false;
    }
    void Update()
    {
        //left mouse hold
        if (Input.GetKey(KeyCode.Mouse0) && Time.time >= lastFire + fireRate && !isReloading && bulletsLeft > 0)
        {
            Shoot();
            lastFire = Time.time;
        }

        if (Input.GetKeyDown(KeyCode.R) && bulletsLeft < magazineSize && !isReloading)
        {
            Reload();
        }

        if (bulletsLeft <= 0 && !isReloading)
        {
            Reload();
        }
        // Update ammo display
        if(ammoDisplay != null)
        {
            ammoDisplay.text = bulletsLeft + " / " + magazineSize;
        }
    }

    public void Shoot()
    {
        bulletsLeft--;
        // instantiate bullet
        GameObject bullet = Instantiate(bulletPrefabs, bulletSpawn.position, bulletSpawn.rotation);//Quaternion.identity);
        // shoot bullet forward
        bullet.GetComponent<Rigidbody>().AddForce(bulletSpawn.forward.normalized * bulletVelocity, ForceMode.Impulse);
        // destroy bullet after some time
        StartCoroutine(DestroyBulletAfterTime(bullet, bulletPrefabLifetime));
    }
    IEnumerator DestroyBulletAfterTime(GameObject bullet, float delay)
    {
        yield return new WaitForSeconds(delay);
        Destroy(bullet);
    }
    private void Reload()
    {
        isReloading = true;
        reloadDisplay.enabled = true;
        Debug.Log("Reloading...");
        Invoke("ReloadCompleted", reloadTime);
    }
    private void ReloadCompleted()
    {
        bulletsLeft = magazineSize;
        reloadDisplay.enabled = false;
        isReloading = false;
        Debug.Log("Reloaded");
    }
}