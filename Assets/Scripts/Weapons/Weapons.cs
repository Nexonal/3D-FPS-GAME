using UnityEngine;
using static UnityEngine.InputSystem.LowLevel.InputStateHistory;
using System.Collections;
public abstract class Weapons : MonoBehaviour
{

    [SerializeField] private Camera playerCam;
    [SerializeField] public WeaponData weaponData;
    [SerializeField] private GameObject impactEffect;
    protected Camera PlayerCam => playerCam;

    [SerializeField] protected float reloadTime = 1.5f;
    public bool IsReloading => isReloading;
    protected bool isReloading;
    protected CameraRecoil cameraRecoil;

    protected float nextTimeToFire = 0f;
    public int ammoCount;
    public int reserveAmmo;

    [Header("Weapon Audio")]
    [SerializeField] protected AudioSource audioSource;
    [SerializeField] protected AudioClip shootSound;
    [SerializeField] protected AudioClip reloadSound;

    public abstract void Shoot();


    void Start()
    {


    }
    private void Awake()
    {
        if (weaponData != null)
        {
            ammoCount = weaponData.startingAmmo;
            reserveAmmo = weaponData.startingReserveAmmo;
        }
    }


    public void SetAmmo(int amount)
    {

        if (weaponData == null)
        {
            Debug.LogError("WeaponData is missing!");
            return;
        }

        ammoCount = Mathf.Clamp(amount, 0, weaponData.startingAmmo);
    }

    protected void UseAmmo(int amount = 1)
    {
        ammoCount = Mathf.Max(0, ammoCount - amount);
    }
    public void Initialize(Camera camera, CameraRecoil recoil)
    {
        playerCam = camera;
        cameraRecoil = recoil;

    }

    public bool CanShoot()
    {
        //if (Time.time >= nextTimeToFire)
        //{
        //    nextTimeToFire = Time.time + weaponData.fireRate;
        //    return true;
        //}

        //return false;

        if (weaponData == null)
        {
            Debug.LogError("WeaponData is missing!");
            return false;
        }

        if (Time.time < nextTimeToFire)
        {
            Debug.Log("Cooldown remaining: " +
                (nextTimeToFire - Time.time));

            return false;
        }

        nextTimeToFire = Time.time + weaponData.fireRate;

        return true;
    }

    protected void PerformRayCast()
    {
        Ray ray = playerCam.ViewportPointToRay(new Vector3(0.5f, 0.5f,0.0f));
        if (Physics.Raycast(ray, out RaycastHit hit,
        weaponData.range, weaponData.hitLayers))
        {
            GameObject hitObject = hit.collider.gameObject;

            Instantiate(impactEffect, hit.point,Quaternion.LookRotation(hit.normal));
            if (hitObject.TryGetComponent(out Damageable damageable))
            {
                damageable.TakeDamage(weaponData.damage);
            }
        }
    }

    public Vector3 PerformLaserRayCast()
    {
        Ray ray = playerCam.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        Vector3 endPosition = ray.GetPoint(weaponData.range);

        if (Physics.Raycast(ray, out RaycastHit hit,
            weaponData.range, weaponData.hitLayers))
        {
            endPosition = hit.point;

            GameObject hitObject = hit.collider.gameObject;

            Instantiate(
                impactEffect,
                hit.point,
                Quaternion.LookRotation(hit.normal)
            );

            if (hitObject.TryGetComponent(out Damageable damageable))
            {
                damageable.TakeDamage(weaponData.damage);
            }
        }

        return endPosition;
    }
    protected void ApplyRecoil()
    {
        Debug.Log("APPLY RECOIL CALLED");

        if (cameraRecoil == null)
        {
            Debug.LogError("CameraRecoil is NULL!");
            return;
        }

        if (weaponData == null)
        {
            Debug.LogError("WeaponData is NULL!");
            return;
        }

        Debug.Log("Vertical Recoil: " + weaponData.verticalRecoil);

        cameraRecoil.AddRecoil(
            weaponData.verticalRecoil,
            weaponData.horizontalRecoil,
            weaponData.shakeAmount,
            weaponData.shakeDuration
        );
    }
    public virtual void Reload()
    {
        if (isReloading)
            return;

        if (ammoCount >= weaponData.maxAmmo)
            return;
        if (ammoCount >= weaponData.startingAmmo)
            return;

        StartCoroutine(ReloadCoroutine());
    }

    private IEnumerator ReloadCoroutine()
    {
        isReloading = true;
        PlayReloadSound();

        Debug.Log("Reloading...");

        yield return new WaitForSeconds(reloadTime);

        int ammoNeeded = weaponData.startingAmmo - ammoCount;

        int ammoToReload = Mathf.Min(ammoNeeded, reserveAmmo);

        ammoCount += ammoToReload;
        reserveAmmo -= ammoToReload;

        isReloading = false;

        Debug.Log("Reload complete!");
        Debug.Log("Magazine: " + ammoCount);
        Debug.Log("Reserve: " + reserveAmmo);

    }
    protected void PlayShootSound()
    {
        if (audioSource != null && shootSound != null)
        {
            audioSource.PlayOneShot(shootSound);
        }
    }

    protected void PlayReloadSound()
    {
        if (audioSource != null && reloadSound != null)
        {
            audioSource.PlayOneShot(reloadSound);
        }
    }



}
