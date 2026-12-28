using UnityEngine;

public class Rifle : Weapons
{
    public override void Shoot()
    {

        if (ammoCount <= 0)
            return;
        ApplyRecoil();
        ammoCount--;
        PerformRayCast();
    }
}
