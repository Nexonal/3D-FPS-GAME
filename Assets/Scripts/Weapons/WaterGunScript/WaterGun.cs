
using UnityEngine;
using UnityEngine.InputSystem;

public class WaterGun : Weapons
{
    [Header("Water Gun UI")]
    [SerializeField] private WaterBarUI waterBarUI;

    [Header("Water Effects")]
    [SerializeField] private ParticleSystem waterParticles;

    [Header("Water Audio")]
    [SerializeField] private AudioSource waterSprayAudio;

    private void Start()
    {
        UpdateWaterUI();

        if (waterSprayAudio != null)
        {
            waterSprayAudio.loop = true;
            waterSprayAudio.Stop();
        }
    }

    private void Update()
    {
        if (Mouse.current == null)
            return;

        if (Mouse.current.leftButton.isPressed && ammoCount > 0)
        {
            Shoot();
        }
        else
        {
            StopWaterSpray();
        }
    }

    public override void Shoot()
    {
        if (ammoCount <= 0)
            return;

        // Start particles
        if (!waterParticles.isPlaying)
        {
            waterParticles.Play();
        }

        // Start continuous sound
        if (waterSprayAudio != null && !waterSprayAudio.isPlaying)
        {
            waterSprayAudio.Play();
        }

        UseAmmo();

        UpdateWaterUI();
    }

    private void StopWaterSpray()
    {
        if (waterParticles != null)
        {
            waterParticles.Stop(
                true,
                ParticleSystemStopBehavior.StopEmitting
            );
        }

        if (waterSprayAudio != null && waterSprayAudio.isPlaying)
        {
            waterSprayAudio.Stop();
        }
    }

    private void UpdateWaterUI()
    {
        if (waterBarUI != null)
        {
            waterBarUI.UpdateWater(ammoCount, weaponData.maxAmmo);
        }
    }

    public void SetWaterUI(WaterBarUI ui)
    {
        waterBarUI = ui;
        UpdateWaterUI();
    }
}
