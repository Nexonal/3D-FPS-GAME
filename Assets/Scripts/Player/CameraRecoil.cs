using UnityEngine;

public class CameraRecoil : MonoBehaviour
{
    [Header("Recoil")]
    [SerializeField] private float recoilReturnSpeed = 8f;
    [SerializeField] private float recoilSnappiness = 12f;

    private float recoilX;
    private float recoilY;

    private float currentRecoilX;
    private float currentRecoilY;

    private float basePitch;

    private float shakeTimer;
    private float shakeAmount;
    private float shakeDuration;

    public void SetLookPitch(float pitch)
    {
        basePitch = pitch;
    }

    public void AddRecoil(float vertical,float horizontal,float shake,float duration)
    {
        recoilX += vertical;
        recoilY += Random.Range(-horizontal, horizontal);

        shakeAmount = shake;
        shakeDuration = duration;
        shakeTimer = duration;
    }

    private void LateUpdate()
    {
        // Smooth recoil application
        currentRecoilX = Mathf.Lerp(
            currentRecoilX,
            recoilX,
            recoilSnappiness * Time.deltaTime
        );

        currentRecoilY = Mathf.Lerp(
            currentRecoilY,
            recoilY,
            recoilSnappiness * Time.deltaTime
        );

        // Return recoil to zero
        recoilX = Mathf.Lerp(
            recoilX,
            0f,
            recoilReturnSpeed * Time.deltaTime
        );

        recoilY = Mathf.Lerp(
            recoilY,
            0f,
            recoilReturnSpeed * Time.deltaTime
        );

        // Camera shake
        float shakeX = 0f;
        float shakeY = 0f;
        float shakeZ = 0f;

        if (shakeTimer > 0f)
        {
            shakeTimer -= Time.deltaTime;

            shakeX = Random.Range(-shakeAmount, shakeAmount);
            shakeY = Random.Range(-shakeAmount, shakeAmount);
            shakeZ = Random.Range(-shakeAmount, shakeAmount);
        }

        transform.localRotation = Quaternion.Euler(
            basePitch - currentRecoilX + shakeX,
            currentRecoilY + shakeY,
            shakeZ
        );
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
