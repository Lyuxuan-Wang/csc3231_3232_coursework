using UnityEngine;
using TMPro;
public class TextBillboard : MonoBehaviour
{
    private Camera mainCamera;
    void Start()
    {
        mainCamera = Camera.main;
    }

    void LateUpdate()
    {
        if(mainCamera != null)
        {
            Vector3 targetDir = mainCamera.transform.position - transform.position;
            targetDir.y = 0;
            transform.rotation = Quaternion.LookRotation(-targetDir);
        }
    }
}
