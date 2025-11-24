using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed;
    public float acceleration = 10f;
    public float deceleration = 15f;
    private CharacterController characterController;
    public Transform orientation;
    float horizontalInput;
    float verticalInput;
    Vector3 moveDirection;
    Vector3 currentVelocity;
    bool isRespawnLock = false;
    bool grounded;
    void Start()
    {
        characterController = GetComponent<CharacterController>();
    }
    void Update()
    {
        // ground check
        grounded = characterController.isGrounded;
        if (isRespawnLock)
        {
            currentVelocity = Vector3.zero;
            return;
        }

        GetInput();
        HandleMovement();

    }
    void GetInput()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");
    }
    void HandleMovement()
    {
        moveDirection = orientation.forward * verticalInput + orientation.right * horizontalInput;
        moveDirection.y = 0f;

        if (moveDirection.magnitude > 1f) moveDirection.Normalize();

        Vector3 targetVelocity = moveDirection * moveSpeed;

        if(moveDirection.magnitude > 0.1f)
        {
            currentVelocity = Vector3.Lerp(currentVelocity, targetVelocity, acceleration * Time.deltaTime);
        }
        else
        {
            currentVelocity = Vector3.Lerp(currentVelocity, Vector3.zero, deceleration * Time.deltaTime);
        }

        if(!grounded)
        {
            currentVelocity += Physics.gravity * Time.deltaTime;
        }
        else if( currentVelocity.y < 0f )
        {
            currentVelocity.y = -2f;
        }

        characterController.Move(currentVelocity * Time.deltaTime);

        grounded = characterController.isGrounded;

        if(grounded && currentVelocity.y<0) currentVelocity.y = -2f;
    }

    public void ResetSpeed()
    {
        isRespawnLock = true;
        currentVelocity = Vector3.zero;
        StartCoroutine(UnlockRespawnAfterFrame());
    }
    private IEnumerator UnlockRespawnAfterFrame()
    {
        yield return new WaitForFixedUpdate();
        isRespawnLock = false;
    }
}
