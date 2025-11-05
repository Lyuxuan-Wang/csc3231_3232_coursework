using UnityEngine;
using UnityEngine.AI;
using Unity.AI.Navigation;
using System.Collections;
using System.Collections.Generic;
public class ObstacleManager : MonoBehaviour
{
    public float hp;
    public Material damagedMaterial;
    public GameObject[] debrisPrefab;
    public float repeatDtime; 
    public float explosionForce;
    private MeshRenderer meshRenderer;
    private bool isDamaged = false;
    public NavMeshObstacle navObstacle;
    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
    }

    public void TakeDamage(float damage)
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

        for (int i = 0; i < repeatDtime; i++)
        {
            GameObject debris = Instantiate(debrisPrefab[0], transform.position, Random.rotation);
            Rigidbody rb = debris.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Vector3 forcedir = (debris.transform.position - transform.position).normalized;
                rb.AddForce(forcedir * explosionForce, ForceMode.Impulse);
            }
        }
        if (navObstacle != null)
        {
            navObstacle.enabled = false;
        }
    }

}
