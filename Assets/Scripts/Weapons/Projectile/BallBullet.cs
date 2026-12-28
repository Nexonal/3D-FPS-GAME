using UnityEngine;

public class BallBullet : MonoBehaviour
{
    [SerializeField] private int maxBounces = 2;

    private int bounceCount = 0;

    private void OnCollisionEnter(Collision collision)
    {
        bounceCount++;

        if (bounceCount >= maxBounces)
        {
            Destroy(gameObject);
        }
    }
}
