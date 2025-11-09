using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed;
    private Rigidbody playerRb;
    public Transform orientation;
    float horizontalInput;
    float verticalInput;
    Vector3 moveDirection;
    bool isRespawnLock = false;
    [Header("Ground Check")]
    public float groundDrag;
    public float playerHeight;
    public LayerMask whatIsGround;
    bool grounded;
    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        playerRb.freezeRotation = true;
    }
    void FixedUpdate()
    {
        // ground check
        grounded = Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.2f, whatIsGround);
        if (isRespawnLock)
        {
            if (playerRb != null && playerRb.linearVelocity.magnitude > 0.1f)
            {
                playerRb.linearVelocity = Vector3.zero;
            }
            return;
        }
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");

        bool wantToStop = (Mathf.Abs(horizontalInput) < 0.1f) && (Mathf.Abs(verticalInput) < 0.1f);
        if(grounded && wantToStop)
        {
            playerRb.linearVelocity = new Vector3(0, playerRb.linearVelocity.y, 0);
            return;
        }

        moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;
        playerRb.AddForce(moveDirection.normalized * moveSpeed * 300f, ForceMode.Force);
        SpeedControl();
        // handle drag
        if (grounded)
            playerRb.linearDamping = groundDrag;
        else
            playerRb.linearDamping = 0;
    }

    void SpeedControl()
    {
        Vector3 flatVel = new Vector3(playerRb.linearVelocity.x, 0f, playerRb.linearVelocity.z);

        // limit velocity
        if (flatVel.magnitude > moveSpeed)
        {
            Vector3 limitedVel = flatVel.normalized * moveSpeed;
            playerRb.linearVelocity = new Vector3(limitedVel.x, playerRb.linearVelocity.y, limitedVel.z);
        }
    }

    public void ResetSpeed()
    {
        isRespawnLock = true;
        playerRb = GetComponent<Rigidbody>();
        playerRb.linearVelocity = Vector3.zero;
        playerRb.angularVelocity = Vector3.zero;
        playerRb.Sleep();
        playerRb.linearDamping = 100f;
        StartCoroutine(UnlockRespawnAfterFrame());
    }
    private IEnumerator UnlockRespawnAfterFrame()
    {
        yield return new WaitForFixedUpdate();
        isRespawnLock = false;
        playerRb.WakeUp();
        playerRb.linearDamping = groundDrag;
    }
}
