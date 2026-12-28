using UnityEngine;
using System.Collections;
public class Damageable : MonoBehaviour
{
    private float health = 100f;
    // For damage effects
    private Color originalColor;
    public Color damageColor = Color.red;
    public float damageEffectDuration = 0.5f;
    private Renderer objectRenderer;
    private Coroutine damageCoroutine;

    [Header("Destruction Settings")]
    [SerializeField] private bool shatterOnDeath = true;
    [SerializeField] private GameObject shatteredPrefab;

    [SerializeField] private float explosionForce = 300f;
    [SerializeField] private float explosionRadius = 5f;
    [SerializeField] private float upwardsModifier = 1f;
    [SerializeField] private float destroyDelay = 5f;

    [Header("Respawn Settings")]
    [SerializeField] private bool canRespawn = false;
    [SerializeField] private float respawnDelay = 3f;

    private Transform originalSpawnPoint;
    private Respawner respawner;

    private IEnumerator DamageEffect()
    {
        // Set to damage color instantly
        objectRenderer.material.color = damageColor;
        // Gradually transition back to the original color over time
        float elapsedTime = 0f;
        while (elapsedTime < damageEffectDuration)
        {
            objectRenderer.material.color = Color.Lerp(damageColor,
            originalColor, elapsedTime / damageEffectDuration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        // Ensure the final color is reset to the original
        objectRenderer.material.color = originalColor;
    }
    public void TakeDamage(float amount)
    {
        health -= amount;
        // Trigger color change effect
        if (objectRenderer != null)
        {
            // Stop any existing color change effect to avoid stacking
            if (damageCoroutine != null)
            {
                StopCoroutine(damageCoroutine);
            }
            damageCoroutine = StartCoroutine(DamageEffect());
        }
        if (health <= 0)
        {
            Destroy();
        }
    }
    public void Destroy()
    {
        Debug.Log(gameObject.name + " has died.");

        // Only shatter if the setting is enabled
        if (shatterOnDeath && shatteredPrefab != null)
        {
            GameObject shatteredObject = Instantiate(
                shatteredPrefab,
                transform.position,
                transform.rotation
            );

            Rigidbody[] pieces =
                shatteredObject.GetComponentsInChildren<Rigidbody>();

            foreach (Rigidbody piece in pieces)
            {
                piece.AddExplosionForce(
                    explosionForce,
                    transform.position,
                    explosionRadius,
                    upwardsModifier,
                    ForceMode.Impulse
                );

                Destroy(piece.gameObject, destroyDelay);
            }
        }
        if (canRespawn && respawner != null)
        {
            respawner.Destroyed(originalSpawnPoint);
        }

        // Destroy original object regardless of shatter setting
        Destroy(gameObject);
    }

    public void SetRespawnPoint(Transform point, Respawner manager)
    {
        originalSpawnPoint = point;
        respawner = manager;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        objectRenderer = GetComponent<Renderer>();
        if (objectRenderer != null)
        {
            originalColor = objectRenderer.material.color;
        }

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
