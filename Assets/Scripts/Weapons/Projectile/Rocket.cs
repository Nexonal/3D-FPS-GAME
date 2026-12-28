using UnityEngine;

public class Rocket : MonoBehaviour
{
    [Header("Rocket Settings")]
    [SerializeField] private float speed = 20f;
    [SerializeField] private float damage = 50f;
    [SerializeField] private float explosionRadius = 5f;
    [SerializeField] private float explosionForce = 700f;
    [SerializeField] private float lifetime = 5f;

    [Header("Effects")]
    [SerializeField] private GameObject explosionEffect;

    [Header("Audio Settings")]
    [SerializeField] private AudioClip explosionSound;
    [SerializeField] private float soundVolume = 1f;
    [SerializeField] private float minDistance = 1f;
    [SerializeField] private float maxDistance = 40f;

    private Rigidbody rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();

        rb.linearVelocity = transform.forward * speed;

        Destroy(gameObject, lifetime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Explode();
    }

    private void Explode()
    {
        // Spawn explosion effect
        if (explosionEffect != null)
        {
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
        }
        PlayExplosionSound();

        // Find objects inside explosion radius
        Collider[] hits = Physics.OverlapSphere(transform.position, explosionRadius);

        foreach (Collider hit in hits)
        {
            // Apply damage
            Damageable damageable = hit.GetComponentInParent<Damageable>();

            if (damageable != null)
            {
                // Replace TakeDamage with your actual damage method.
                damageable.TakeDamage(damage);
            }

            // Apply explosion force
            Rigidbody hitRb = hit.GetComponentInParent<Rigidbody>();

            if (hitRb != null)
            {
                hitRb.AddExplosionForce(
                    explosionForce,
                    transform.position,
                    explosionRadius
                );
            }
        }

        Destroy(gameObject);
    }
    private void PlayExplosionSound()
    {
        if (explosionSound == null)
            return;

        GameObject soundObject = new GameObject("Rocket Explosion Sound");
        soundObject.transform.position = transform.position;

        AudioSource audioSource = soundObject.AddComponent<AudioSource>();

        audioSource.clip = explosionSound;
        audioSource.volume = soundVolume;

        // 3D Audio
        audioSource.spatialBlend = 1f;
        audioSource.minDistance = minDistance;
        audioSource.maxDistance = maxDistance;
        audioSource.rolloffMode = AudioRolloffMode.Logarithmic;

        audioSource.Play();

        Destroy(soundObject, explosionSound.length + 0.2f);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
