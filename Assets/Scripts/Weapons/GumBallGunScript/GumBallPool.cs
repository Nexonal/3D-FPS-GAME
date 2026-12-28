using UnityEngine;
using UnityEngine.Pool;
public class GumBallPool : MonoBehaviour
{
    [Header("Pool Settings")]
    [SerializeField] private GumBall ballPrefab;
    [SerializeField] private int defaultCapacity = 10;
    [SerializeField] private int maxSize = 30;

    private ObjectPool<GumBall> pool;

    private void Awake()
    {
        pool = new ObjectPool<GumBall>(
            CreateBall,
            OnTakeFromPool,
            OnReturnToPool,
            OnDestroyPoolObject,
            true,
            defaultCapacity,
            maxSize
        );
    }

    private GumBall CreateBall()
    {
        GumBall ball = Instantiate(ballPrefab);
        ball.SetPool(this);

        return ball;
    }

    private void OnTakeFromPool(GumBall ball)
    {
        ball.OnSpawn();
        ball.gameObject.SetActive(true);
    }

    private void OnReturnToPool(GumBall ball)
    {
        ball.gameObject.SetActive(false);
    }

    private void OnDestroyPoolObject(GumBall ball)
    {
        Destroy(ball.gameObject);
    }

    public GumBall GetBall()
    {
        return pool.Get();
    }

    public void ReturnBall(GumBall ball)
    {
        pool.Release(ball);
    }
}
