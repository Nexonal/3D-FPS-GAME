using UnityEngine;

public class TextFacing : MonoBehaviour
{
    private Transform playerCamera;

    private void Start()
    {
        playerCamera = Camera.main.transform;
    }

    private void LateUpdate()
    {
        if (playerCamera == null)
            return;

        transform.LookAt(transform.position + playerCamera.forward,
                         playerCamera.up);
    }
}
