
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VoltShot : MonoBehaviour
{
    [Header("Projectile Settings")]
    [SerializeField] private float damage = 20f;
    [SerializeField] private float lifetime = 5f;

    [Header("Chain Settings")]
    [SerializeField] private float chainRange = 10f;
    [SerializeField] private int maxChains = 3;

    [Header("Lightning")]
    [SerializeField] private GameObject lightningPrefab;
    [SerializeField] private float lightningDuration = 0.15f;

    private VoltShotPool pool;

    private Rigidbody rb;
    private Collider col;

    private bool hasHit;
    private Coroutine lifetimeCoroutine;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
    }

    public void SetPool(VoltShotPool voltPool)
    {
        pool = voltPool;
    }

    public void Launch(Vector3 velocity)
    {
        hasHit = false;

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.linearVelocity = velocity;
            rb.angularVelocity = Vector3.zero;
        }

        if (col != null)
            col.enabled = true;

        if (lifetimeCoroutine != null)
            StopCoroutine(lifetimeCoroutine);

        lifetimeCoroutine = StartCoroutine(LifetimeRoutine());
    }

    private IEnumerator LifetimeRoutine()
    {
        yield return new WaitForSeconds(lifetime);

        ReturnToPool();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasHit)
            return;

        Damageable target = other.GetComponentInParent<Damageable>();

        if (target == null)
            return;

        hasHit = true;

        Debug.Log("Hit Damageable: " + target.name);

        // Create chain manager
        GameObject chainManager = new GameObject("VoltChainManager");

        VoltChainManager manager =
            chainManager.AddComponent<VoltChainManager>();

        manager.StartChain(
            target,
            damage,
            chainRange,
            maxChains,
            lightningPrefab,
            lightningDuration
        );

        ReturnToPool();
    }

    private void ReturnToPool()
    {
        if (lifetimeCoroutine != null)
        {
            StopCoroutine(lifetimeCoroutine);
            lifetimeCoroutine = null;
        }

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        if (col != null)
            col.enabled = true;

        pool.ReturnVolt(this);
    }
}

public class VoltChainManager : MonoBehaviour
{
    private HashSet<Damageable> hitTargets = new HashSet<Damageable>();

    private float damage;
    private float chainRange;
    private int maxChains;
    private GameObject lightningPrefab;
    private float lightningDuration;

    public void StartChain(
        Damageable firstTarget,
        float damage,
        float chainRange,
        int maxChains,
        GameObject lightningPrefab,
        float lightningDuration)
    {
        this.damage = damage;
        this.chainRange = chainRange;
        this.maxChains = maxChains;
        this.lightningPrefab = lightningPrefab;
        this.lightningDuration = lightningDuration;

        StartCoroutine(ChainLightning(firstTarget));
    }

    private IEnumerator ChainLightning(Damageable firstTarget)
    {
        Damageable currentTarget = firstTarget;

        for (int i = 0; i <= maxChains; i++)
        {
            if (currentTarget == null)
                break;

            // Damage current enemy.
            currentTarget.TakeDamage(damage);
            hitTargets.Add(currentTarget);

            Debug.Log("Damaged: " + currentTarget.name);

            // Find next enemy.
            Damageable nextTarget = FindClosestTarget(
                currentTarget.transform.position
            );

            if (nextTarget == null)
            {
                Debug.Log("No more targets found!");
                break;
            }

            Debug.Log("Chaining to: " + nextTarget.name);

            // Draw lightning.
            yield return StartCoroutine(DrawLightning(
                currentTarget.transform.position,
                nextTarget.transform.position
            ));

            currentTarget = nextTarget;
        }

        Destroy(gameObject);
    }

    private Damageable FindClosestTarget(Vector3 position)
    {
        Damageable[] targets = FindObjectsByType<Damageable>(
            FindObjectsSortMode.None
        );

        Damageable closest = null;
        float closestDistance = chainRange;

        foreach (Damageable target in targets)
        {
            if (target == null || hitTargets.Contains(target))
                continue;

            float distance = Vector3.Distance(
                position,
                target.transform.position
            );

            if (distance < closestDistance)
            {
                closestDistance = distance;
                closest = target;
            }
        }

        return closest;
    }

    private IEnumerator DrawLightning(Vector3 start, Vector3 end)
    {
        GameObject lightning = Instantiate(lightningPrefab);

        LineRenderer line = lightning.GetComponent<LineRenderer>();

        line.positionCount = 2;
        line.useWorldSpace = true;

        line.SetPosition(0, start);
        line.SetPosition(1, end);

        yield return new WaitForSeconds(lightningDuration);

        Destroy(lightning);
    }
}
