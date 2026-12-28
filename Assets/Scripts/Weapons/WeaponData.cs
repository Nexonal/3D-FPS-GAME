using UnityEngine;

[CreateAssetMenu(fileName = "WeaponData", menuName = "Scriptable Objects/WeaponData")]
public class WeaponData : ScriptableObject
{
    public string weaponName;
    public float damage = 10f;
    public float range = 100f;
    public float fireRate = 0.1f;
    public int maxAmmo = 100;

    public int startingAmmo = 30;
    public int startingReserveAmmo = 90;

    public LayerMask hitLayers;
    [Header("Weapon Prefab")]
    public GameObject weaponPrefab;

    [Header("Recoil Settings")]
    public float verticalRecoil = 2f;
    public float horizontalRecoil = 0.5f;
    [Header("Camera Shake")]
    public float shakeAmount = 0.015f;
    public float shakeDuration = 0.08f;

    [Header("World Drop")]
    public GameObject droppedWeaponPrefab;

    [HideInInspector]
    public int currentAmmo;

    [HideInInspector]
    public bool ammoInitialized;

}
