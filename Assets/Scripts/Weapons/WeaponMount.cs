using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class WeaponMount : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform playerBody;

    [Header("Mount Settings")]
    [SerializeField] private float mountDistance = 1.5f;
    [SerializeField] private float mountSpeed = 10f;
    [SerializeField] private float tiltAngle = 8f;
    [SerializeField] private LayerMask mountableLayers;
    private float currentTiltAngle;

    private InputAction mountAction;

    private bool canMount;
    private bool isMounted;
    private bool isTransitioning;

    private Quaternion originalRotation;
    private Coroutine mountCoroutine;

    private void Awake()
    {
        originalRotation = playerBody.localRotation;
    }

    private void OnEnable()
    {
        mountAction = playerInput.actions["Mount"];
        mountAction.performed += OnMount;
    }

    private void OnDisable()
    {
        if (mountAction != null)
            mountAction.performed -= OnMount;
    }

    private void Update()
    {
        if (!isTransitioning)
            CheckForMountableSurface();
    }

    private void CheckForMountableSurface()
    {
        canMount = false;

        if (Physics.Raycast(
            playerCamera.transform.position,
            playerCamera.transform.forward,
            out RaycastHit hit,
            mountDistance,
            mountableLayers))
        {
            // Only allow vertical surfaces.
            if (Mathf.Abs(hit.normal.y) > 0.3f)
                return;

            // Determine tilt direction.
            float side = Vector3.Dot(
                playerBody.right,
                -hit.normal
            );

            currentTiltAngle = side > 0f ? -tiltAngle : tiltAngle;

            canMount = true;
        }
    }

    private void OnMount(InputAction.CallbackContext context)
    {
        if (isTransitioning)
            return;

        if (isMounted)
            Unmount();
        else if (canMount)
            Mount();
    }

    private void Mount()
    {
        isMounted = true;

        originalRotation = playerBody.localRotation;

        Quaternion targetRotation =
            originalRotation * Quaternion.Euler(0f, 0f, currentTiltAngle);

        StartTransition(targetRotation);
    }

    private void Unmount()
    {
        isMounted = false;
        StartTransition(originalRotation);
    }

    private void StartTransition(Quaternion targetRotation)
    {
        if (mountCoroutine != null)
            StopCoroutine(mountCoroutine);

        mountCoroutine = StartCoroutine(RotatePlayer(targetRotation));
    }

    private IEnumerator RotatePlayer(Quaternion targetRotation)
    {
        isTransitioning = true;

        while (Quaternion.Angle(
            playerBody.localRotation, targetRotation) > 0.1f)
        {
            playerBody.localRotation = Quaternion.Slerp(
                playerBody.localRotation,
                targetRotation,
                Time.deltaTime * mountSpeed
            );

            yield return null;
        }

        playerBody.localRotation = targetRotation;

        isTransitioning = false;
        mountCoroutine = null;
    }
}