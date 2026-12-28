
using UnityEngine;
using System.Collections;

public class LaserPlasmaGun : Weapons
{
    [Header("Laser Settings")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private LineRenderer laserLine;

    [SerializeField] private float laserRange = 100f;
    [SerializeField] private float laserDamage = 20f;
    [SerializeField] private float fadeDuration = 0.2f;

    [Header("Burst Settings")]
    [SerializeField] private int burstCount = 3;
    [SerializeField] private float burstDelay = 0.1f;

    private bool isBursting;
    private Coroutine fadeCoroutine;
    private bool canShoot = true;

    public override void Shoot()
    {
        // Prevent another burst while the current one is firing
        if (isBursting || ammoCount <= 0)
            return;
        canShoot = false;
        StartCoroutine(FireBurst());
    }
    public void ReleaseShoot()
    {
        canShoot = true;
    }
    private IEnumerator FireBurst()
    {
        isBursting = true;

        for (int i = 0; i < burstCount; i++)
        {
            if (ammoCount <= 0)
                break;

            ApplyRecoil();
            UseAmmo();
            FireLaser();
            PlayShootSound();

            yield return new WaitForSeconds(burstDelay);
        }

        isBursting = false;
    }

    private void FireLaser()
    {
        Vector3 hitPosition = PerformLaserRayCast();

        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }

        // Draw laser
        laserLine.SetPosition(0, firePoint.position);
        laserLine.SetPosition(1, hitPosition);

        // Show laser
        laserLine.enabled = true;

        // Start fading
        fadeCoroutine = StartCoroutine(FadeLaser());
    }

    private IEnumerator FadeLaser()
    {
        float elapsedTime = 0f;

        Color startColor = laserLine.startColor;
        Color endColor = laserLine.endColor;

        while (elapsedTime < fadeDuration)
        {
            float alpha = 1f - (elapsedTime / fadeDuration);

            startColor.a = alpha;
            endColor.a = alpha;

            laserLine.startColor = startColor;
            laserLine.endColor = endColor;

            elapsedTime += Time.deltaTime;

            yield return null;
        }

        laserLine.enabled = false;
    }

}
