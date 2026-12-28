using UnityEngine;

public class Sniper : Weapons
{

    public override void Shoot()
    {
        if (ammoCount <= 0)
            return;
        ApplyRecoil();
        ammoCount--;
        weaponData.currentAmmo = ammoCount;
        PerformRayCast();
    }
}
