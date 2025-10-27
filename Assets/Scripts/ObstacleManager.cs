using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class ObstacleManager : MonoBehaviour
{
    public int hp;
    public Material damagedMaterial;
    public GameObject[] debrisPrefab;
    public float explosionForce;
    public GameObject destroyedObstacle;
    private MeshRenderer meshRenderer;
    private bool isDamaged = false;
    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    public void TakeDamage(int damage)
    {
        hp -= damage;
        if (hp > 0 && !isDamaged)
        {
            isDamaged = true;
            meshRenderer.material = damagedMaterial;
        }

        if (hp <= 0)
        {
            BreakObstacle();
            GetComponent<Collider>().enabled = false;
        }
    }

    void BreakObstacle()
    {
        MeshCollider meshCollider = GetComponent<MeshCollider>();
        if (meshCollider != null)
        {
            meshCollider.enabled = false;
        }
        if (meshRenderer != null)
        {
            meshRenderer.enabled = false;
        }

        foreach (GameObject debrisPrefab in debrisPrefab)
        {
            GameObject debris = Instantiate(debrisPrefab, transform.position, Random.rotation);
            Rigidbody rb = debris.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Vector3 forcedir = (debris.transform.position - transform.position).normalized;
                rb.AddForce(forcedir * explosionForce, ForceMode.Impulse);
            }
        }
        
        if(destroyedObstacle != null)
        {
            Instantiate(destroyedObstacle, transform.position, transform.rotation);
        }
    }

}
