using UnityEngine;

public class BallGun : Weapons
{
    [Header("Ball Settings")]
    [SerializeField] private GumBallPool ballPool;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float bulletSpeed = 20f;
    [SerializeField] private GumBallGunUI gumballGunUI;

    public override void Shoot()
    {
        if (ammoCount <= 0)
            return;

        ApplyRecoil();
        ammoCount--;
        gumballGunUI.UpdateUI(ammoCount);
        PlayShootSound();

        GumBall ball = ballPool.GetBall();

        ball.transform.position = firePoint.position;
        ball.transform.rotation = firePoint.rotation;

        ball.Launch(firePoint.forward * bulletSpeed);
    }
    public void SetGumballGunUI(GumBallGunUI ui)
    {
        gumballGunUI = ui;
        gumballGunUI.UpdateUI(ammoCount);
        gumballGunUI.UpdateReserveAmmo(reserveAmmo);
    }
}

