using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerCamera : MonoBehaviour
{
    public float sensX;
    public float sensY;
    public Transform orientation;
    float xRotation;
    float yRotation;

    [Header("DPI")]
    public float currentDPI = 1000f;
    private const float baseDPI = 1000f;
    private const float dpiStep = 100f;
    private const float minDPI = 200;
    private const float maxDPI = 2000f;
    
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }


    void Update()
    {
        AdjustDPIByKey();

        float actualSensX = sensX * (currentDPI / baseDPI);
        float actualSensY = sensY * (currentDPI / baseDPI);
        // get mouse input
        float mouseX = Input.GetAxis("Mouse X") * actualSensX * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * actualSensY * Time.deltaTime;

        yRotation += mouseX;
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -80f, 80f);

        // rotate cam and orientation
        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
        orientation.rotation = Quaternion.Euler(0, yRotation, 0);

    }

    private void AdjustDPIByKey()
    {
        if (Input.GetKeyDown(KeyCode.Plus) || Input.GetKeyDown(KeyCode.Equals))
        {
            currentDPI += dpiStep;
            currentDPI = Mathf.Clamp(currentDPI, minDPI, maxDPI);
        }

        if (Input.GetKeyDown(KeyCode.Minus))
        {
            currentDPI -= dpiStep;
            currentDPI = Mathf.Clamp(currentDPI, minDPI, maxDPI);
        }
    }
    
    void OnGUI()
    {
        GUIStyle dpiStyle = new GUIStyle();
        dpiStyle.fontSize = 20;
        dpiStyle.normal.textColor = Color.white;

        GUI.Label(new Rect(20, 20, 300, 50), $"Current DPI: {currentDPI}", dpiStyle);
    }
}
