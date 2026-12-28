using UnityEngine;

public class ConsumablePickUP : MonoBehaviour
{
    [SerializeField] private int consumableIndex;
    [SerializeField] private int amount = 1;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Something entered pickup: " + other.name);

        if (!other.CompareTag("Player"))
        {
            Debug.Log("Not the Player tag!");
            return;
        }

        ConsumablesInventory inventory = other.GetComponentInParent<ConsumablesInventory>();

        if (inventory == null)
        {
            Debug.LogError("Player has no ConsumablesInventory!");
            return;
        }

        Debug.Log("Giving consumable index: " + consumableIndex);

        inventory.AddConsumable(consumableIndex, amount);

        Debug.Log("Pickup successful!");

        Destroy(gameObject);
    }
}
