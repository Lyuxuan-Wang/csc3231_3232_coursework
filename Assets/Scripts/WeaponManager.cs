using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class WeaponManager : MonoBehaviour
{
    public GameObject bulletPrefabs;
    public Transform bulletSpawn;
    public float bulletVelocity = 20f;
    public float bulletPrefabLifetime = 2f;
    private float fireRate = 0.3f;
    private float lastFire = 0f;
    void Update()
    {
        //left mouse hold
        if (Input.GetKey(KeyCode.Mouse0) && Time.time >= lastFire + fireRate)
        {
            Shoot();
            lastFire = Time.time;
        }
    }

    public void Shoot()
    {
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
}