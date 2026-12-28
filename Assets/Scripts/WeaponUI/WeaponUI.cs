using UnityEngine;

public class WeaponUI : MonoBehaviour
{
    [Header("Weapon Panels")]
    [SerializeField] private GameObject VoltGunUI;
    [SerializeField] private GameObject NanoGunUI;
    [SerializeField] private GameObject BlackHoleUI;
    [SerializeField] private GameObject RayGunUI;
    [SerializeField] private GameObject BallGunUI;
    [SerializeField] private GameObject RocketLauncherUI;
    [SerializeField] private GameObject WaterGunUI;
    private void Start()
    {
        DisableAllWeaponUI();
    }
    private void DisableAllWeaponUI()
    {
        if (VoltGunUI != null)
            VoltGunUI.SetActive(false);

        if (NanoGunUI != null)
            NanoGunUI.SetActive(false);

        if (BlackHoleUI != null)
            BlackHoleUI.SetActive(false);

        if (RayGunUI != null)
            RayGunUI.SetActive(false);

        if (BallGunUI != null)
            BallGunUI.SetActive(false);

        if (RocketLauncherUI != null)
            RocketLauncherUI.SetActive(false);

        if (WaterGunUI != null)
            WaterGunUI.SetActive(false);
    }

    public void UpdateWeaponUI(WeaponData weapon)
    {

        DisableAllWeaponUI();
        if (weapon == null)
            return;

        switch (weapon.weaponName) 
        {
            case "WaterGun":
                WaterGunUI.SetActive(true);
                break;

            case "Nano Gun":
                NanoGunUI.SetActive(true);
                break;

            case "Ball Cannon":
                BallGunUI.SetActive(true);
                break;

            case "RocketLauncher":
                RocketLauncherUI.SetActive(true);
                break;
            case "VoltGun":
                VoltGunUI.SetActive(true);
                break;
            case "LaserPlasmaGun":
                RayGunUI.SetActive(true);
                break;
            case "BlackHoleGun":
                BlackHoleUI.SetActive(true);
                break;
        }

    }





}
