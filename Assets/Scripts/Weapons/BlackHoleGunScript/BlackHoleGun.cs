
using UnityEngine;
using UnityEngine.InputSystem;

public class BlackHoleGun : Weapons
{
    [Header("Black Hole Settings")]
    [SerializeField] private BlackHolePool blackHolePool;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float bulletSpeed = 10f;

    [Header("Charge Settings")]
    [SerializeField] private float maxChargeTime = 3f;
    [SerializeField] private float minSize = 0.5f;
    [SerializeField] private float maxSize = 3f;

    private float chargeTime;
    private bool isCharging;

    private BlackHole chargingBlackHole;

    private void Update()
    {
        if (Mouse.current == null)
            return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            StartCharging();
        }

        if (!isCharging)
            return;

        if (chargingBlackHole != null)
        {
            chargingBlackHole.transform.position = firePoint.position;
            chargingBlackHole.transform.rotation = firePoint.rotation;
        }

        if (Mouse.current.leftButton.isPressed)
        {
            chargeTime += Time.deltaTime;
            chargeTime = Mathf.Clamp(chargeTime, 0f, maxChargeTime);

            UpdateChargeSize();
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            isCharging = false;
            Shoot();
        }
    }

    private void StartCharging()
    {
        if (isCharging || ammoCount <= 0)
            return;

        if (!CanShoot())
            return;

        chargeTime = 0f;
        isCharging = true;

        chargingBlackHole = blackHolePool.GetBlackHole();

        chargingBlackHole.transform.position = firePoint.position;
        chargingBlackHole.transform.rotation = firePoint.rotation;

        chargingBlackHole.transform.localScale =
            Vector3.one * minSize;

        Rigidbody rb = chargingBlackHole.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        Debug.Log("BLACK HOLE CHARGING!");
    }

    private void UpdateChargeSize()
    {
        float chargePercentage = chargeTime / maxChargeTime;

        float currentSize = Mathf.Lerp(
            minSize,
            maxSize,
            chargePercentage
        );

        if (chargingBlackHole != null)
        {
            chargingBlackHole.transform.localScale =
                Vector3.one * currentSize;
        }
    }

    public override void Shoot()
    {
        if (chargingBlackHole == null)
            return;

        ApplyRecoil();
        UseAmmo();
        PlayShootSound();

        chargingBlackHole.Launch(
            firePoint.forward * bulletSpeed
        );

        Debug.Log("BLACK HOLE FIRED!");

        chargingBlackHole = null;
        chargeTime = 0f;
    }
}
