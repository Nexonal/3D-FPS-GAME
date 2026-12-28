using UnityEngine;
using System.Collections;
public class BlackHole : MonoBehaviour
{
    [Header("Black Hole Settings")]
    [SerializeField] private float suctionRadius = 10f;
    [SerializeField] private float suctionForce = 20f;
    [SerializeField] private float lifetime = 5f;

    [Header("Pull Settings")]
    [SerializeField] private float maxSuctionForce = 50f;
    [SerializeField] private float destroyDistance = 1f;

    private BlackHolePool pool;
    private Rigidbody rb;
    private Collider col;

    private Coroutine lifetimeCoroutine;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<Collider>();
    }

    public void SetPool(BlackHolePool blackHolePool)
    {
        pool = blackHolePool;
    }

    public void Launch(Vector3 velocity)
    {
        if (rb != null)
        {
            rb.isKinematic = false;
            rb.linearVelocity = velocity;
        }

        if (lifetimeCoroutine != null)
            StopCoroutine(lifetimeCoroutine);

        lifetimeCoroutine = StartCoroutine(LifetimeRoutine());
    }

    private IEnumerator LifetimeRoutine()
    {
        yield return new WaitForSeconds(lifetime);

        ReturnToPool();
    }

    private void FixedUpdate()
    {
        if (rb == null || rb.isKinematic)
            return;

        Collider[] objects = Physics.OverlapSphere(
            transform.position,
            suctionRadius
        );

        foreach (Collider obj in objects)
        {
            Rigidbody targetRb = obj.attachedRigidbody;

            if (targetRb == null || targetRb == rb)
                continue;

            Vector3 direction = transform.position - targetRb.position;
            float distance = direction.magnitude;

            if (distance < destroyDistance)
            {
                Destroy(targetRb.gameObject);
                continue;
            }

            direction.Normalize();

            float force = Mathf.Lerp(
                maxSuctionForce,
                suctionForce,
                distance / suctionRadius
            );

            targetRb.AddForce(direction * force, ForceMode.Force);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        if (col != null)
            col.enabled = false;
    }

    public void ReturnToPool()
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

        transform.localScale = Vector3.one;

        pool.ReturnBlackHole(this);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.black;
        Gizmos.DrawWireSphere(transform.position, suctionRadius);
    }
}
