using UnityEngine;

public class SpecialBullet : MonoBehaviour
{
    public float scaleMultiplier;
    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;

        if ((other.CompareTag("EnemyBody") || other.CompareTag("weakPoint")) && !hasTriggered)
        {
            hasTriggered = true;
            Transform enemyTf = other.transform.root;
            EnemyManager enemyManager = enemyTf.GetComponent<EnemyManager>();
            if (enemyManager)
            {
                if (!enemyManager.isScaled)
                {
                    enemyManager.ScaleUp(scaleMultiplier);
                    Debug.Log("Enemy scaled up");
                }
                else
                {
                    enemyManager.ScaleDown();
                    Debug.Log("Enemy scaled down");
                }
            }
        }else if(!other.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
        // scale dwon
    }
}
