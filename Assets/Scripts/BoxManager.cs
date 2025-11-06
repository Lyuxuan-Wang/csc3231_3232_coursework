using UnityEngine;
using System.Collections.Generic;

public class BoxManager : MonoBehaviour
{
    public float hp;
    public Material damagedMaterial;
    public GameObject[] debrisPrefab;
    public float repeatDtime;
    public float explosionForce;
    public GameObject hpRecPrefab;
    private MeshRenderer meshRenderer;
    private bool isDamaged = false;
    public UnityEngine.AI.NavMeshObstacle navObstacle;

    private List<GameObject> spawnedDeb = new List<GameObject>();
    private List<GameObject> spawnedHpRec = new List<GameObject>();
    private Material originalMaterial;
    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        originalMaterial = meshRenderer.material;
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
        if (meshCollider != null) meshCollider.enabled = false;
        if (meshRenderer != null) meshRenderer.enabled = false;

        for (int i = 0; i < repeatDtime; i++)
        {
            GameObject debris = Instantiate(debrisPrefab[0], transform.position, Random.rotation);
            spawnedDeb.Add(debris);
            Rigidbody rb = debris.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Vector3 forcedir = (debris.transform.position - transform.position).normalized;
                rb.AddForce(forcedir * explosionForce, ForceMode.Impulse);
            }
        }

        if (hpRecPrefab)
        {
            if(Random.value < 0.5f)
            {
                GameObject hpRec = Instantiate(hpRecPrefab, transform.position, Random.rotation);
                spawnedHpRec.Add(hpRec);
            }
        }
        if (navObstacle != null) navObstacle.enabled = false;
    }
    public void ResetBox()
    {
        foreach (GameObject debris in spawnedDeb)
        {
            if (debris != null) Destroy(debris);
        }
        spawnedDeb.Clear();

        foreach (GameObject hpRec in spawnedHpRec)
        {
            if (hpRec != null) Destroy(hpRec);
        }
        spawnedHpRec.Clear();

        hp = 150;
        isDamaged = false;

        MeshCollider meshCollider = GetComponent<MeshCollider>();
        if (meshCollider != null) meshCollider.enabled = true;
        GetComponent<Collider>().enabled = true;
        if (meshRenderer != null) meshRenderer.enabled = true;
        if (navObstacle != null) navObstacle.enabled = true;
    }
}
