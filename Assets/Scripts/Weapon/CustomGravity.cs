using UnityEngine;

public class CustomGravity : MonoBehaviour
{
    [Header("Gravity Settings")]
    public float gravityAcceleration = 9.81f;
    private Vector3 gravityForce;
    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
        gravityForce = Vector3.down * gravityAcceleration;
    }
    private void FixedUpdate()
    {
        rb.AddForce(gravityForce, ForceMode.Acceleration);
    }
}
