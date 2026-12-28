using System.Collections.Generic;
using UnityEngine;

public class Grenade : Comsumables
{
    [Header("Grenade Settings")]
    [SerializeField] private GameObject grenadePrefab;
    [SerializeField] private float throwForce = 15f;

    private Transform throwPoint;

    [Header("Explosion Settings")]
    [SerializeField] private float explosionTimer = 3f;
    [SerializeField] private float explosionRadius = 5f;
    [SerializeField] private float explosionDamage = 50f;
    [SerializeField] private float knockbackForce = 5f;
    [SerializeField] private float upwardForce = 1f;

    [Header("Effects")]
    [SerializeField] private GameObject explosionEffect;
    [SerializeField] private float effectLifetime = 5f;

    [Header("Audio Settings")]
    [SerializeField] private AudioClip explosionSound;
    [SerializeField] private float soundVolume = 1f;
    [SerializeField] private float minDistance = 1f;
    [SerializeField] private float maxDistance = 25f;

    public void SetThrowPoint(Transform point)
    {
        throwPoint = point;
    }

    protected override void UseEffect()
    {
        if (throwPoint == null || grenadePrefab == null)
            return;

        GameObject grenade = Instantiate(
            grenadePrefab,
            throwPoint.position,
            throwPoint.rotation
        );

        Rigidbody rb = grenade.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.AddForce(
                throwPoint.forward * throwForce,
                ForceMode.VelocityChange
            );
        }
    }

    private void Start()
    {
        // Start explosion timer
        Invoke(nameof(Explode), explosionTimer);
    }

    private void Explode()
    {
        // Spawn particle effect
        if (explosionEffect != null)
        {
            GameObject effect = Instantiate(
                explosionEffect,
                transform.position,
                Quaternion.identity
            );

            Destroy(effect, effectLifetime);
        }
        if (explosionSound != null)
        {
            GameObject soundObject = new GameObject("Explosion Sound");
            soundObject.transform.position = transform.position;

            AudioSource audioSource = soundObject.AddComponent<AudioSource>();

            audioSource.clip = explosionSound;
            audioSource.volume = soundVolume;

            // Enable 3D audio
            audioSource.spatialBlend = 1f;

            // Distance settings
            audioSource.minDistance = minDistance;
            audioSource.maxDistance = maxDistance;

            audioSource.rolloffMode = AudioRolloffMode.Logarithmic;

            audioSource.Play();

            Destroy(soundObject, explosionSound.length);
        }
        // Find objects within explosion radius
        Collider[] hitObjects = Physics.OverlapSphere(
            transform.position,
            explosionRadius
        );

        // Prevent damaging the same object multiple times
        HashSet<Transform> damagedObjects = new HashSet<Transform>();

        foreach (Collider hit in hitObjects)
        {
            if (hit.transform == transform)
                continue;

            Transform target = hit.attachedRigidbody != null
                ? hit.attachedRigidbody.transform
                : hit.transform.root;

            if (!damagedObjects.Add(target))
                continue;

            // Apply damage
            hit.SendMessageUpwards(
                "TakeDamage",
                explosionDamage,
                SendMessageOptions.DontRequireReceiver
            );

            // Apply knockback
            Rigidbody targetRb = hit.attachedRigidbody;

            if (targetRb != null && !targetRb.isKinematic)
            {
                targetRb.AddExplosionForce(
                    knockbackForce,
                    transform.position,
                    explosionRadius,
                    upwardForce,
                    ForceMode.Impulse
                );
            }
        }

        // Destroy grenade
        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
