using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ConsumableUI : MonoBehaviour
{
    [System.Serializable]
    public class ConsumableSlot
    {
        public Image icon;
        public TMP_Text amountText;
        public GameObject selectedHighlight;
    }

    [Header("UI Slots")]
    [SerializeField] private ConsumableSlot[] slots;

    [Header("Inventory")]
    [SerializeField] private ConsumablesInventory inventory;

    private void Start()
    {
        UpdateUI();
    }

    public void UpdateUI()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            int amount = inventory.GetAmount(i);

            slots[i].amountText.text = amount.ToString();

            slots[i].selectedHighlight.SetActive(
                inventory.SelectedConsumable == GetConsumable(i)
            );
        }
    }

    private Comsumables GetConsumable(int index)
    {
        return inventory.GetConsumable(index);
    }
}
