using UnityEngine;
using UnityEngine.Pool;

public class BlackHolePool : MonoBehaviour
{
    [Header("Pool Settings")]
    [SerializeField] private BlackHole blackHolePrefab;
    [SerializeField] private int defaultCapacity = 5;
    [SerializeField] private int maxSize = 15;

    private ObjectPool<BlackHole> pool;

    private void Awake()
    {
        pool = new ObjectPool<BlackHole>(
            CreateBlackHole,
            OnTakeFromPool,
            OnReturnToPool,
            OnDestroyPoolObject,
            true,
            defaultCapacity,
            maxSize
        );
    }

    private BlackHole CreateBlackHole()
    {
        BlackHole blackHole = Instantiate(blackHolePrefab);
        blackHole.SetPool(this);

        return blackHole;
    }

    private void OnTakeFromPool(BlackHole blackHole)
    {
        blackHole.gameObject.SetActive(true);
    }

    private void OnReturnToPool(BlackHole blackHole)
    {
        blackHole.gameObject.SetActive(false);
    }

    private void OnDestroyPoolObject(BlackHole blackHole)
    {
        Destroy(blackHole.gameObject);
    }

    public BlackHole GetBlackHole()
    {
        return pool.Get();
    }

    public void ReturnBlackHole(BlackHole blackHole)
    {
        pool.Release(blackHole);
    }
}
