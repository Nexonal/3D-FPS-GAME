using UnityEngine;
using UnityEngine.InputSystem;

public class Grapple : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private CharacterController controller;
    [SerializeField] private Camera playerCamera;
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private LineRenderer grappleLine;

    [Header("Grapple Settings")]
    [SerializeField] private float maxGrappleDistance = 30f;
    [SerializeField] private float grappleSpeed = 20f;
    [SerializeField] private float stopDistance = 2f;
    [SerializeField] private LayerMask grappleLayers;

    [SerializeField] private Transform grappleShootPoint;

    private InputAction grappleAction;

    private Vector3 grapplePoint;
    private bool isGrappling;


    private void Awake()
    {
        grappleAction = playerInput.actions["Grapple"];

        grappleLine.enabled = false;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        // Start grappling
        if (grappleAction.WasPressedThisFrame())
        {
            StartGrapple();
        }

        // Stop when the button is released
        if (!grappleAction.IsPressed())
        {
            StopGrapple();
        }

        if (isGrappling)
        {
            PullPlayer();
            UpdateGrappleLine();
        }
    }

    private void StartGrapple()
    {
        Ray ray = playerCamera.ViewportPointToRay(
    new Vector3(0.5f, 0.5f, 0f)
);

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            maxGrappleDistance,
            grappleLayers))
        {
            grapplePoint = hit.point;
            isGrappling = true;

            grappleLine.enabled = true;
        }
    }

    private void PullPlayer()
    {
        Vector3 direction =
            (grapplePoint - transform.position).normalized;

        float distance =
            Vector3.Distance(transform.position, grapplePoint);

        if (distance <= stopDistance)
        {
            StopGrapple();
            return;
        }

        controller.Move(direction * grappleSpeed * Time.deltaTime);
    }

    private void UpdateGrappleLine()
    {
        grappleLine.SetPosition(0, grappleShootPoint.position);
        grappleLine.SetPosition(1, grapplePoint);
    }

    private void StopGrapple()
    {
        isGrappling = false;

        grappleLine.enabled = false;
    }

}

