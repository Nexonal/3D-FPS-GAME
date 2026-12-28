using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NanoGunUI : MonoBehaviour
{
    [Header("Shot Indicators")]
    [SerializeField] private Image[] shotImages;

    [Header("Ammo Text")]
    [SerializeField] private TMP_Text ammoText;

    [Header("Freeze Indicator")]
    [SerializeField] private Image freezeIndicator;

    [SerializeField] private Color frozenColor = Color.cyan;
    [SerializeField] private Color releasedColor = Color.white;

    public void UpdateAmmo(int currentAmmo)
    {

        for (int i = 0; i < shotImages.Length; i++)
        {
            // Show available shots, hide used shots.
            shotImages[i].enabled = i < currentAmmo;
        }
    }

    public void UpdateFreezeStatus(bool isFrozen)
    {
        freezeIndicator.color =
            isFrozen ? frozenColor : releasedColor;
    }
    public void UpdateReserveAmmo(int reserveAmmo)
    {
        ammoText.text = reserveAmmo.ToString();
    }
}
