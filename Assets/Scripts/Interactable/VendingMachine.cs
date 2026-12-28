using UnityEngine;

public class VendingMachine : MonoBehaviour
{

    [Header("Weapon Pool")]
    [SerializeField] private GameObject[] weaponPrefabs;

    [Header("Spawn Settings")]
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float ejectForce = 5f;
    [SerializeField] private float upwardForce = 2f;

    private PlayerController player;

    public void DispenseRandomWeapon()
    {
        if (weaponPrefabs.Length == 0)
            return;

        int randomIndex = Random.Range(0, weaponPrefabs.Length);

        GameObject selectedWeapon = weaponPrefabs[randomIndex];

        GameObject weapon = Instantiate(
            selectedWeapon,
            spawnPoint.position,
            spawnPoint.rotation
        );

        Rigidbody rb = weapon.GetComponent<Rigidbody>();

        if (rb != null)
        {
            Vector3 force =
                spawnPoint.forward * ejectForce +
                spawnPoint.up * upwardForce;

            rb.AddForce(force, ForceMode.Impulse);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerController controller =
            other.GetComponent<PlayerController>();

        if (controller != null)
        {
            player = controller;
            player.SetVendingMachine(this);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        PlayerController controller =
            other.GetComponent<PlayerController>();

        if (controller != null)
        {
            controller.ClearVendingMachine(this);
        }
    }
}
