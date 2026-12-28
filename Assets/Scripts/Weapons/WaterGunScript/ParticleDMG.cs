using UnityEngine;

public class ParticleDMG : MonoBehaviour
{
    [SerializeField] private float damage = 10;

    private void OnParticleCollision(GameObject other)
    {
        Damageable target = other.GetComponent<Damageable>();

        if (target != null)
        {
            target.TakeDamage(damage);
        }
    }
}
