using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GumBallGunUI : MonoBehaviour
{
    [Header("Gumball Images (5 slots)")]
    [SerializeField] private Image[] gumballImages;

    [Header("Gumball Colours")]
    [SerializeField] private Color[] gumballColours;

    [Header("Reserve Ammo")]
    [SerializeField] private TMP_Text reserveAmmoText;

    private int currentAmmo;

    private void Start()
    {
        currentAmmo = gumballImages.Length;
        UpdateUI(currentAmmo);
    }

    public void UpdateUI(int ammo)
    {
        currentAmmo = ammo;

        for (int i = 0; i < gumballImages.Length; i++)
        {
            if (i < ammo)
            {
                // Ball still available: show its original colour
                gumballImages[i].color = gumballColours[i];
            }
            else
            {
                // Ball has been fired: turn white
                gumballImages[i].color = Color.white;
            }
        }
    }
    public void UpdateReserveAmmo(int reserveAmmo)
    {
        reserveAmmoText.text = reserveAmmo.ToString();
    }
}
