using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class PingUIMarker : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image pingImage;

    private Transform target;
    private Camera playerCamera;
    private RectTransform canvasRect;

    private Coroutine hideRoutine;

    public void Initialize(
        Transform targetTransform,
        Camera camera,
        RectTransform canvas,
        float duration)
    {
        target = targetTransform;
        playerCamera = camera;
        canvasRect = canvas;

        Refresh(duration);
    }

    private void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        UpdatePosition();
    }

    private void UpdatePosition()
    {
        Vector3 screenPosition =
            playerCamera.WorldToScreenPoint(target.position);

        if (screenPosition.z <= 0)
        {
            pingImage.enabled = false;
            return;
        }

        pingImage.enabled = true;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            screenPosition,
            playerCamera,
            out Vector2 localPoint
        );

        transform.localPosition = localPoint;
    }

    public void Refresh(float duration)
    {
        if (hideRoutine != null)
            StopCoroutine(hideRoutine);

        hideRoutine = StartCoroutine(HideAfterDuration(duration));
    }

    private IEnumerator HideAfterDuration(float duration)
    {
        yield return new WaitForSeconds(duration);

        Destroy(gameObject);
    }
}
