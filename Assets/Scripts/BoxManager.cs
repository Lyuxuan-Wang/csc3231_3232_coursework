using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.AI;

public class BoxManager : MonoBehaviour
{
    [Header("Attributes")]
    public float hp;
    private float initHp;
    public Material damagedMaterial;
    public GameObject[] debrisPrefab;
    public float repeatDtime;
    public float explosionForce;
    public GameObject hpRecPrefab;
    private bool isDamaged = false;
    [Header("Scale")]
    public bool isScaled = false;
    private Vector3 originalScale;
    private Vector3 originalSize;
    private BoxCollider boxCollider;
    private Vector3 originalCenter;

    private List<GameObject> spawnedDeb = new List<GameObject>();
    private List<GameObject> spawnedHpRec = new List<GameObject>();
    private MeshRenderer meshRenderer;
    private Material originalMaterial;
    public NavMeshObstacle navObstacle;
    void Start()
    {
        initHp = hp;
        meshRenderer = GetComponent<MeshRenderer>();
        originalMaterial = meshRenderer.material;
        boxCollider = GetComponent<BoxCollider>();
        // Scale
        originalScale = transform.localScale;
        originalSize = boxCollider.size;
        originalCenter = boxCollider.center;
        isDamaged = false;
    }
    public void ScaleUp(float scaleMultiplier)
    {
        if (isScaled) return;

        Vector3 originalPos = transform.position;
        transform.localScale = originalScale * scaleMultiplier;


        float originalHeight = originalSize.y;
        float scaledHeight = originalHeight * scaleMultiplier;
        float heightOffset = (scaledHeight - originalHeight) / 2f;
        transform.position = new Vector3(originalPos.x, originalPos.y + heightOffset, originalPos.z);
        
        isScaled = true;        
    }
    public void ScaleDown()
    {
        if (!isScaled) return;

        Vector3 originalPos = transform.position;
        transform.localScale = originalScale;
        boxCollider.size = originalSize;
        boxCollider.center = originalCenter;
        meshRenderer.material = originalMaterial;

        float originalHeight = originalSize.y;
        float currentHeight = boxCollider.size.y;
        float heightOffset = (originalHeight - currentHeight) / 2f;
        transform.position = new Vector3(originalPos.x, originalPos.y + heightOffset, originalPos.z);
        isScaled = false;
    }
    public void TakeDamage(float damage)
    {
        if (isScaled) return;
        hp -= damage;
        isDamaged = true;
        if (hp > 0 && isDamaged) meshRenderer.material = damagedMaterial;
        
        if (hp <= 0)
        {
            BreakObstacle();
            boxCollider.enabled = false;
        }
    }

    void BreakObstacle()
    {
        if (meshRenderer != null) meshRenderer.enabled = false;
        if (navObstacle != null) navObstacle.enabled = false;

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

        if (hpRecPrefab && Random.value < 0.4f)
        {
            spawnedHpRec.Add(Instantiate(hpRecPrefab, transform.position, Random.rotation));
        }
        StartCoroutine(DestroyDebrisAfterDelay(3f));
    }
    IEnumerator DestroyDebrisAfterDelay(float duration)
    {
        yield return new WaitForSeconds(duration);
        foreach (GameObject debris in spawnedDeb)
        {
            Destroy(debris);
        }
        spawnedDeb.Clear();
    }
    public void ResetBox()
    {
        spawnedDeb.ForEach(debris => Destroy(debris));
        spawnedHpRec.ForEach(hpRec => Destroy(hpRec));
        spawnedDeb.Clear();
        spawnedHpRec.Clear();

        hp = initHp;
        isScaled = false;

        if(!boxCollider) boxCollider = GetComponent<BoxCollider>();
        boxCollider.enabled = true;
        boxCollider.size = originalSize;
        boxCollider.center = originalCenter;
        if (meshRenderer != null)
        {
            meshRenderer.enabled = true;
            meshRenderer.material = originalMaterial;
        }
        if (navObstacle != null) navObstacle.enabled = true;
        transform.localScale = originalScale;
    }
}
