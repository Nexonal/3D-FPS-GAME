using UnityEngine;

public class ConsumablesInventory : MonoBehaviour
{
    [Header("Consumables")]
    [SerializeField] private Comsumables[] consumables;
    [SerializeField] private ConsumableUI consumableUI;

    private int selectedIndex;

    public Comsumables SelectedConsumable =>
        consumables.Length > 0 ? consumables[selectedIndex] : null;

    public void SelectConsumable(int index)
    {
        if (index < 0 || index >= consumables.Length)
            return;

        selectedIndex = index;

        Debug.Log("Selected Consumable: " +
                  consumables[selectedIndex].name);
    }

    public void UseSelectedConsumable(Transform throwPoint)
    {
        Debug.Log("Attempting to use consumable");

        if (SelectedConsumable == null)
        {
            Debug.LogError("No consumable selected!");
            return;
        }

        Debug.Log("Selected: " + SelectedConsumable.name);

        if (SelectedConsumable is Grenade grenade)
        {
            Debug.Log("Grenade detected!");
            grenade.SetThrowPoint(throwPoint);
        }
        else if (SelectedConsumable is JumpPad jumpPad)
        {
            jumpPad.SetThrowPoint(throwPoint);
        }
        SelectedConsumable.Use();
    }

    public void AddConsumable(int index, int amount)
    {
        if (index < 0 || index >= consumables.Length)
            return;

        consumables[index].AddAmount(amount);
        consumableUI?.UpdateUI();
    }

    public int GetAmount(int index)
    {
        if (index < 0 || index >= consumables.Length)
            return 0;

        return consumables[index].CurrentAmount;
    }
    public Comsumables GetConsumable(int index)
    {
        if (index < 0 || index >= consumables.Length)
            return null;

        return consumables[index];
    }
}
