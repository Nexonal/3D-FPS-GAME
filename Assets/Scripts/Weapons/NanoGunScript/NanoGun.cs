
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class NanoGun : Weapons
{
    [Header("Nano Gun Settings")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float bulletSpeed = 30f;

    [Header("Nano Gun UI")]
    [SerializeField] private NanoGunUI nanoGunUI;

    private List<NanoBullet> activeBullets = new List<NanoBullet>();
    private bool bulletsFrozen;

    private void Update()
    {
        if (Mouse.current != null &&
            Mouse.current.rightButton.wasPressedThisFrame)
        {
            ToggleBullets();
        }

        activeBullets.RemoveAll(bullet => bullet == null);
    }

    public override void Shoot()
    {
        if (ammoCount <= 0 || IsReloading)
            return;

        if (bulletPrefab == null || firePoint == null || weaponData == null)
        {
            Debug.LogError("NanoGun is missing a required reference!");
            return;
        }

        ApplyRecoil();
        PlayShootSound();

        ammoCount--;
        weaponData.currentAmmo = ammoCount;

        Vector3 targetPosition = PerformLaserRayCast();

        Vector3 shootDirection =
            (targetPosition - firePoint.position).normalized;

        GameObject bulletObject = Instantiate(
            bulletPrefab,
            firePoint.position,
            Quaternion.LookRotation(shootDirection)
        );

        NanoBullet bullet = bulletObject.GetComponent<NanoBullet>();

        if (bullet == null)
        {
            Debug.LogError("Bullet prefab is missing NanoBullet component!");
            Destroy(bulletObject);
            return;
        }

        activeBullets.Add(bullet);

        bullet.Initialize(shootDirection, bulletSpeed);

        if (bulletsFrozen)
            bullet.Freeze();

        //UpdateAmmoUI();
    }

    private void ToggleBullets()
    {
        bulletsFrozen = !bulletsFrozen;
        UpdateFreezeUI();

        Debug.Log("Bullets frozen: " + bulletsFrozen);

        if (bulletsFrozen)
        {
            foreach (NanoBullet bullet in activeBullets)
            {
                if (bullet != null)
                    bullet.Freeze();
            }
        }
        else
        {
            Vector3 targetPosition = PerformLaserRayCast();

            foreach (NanoBullet bullet in activeBullets)
            {
                if (bullet == null)
                    continue;

                Vector3 direction =
                    (targetPosition - bullet.transform.position).normalized;

                bullet.Release(direction, bulletSpeed);
            }
        }
    }

    private void UpdateAmmoUI()
    {
        if (nanoGunUI != null && weaponData != null)
        {
            nanoGunUI.UpdateAmmo( ammoCount);
        }
    }

    private void UpdateFreezeUI()
    {
        if (nanoGunUI != null)
        {
            nanoGunUI.UpdateFreezeStatus(bulletsFrozen);
        }
    }

    public void SetNanoGunUI(NanoGunUI ui)
    {
        nanoGunUI = ui;

        UpdateAmmoUI();
        UpdateFreezeUI();
    }
}
