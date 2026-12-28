
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class WeaponPickUp : MonoBehaviour
{
    [Header("Weapon Settings")]
    [SerializeField] private WeaponData weaponData;
    [SerializeField] private int startingAmmo = 30;

    [Header("Pickup UI")]
    [SerializeField] private GameObject pickupPrompt;
    [SerializeField] private TMP_Text pickupText;

    private bool playerInRange;

    private WeaponInventory playerInventory;
    private InputAction interact;

    private DroppedWeapon droppedWeapon;

    private void Awake()
    {
        droppedWeapon = GetComponent<DroppedWeapon>();

        // If this is a dropped weapon, use its saved weapon data.
        if (droppedWeapon != null)
        {
            weaponData = droppedWeapon.weaponData;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInventory = other.GetComponentInParent<WeaponInventory>();

        PlayerInput playerInput = other.GetComponentInParent<PlayerInput>();

        if (playerInput != null)
        {
            interact = playerInput.actions.FindAction("Interact");
        }

        playerInRange = playerInventory != null && interact != null;

        if (playerInRange && pickupText != null && weaponData != null)
        {
            pickupText.text = "[E] Pick Up " + weaponData.name;
        }

        // Show prompt
        if (pickupPrompt != null)
        {
            pickupPrompt.SetActive(playerInRange);
        }

        Debug.Log("Player entered weapon pickup range.");
    }

    private void Update()
    {
        if (!playerInRange || interact == null)
            return;

        if (interact.WasPressedThisFrame())
        {
            PickupWeapon();
        }
    }

    private void PickupWeapon()
    {
        if (playerInventory == null || weaponData == null)
            return;

        bool added;

        if (droppedWeapon != null)
        {
            // Restore the dropped weapon's saved ammo.
            added = playerInventory.AddWeapon(
                weaponData,
                droppedWeapon.currentAmmo,
                droppedWeapon.reserveAmmo
            );
        }
        else
        {
            // Brand-new weapon.
            added = playerInventory.AddWeapon(
                weaponData,
                startingAmmo
            );
        }

        if (added)
        {
            Debug.Log("Picked up: " + weaponData.name);
            Destroy(gameObject);
        }
        else
        {
            Debug.Log("Weapon inventory is full!");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player"))
            return;

        playerInRange = false;
        playerInventory = null;
        interact = null;

        if (pickupPrompt != null)
        {
            pickupPrompt.SetActive(false);
        }
        Debug.Log("Player left weapon pickup range.");
    }
}
