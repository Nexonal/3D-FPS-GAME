using UnityEngine;

public class VoltGun : Weapons
{
    [Header("Volt Settings")]
    [SerializeField] private VoltShotPool voltPool;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float bulletSpeed = 20f;
    [SerializeField] private VoltGunUI voltGunUI;
    public override void Shoot()
    {
        if (ammoCount <= 0)
            return;

        ApplyRecoil();
        PlayShootSound();

        ammoCount--;
        weaponData.currentAmmo = ammoCount;

        VoltShot volt = voltPool.GetVolt();

        volt.transform.position = firePoint.position;
        volt.transform.rotation = firePoint.rotation;

        volt.Launch(firePoint.forward * bulletSpeed);
    }
    public void SetVoltGunUI(VoltGunUI ui)
    {
        voltGunUI = ui;
        voltGunUI.UpdateAmmo(ammoCount, reserveAmmo);



    }
}

