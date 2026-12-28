using UnityEngine;

public class RocketLauncher : Weapons
{

    [Header("Rocket Launcher Settings")]
    [SerializeField] private GameObject rocketPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float rocketSpeed = 25f;

    [SerializeField] private RocketLauncherUI rocketLauncherUI;
    public override void Shoot()
    {


        if (ammoCount <= 0)
            return;

        // Spawn rocket
        GameObject rocket = Instantiate(
            rocketPrefab,
            firePoint.position,
            firePoint.rotation
        );

        // Apply velocity
        Rigidbody rb = rocket.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = firePoint.forward * rocketSpeed;
        }

        // Consume ammo
        ammoCount--;
    }
    public void SetRocketLauncherUI(RocketLauncherUI ui)
    {
        rocketLauncherUI = ui;
        rocketLauncherUI.UpdateAmmo(ammoCount);
        rocketLauncherUI.UpdateReserveAmmo(reserveAmmo);
     
    }
}
