using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RocketLauncherUI : MonoBehaviour
{
    [Header("Shot Indicators")]
    [SerializeField] private Image[] shotImages;
    [Header("Ammo Text")]
    [SerializeField] private TMP_Text ammoText;

    public void UpdateAmmo(int currentAmmo)
    {

        for (int i = 0; i < shotImages.Length; i++)
        {
            // Show available shots, hide used shots.
            shotImages[i].enabled = i < currentAmmo;
        }
    }
    public void UpdateReserveAmmo(int reserveAmmo)
    {
        ammoText.text = reserveAmmo.ToString();
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
