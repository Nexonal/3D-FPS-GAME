
using UnityEngine;
using System.Collections;

public class GumBall : MonoBehaviour
{
    [Header("Ball Settings")]
    [SerializeField] private float damage = 20f;
    [SerializeField] private float lifetime = 5f;

    private GumBallPool pool;
    private Rigidbody rb;

    private Coroutine lifetimeCoroutine;

    private bool isReturned = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void SetPool(GumBallPool ballPool)
    {
        pool = ballPool;
    }

    public void OnSpawn()
    {
        isReturned = false;
    }

    public void Launch(Vector3 velocity)
    {
        if (isReturned)
            return;

        if (rb != null)
        {
            rb.isKinematic = false;
            rb.linearVelocity = velocity;
            rb.angularVelocity = Vector3.zero;
        }

        if (lifetimeCoroutine != null)
            StopCoroutine(lifetimeCoroutine);

        lifetimeCoroutine = StartCoroutine(LifetimeRoutine());
    }

    private IEnumerator LifetimeRoutine()
    {
        yield return new WaitForSeconds(lifetime);

        lifetimeCoroutine = null;
        ReturnToPool();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (isReturned)
            return;

        if (!collision.gameObject.CompareTag("Breakable"))
            return;

        Rigidbody targetRb = collision.rigidbody;

        if (targetRb != null)
        {
            Damageable damageable = targetRb.GetComponent<Damageable>();

            if (damageable != null)
            {
                damageable.TakeDamage(damage);
            }
        }

        ReturnToPool();
    }

    private void ReturnToPool()
    {
        if (isReturned)
            return;

        isReturned = true;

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

        pool.ReturnBall(this);
    }
}
