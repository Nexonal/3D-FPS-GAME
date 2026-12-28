using UnityEngine;

public class DroppedWeapon : MonoBehaviour
{
    public WeaponData weaponData;

    public int currentAmmo;
    public int reserveAmmo;

    public void Initialize(WeaponData data, int ammo, int reserve)
    {
        weaponData = data;

        currentAmmo = ammo;
        reserveAmmo = reserve;

        Debug.Log($"Dropped {data.name} | Current: {currentAmmo} | Reserve: {reserveAmmo}");
    }

}
