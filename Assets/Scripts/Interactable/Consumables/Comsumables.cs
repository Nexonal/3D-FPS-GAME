using UnityEngine;
using System.Collections;
public abstract class Comsumables : MonoBehaviour
{
    [SerializeField] private int currentAmount = 3;

    public int CurrentAmount => currentAmount;

    public void AddAmount(int amount)
    {
        currentAmount += amount;
    }

    public void Use()
    {
        if (currentAmount <= 0)
        {
            Debug.Log("No consumables left!");
            return;
        }

        UseEffect();
        currentAmount--;
    }

    protected abstract void UseEffect();
}
