using UnityEngine;

public class ShootingRecoil : MonoBehaviour
{
    [Header("Recoil")]
    [SerializeField] float recoilX;
    [SerializeField] float recoilY;
    [SerializeField] float recoilZ;
    [Space]
    [SerializeField] float minRecoilX;
    [SerializeField] float maxRecoilY;
    [Space]
    [SerializeField] Vector3 playerVelocity;
    [SerializeField] float magnitudeVelocity;
    [Space]
    [SerializeField] float recoilMultiplier;
    [SerializeField] float scopeMultiplier;
    [Header("Settings")]
    [SerializeField] float snappingSpeed;
    [SerializeField] float returnSpeed;

    float currentRecoilX;
    float currentRecoilY;

    Vector3 currentRotation;
    Vector3 targetRotation;

    PlayerShooting shooting;

    void Start()
    {
        shooting = FindFirstObjectByType<PlayerShooting>();

        currentRecoilY = recoilY;
        currentRecoilX = recoilX;
    }

    void Update()
    {
        if (shooting == null || PauseMenu.instance.isPaused) { return; }

        if (shooting.GetIsAiming())
        {
            currentRecoilX = recoilX / scopeMultiplier;
            currentRecoilY = recoilY / scopeMultiplier;
        }
        else
        {
            playerVelocity = PlayerMovement.instance.GetComponent<Rigidbody>().linearVelocity;
            magnitudeVelocity = playerVelocity.magnitude;

            // Calculate recoil based on velocity
            currentRecoilX = recoilX * magnitudeVelocity * recoilMultiplier;
            currentRecoilY = recoilY * magnitudeVelocity * recoilMultiplier;

            // Clamp recoil values to ensure they stay within the defined range
            currentRecoilX = Mathf.Clamp(currentRecoilX, minRecoilX, recoilX);
            currentRecoilY = Mathf.Clamp(currentRecoilY, recoilY, maxRecoilY);

            if (PlayerMovement.instance.GetIsRunning())
            {
                currentRecoilX *= 1.4f;
                currentRecoilY *= 1.4f;    
            }
        }

        targetRotation = Vector3.Lerp(targetRotation, Vector3.zero, returnSpeed * Time.deltaTime);
        currentRotation = Vector3.Slerp(currentRotation, targetRotation, snappingSpeed * Time.fixedDeltaTime);
        transform.localRotation = Quaternion.Euler(currentRotation);
    }

    public void ApplyRecoil()
    {
        targetRotation += new Vector3(currentRecoilX, Random.Range(-currentRecoilY, currentRecoilY), Random.Range(-recoilZ, recoilZ));
    }
}