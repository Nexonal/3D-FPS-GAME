using UnityEngine;

public class EnemyPingMarker : MonoBehaviour
{
    [SerializeField] private Transform markerPoint;

    public Transform MarkerPoint =>
        markerPoint != null ? markerPoint : transform;
}
