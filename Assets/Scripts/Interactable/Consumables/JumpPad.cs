using UnityEngine;

public class JumpPad : Comsumables
{
    [Header("JumpPad Settings")]
    [SerializeField] private GameObject JumpPadPrefab;
    [SerializeField] private float throwForce = 15f;
    private Transform throwPoint;


    [Header("Jump Settings")]
    [SerializeField] private float jumpForce = 15f;
    [SerializeField] private ForceMode forceMode = ForceMode.VelocityChange;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Something entered the JumpPad: " + other.name);

        // Check for CharacterController in parent hierarchy
        CharacterController character =
            other.GetComponentInParent<CharacterController>();

        if (character != null)
        {
            PlayerController player =
                character.GetComponentInParent<PlayerController>();

            if (player != null)
            {
                Debug.Log("Player detected! Applying jump boost.");

                player.JumpPadBoost(jumpForce);
                return;
            }
        }

        // Otherwise, check for Rigidbody
        Rigidbody rb = other.attachedRigidbody;

        if (rb != null && !rb.isKinematic)
        {
            rb.AddForce(
                Vector3.up * jumpForce,
                ForceMode.VelocityChange
            );
        }
    }
    public void SetThrowPoint(Transform point)
    {
        throwPoint = point;
    }
    protected override void UseEffect()
    {
        if (throwPoint == null || JumpPadPrefab == null)
            return;

        GameObject JumpPad = Instantiate(
            JumpPadPrefab,
            throwPoint.position,
            throwPoint.rotation
        );

        Rigidbody rb = JumpPad.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.AddForce(
                throwPoint.forward * throwForce,
                ForceMode.VelocityChange
            );
        }
    }
}
