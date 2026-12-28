
using UnityEngine;
using System.Collections.Generic;

public class WeaponInventory : MonoBehaviour
{
    [SerializeField] private WeaponData[] weapons = new WeaponData[2];

    private class AmmoData
    {
        public int currentAmmo;
        public int reserveAmmo;

        public AmmoData(int current, int reserve)
        {
            currentAmmo = current;
            reserveAmmo = reserve;
        }
    }

    private Dictionary<WeaponData, AmmoData> ammoStorage =
        new Dictionary<WeaponData, AmmoData>();

    public int WeaponCount
    {
        get
        {
            int count = 0;

            foreach (WeaponData weapon in weapons)
            {
                if (weapon != null)
                    count++;
            }

            return count;
        }
    }

    private void Awake()
    {
        foreach (WeaponData weapon in weapons)
        {
            if (weapon == null || ammoStorage.ContainsKey(weapon))
                continue;

            Weapons prefabWeapon =
                weapon.weaponPrefab.GetComponentInChildren<Weapons>();

            if (prefabWeapon != null)
            {
                ammoStorage.Add(
                    weapon,
                    new AmmoData(
                        prefabWeapon.ammoCount,
                        prefabWeapon.reserveAmmo
                    )
                );
            }
        }
    }

    public WeaponData GetWeapon(int index)
    {
        if (index < 0 || index >= weapons.Length)
            return null;

        return weapons[index];
    }

    // New weapon with starting ammo.
    public bool AddWeapon(WeaponData weapon, int startingAmmo)
    {
        if (weapon == null)
            return false;

        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i] == null)
            {
                weapons[i] = weapon;

                ammoStorage[weapon] = new AmmoData(
                    Mathf.Clamp(startingAmmo, 0, weapon.maxAmmo),
                    100 // Replace with your desired starting reserve ammo.
                );

                return true;
            }
        }

        return false;
    }

    // Dropped weapon with saved ammo.
    public bool AddWeapon(
        WeaponData weapon,
        int currentAmmo,
        int reserveAmmo)
    {
        if (weapon == null)
            return false;

        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i] == null)
            {
                weapons[i] = weapon;

                ammoStorage[weapon] = new AmmoData(
                    Mathf.Clamp(currentAmmo, 0, weapon.maxAmmo),
                    Mathf.Max(0, reserveAmmo)
                );

                return true;
            }
        }

        return false;
    }

    public void RemoveWeapon(WeaponData weapon)
    {
        if (weapon == null)
            return;

        for (int i = 0; i < weapons.Length; i++)
        {
            if (weapons[i] == weapon)
            {
                weapons[i] = null;
                ammoStorage.Remove(weapon);
                return;
            }
        }
    }

    public void SaveAmmo(Weapons weapon)
    {
        if (weapon == null || weapon.weaponData == null)
            return;

        ammoStorage[weapon.weaponData] = new AmmoData(
            weapon.ammoCount,
            weapon.reserveAmmo
        );
    }

    public int GetAmmo(WeaponData weapon)
    {
        if (weapon == null)
            return 0;

        return ammoStorage.TryGetValue(weapon, out AmmoData ammo)
            ? ammo.currentAmmo
            : weapon.maxAmmo;
    }

    public int GetReserveAmmo(WeaponData weapon)
    {
        if (weapon == null)
            return 0;

        return ammoStorage.TryGetValue(weapon, out AmmoData ammo)
            ? ammo.reserveAmmo
            : 0;
    }

    public void ResetAllAmmo()
    {
        foreach (WeaponData weapon in weapons)
        {
            if (weapon != null)
            {
                ammoStorage[weapon] = new AmmoData(
                    weapon.maxAmmo,
                    100
                );
            }
        }
    }
}
