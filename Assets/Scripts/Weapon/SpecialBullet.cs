using UnityEngine;

public class SpecialBullet : MonoBehaviour
{
    public float scaleMultiplier;
    private bool hasTriggered = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;
        Debug.Log($"SpecialBullet hit: {other.name}, tag: {other.tag}, position: {other.transform.position}");

        if ((other.CompareTag("EnemyBody") || other.CompareTag("weakPoint")) && !hasTriggered)
        {
            hasTriggered = true;
            EnemyManager enemyManager = other.GetComponentInParent<EnemyManager>();

            if (enemyManager)
            {
                if (enemyManager.isScaled)
                {
                    enemyManager.ScaleDown();
                    enemyManager.isScaled = false;
                    enemyManager.isStrengthened = false;
                    DialogueManager.Instance.ShowDialog(3f, "Strengthened Enemy has been weakened!");
                }
            }
        }
        else if (other.CompareTag("Box") && !hasTriggered)
        {
            BoxManager boxManager = other.GetComponentInParent<BoxManager>();
            if (!boxManager.isScaled) boxManager.ScaleUp(scaleMultiplier);
            else boxManager.ScaleDown();
        }
        else if (!other.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}
