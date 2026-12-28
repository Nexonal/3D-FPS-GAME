using TMPro;
using UnityEngine;

public class VoltGunUI : MonoBehaviour
{

    [Header("Ammo Text")]
    [SerializeField] private TMP_Text ammoText;

    public void UpdateAmmo(int ammo, int reserveAmmo)
    {
        ammoText.text = ammo + " / " + reserveAmmo;
    }



}
