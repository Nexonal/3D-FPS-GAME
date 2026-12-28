using UnityEngine;
using UnityEngine.Pool;
public class VoltShotPool : MonoBehaviour
{
    [Header("Pool Settings")]
    [SerializeField] private VoltShot voltPrefab;
    [SerializeField] private int defaultCapacity = 10;
    [SerializeField] private int maxSize = 30;

    private ObjectPool<VoltShot> pool;

    private void Awake()
    {
        pool = new ObjectPool<VoltShot>(
            CreateVolt,
            OnTakeFromPool,
            OnReturnToPool,
            OnDestroyPoolObject,
            true,
            defaultCapacity,
            maxSize
        );
    }

    private VoltShot CreateVolt()
    {
        VoltShot volt = Instantiate(voltPrefab);
        volt.SetPool(this);

        return volt;
    }

    private void OnTakeFromPool(VoltShot volt)
    {
        volt.gameObject.SetActive(true);
    }

    private void OnReturnToPool(VoltShot volt)
    {
        volt.gameObject.SetActive(false);
    }

    private void OnDestroyPoolObject(VoltShot volt)
    {
        Destroy(volt.gameObject);
    }

    public VoltShot GetVolt()
    {
        return pool.Get();
    }

    public void ReturnVolt(VoltShot volt)
    {
        pool.Release(volt);
    }
}
