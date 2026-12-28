using UnityEngine;

public class RayCastWeapons:Weapons
{
    public override void Shoot()
    {
        if (Time.time >= nextTimeToFire)
        {
            nextTimeToFire = Time.time + weaponData.fireRate;
            Debug.Log(weaponData.weaponName + " fired!");
            PerformRayCast();
            ammoCount -= 1;
        }
    }
}
