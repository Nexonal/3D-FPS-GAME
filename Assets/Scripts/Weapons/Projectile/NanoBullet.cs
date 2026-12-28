
using UnityEngine;

public class NanoBullet : MonoBehaviour
{
    [Header("Bullet Settings")]
    [SerializeField] private float explosionDelay = 3f;
    [SerializeField] private float directDamage = 20f;

    [Header("Explosion Settings")]
    [SerializeField] private GameObject explosionEffect;
    [SerializeField] private float effectLifetime = 3f;
    [SerializeField] private float explosionDamage = 50f;
    [SerializeField] private float explosionRadius = 5f;

    [Header("Audio Settings")]
    [SerializeField] private AudioClip explosionSound;
    [SerializeField] private float soundVolume = 1f;
    [SerializeField] private float minDistance = 1f;
    [SerializeField] private float maxDistance = 30f;

    private Rigidbody rb;

    private float remainingTime;
    private bool isFrozen;
    private bool hasExploded;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (rb == null)
        {
            Debug.LogError("NanoBullet requires a Rigidbody!");
        }
    }

    private void Update()
    {
        if (hasExploded)
            return;

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0f)
        {
            Explode();
        }
    }

    public void Initialize(Vector3 direction, float speed)
    {
        hasExploded = false;
        isFrozen = false;

        remainingTime = explosionDelay;

        rb.isKinematic = false;
        rb.useGravity = false;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.linearVelocity = direction.normalized * speed;
    }

    public void Freeze()
    {
        if (isFrozen)
            return;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.isKinematic = true;
        isFrozen = true;
    }

    public void Release(Vector3 direction, float speed)
    {
        if (!isFrozen)
            return;

        rb.isKinematic = false;

        rb.linearVelocity = direction.normalized * speed;

        isFrozen = false;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (hasExploded)
            return;

        if (collision.gameObject.CompareTag("Breakable"))
        {
            Damageable damageable =
                collision.gameObject.GetComponent<Damageable>();

            if (damageable != null)
            {
                damageable.TakeDamage(directDamage);
            }
        }

        Destroy(gameObject);
    }

    private void Explode()
    {
        if (hasExploded)
            return;

        hasExploded = true;
        PlayExplosionSound();


        Collider[] hits = Physics.OverlapSphere(
            transform.position,
            explosionRadius
        );

        foreach (Collider hit in hits)
        {
            if (!hit.CompareTag("Breakable"))
                continue;

            Damageable damageable =
                hit.GetComponent<Damageable>();

            if (damageable != null)
            {
                damageable.TakeDamage(explosionDamage);
            }
        }

        if (explosionEffect != null)
        {
            GameObject effect = Instantiate(
                explosionEffect,
                transform.position,
                Quaternion.identity
            );

            Destroy(effect, effectLifetime);
        }

        Destroy(gameObject);
    }
    private void PlayExplosionSound()
    {
        if (explosionSound == null)
            return;

        GameObject soundObject = new GameObject("NanoBullet Explosion Sound");
        soundObject.transform.position = transform.position;

        AudioSource audioSource = soundObject.AddComponent<AudioSource>();

        audioSource.clip = explosionSound;
        audioSource.volume = soundVolume;

        // 3D Audio
        audioSource.spatialBlend = 1f;

        // Distance settings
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
