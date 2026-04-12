using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;
using UnityEngine.Rendering;

public class PlayerShooting : MonoBehaviour
{
    [SerializeField] Transform forwardObject;

    [Header("Shooting Settings")]
    [SerializeField] float damage;
    [SerializeField] float range;
    [SerializeField] float shootDelay;
   
    [Header("Aim Settings")]
    [SerializeField] bool isAming;
    [SerializeField] Vector3 aimPos;
    [SerializeField] float aimSpeed;
    [SerializeField] float aimFieldOfView;
    [SerializeField] float fieldOfViewSpeed;

    [Header("Reload")]
    [SerializeField] int amountOfAmmoInGun;
    [SerializeField] int maxAmountOfAmmoInGun;
    [SerializeField] float reloadDelay;
    [SerializeField] TextMeshProUGUI ammoText;

    [Header("Effects")]
    [SerializeField] ParticleSystem muzzleFlash;
    [SerializeField] GameObject wallImpactEffect;
    [SerializeField] GameObject enemyImpactEffect;
    [SerializeField] float impactForce;

    [Header("Layers")]
    [SerializeField] LayerMask wallLayerMask;
    [SerializeField] LayerMask enemyLayerMask;

    bool isShooting;
    bool isReloading;
    bool canRun = true;
    float startFieldOfView;
    bool canShoot;

    Vector3 startGunPos;
    Camera cam;

    ShootingRecoil recoil;
    SwitchWeapon weaponSwitch;
    AudioManager audioManager;

    Coroutine shootingCoroutine = null;

    void Awake()
    {
        recoil = FindFirstObjectByType<ShootingRecoil>();
        weaponSwitch = FindFirstObjectByType<SwitchWeapon>();
        audioManager = FindFirstObjectByType<AudioManager>();
    }

    void Start()
    {
        cam = Camera.main;
        startGunPos = transform.localPosition;
        startFieldOfView = cam.fieldOfView;
        amountOfAmmoInGun = maxAmountOfAmmoInGun;

        canShoot = true;
    }

    void Update()
    {
        if (PauseMenu.instance.isPaused || !canShoot)
            return;

        Aim();
        UpdateAmmoText();
    }

    public void PauseShooting(bool bo)
    {
        canShoot = bo;
    }

    void UpdateAmmoText()
    {
        // While reloading, display "..." for the current ammo.
        ammoText.text = isReloading
            ? "..." + "/" + maxAmountOfAmmoInGun.ToString()
            : amountOfAmmoInGun.ToString() + "/" + maxAmountOfAmmoInGun.ToString();
    }

    public void OnReload(InputAction.CallbackContext context)
    {
        if (PauseMenu.instance.isPaused || !canShoot)
            return;

        if (context.started && !isReloading)
            StartCoroutine(ReloadGun());
    }

    IEnumerator ReloadGun()
    {
        // If magazine is already full, do nothing.
        if (amountOfAmmoInGun == maxAmountOfAmmoInGun)
            yield break;

        // If a reload is already in progress, wait until it's finished.
        if (isReloading)
        {
            yield return new WaitUntil(() => !isReloading);
            yield break;
        }

        isReloading = true;
        audioManager?.PlayAudioClip(audioManager.reloadSFX, transform);
        yield return new WaitForSeconds(reloadDelay);
        amountOfAmmoInGun = maxAmountOfAmmoInGun;
        isReloading = false;
    }

    public void CancelReload()
    {
        isReloading = false;
        StopCoroutine(ReloadGun());
    }

    public void OnShoot(InputAction.CallbackContext context)
    {
        // When the input is canceled, stop any hold-based shooting.
        if (context.phase == InputActionPhase.Canceled)
        {
            if (shootingCoroutine != null)
            {
                StopCoroutine(shootingCoroutine);
                shootingCoroutine = null;
            }
            isShooting = false;
            return;
        }

        if (context.phase == InputActionPhase.Started)
        {
            // Prevent duplicate triggers.
            if (isShooting || isReloading)
                return;

            if (!weaponSwitch.GetUsingGun() || PauseMenu.instance.isPaused || !canShoot || !gameObject.activeSelf)
                return;

            // For tap interactions, check ammo immediately.
            if (context.interaction is TapInteraction)
            {
                if (amountOfAmmoInGun == 0)
                {
                    StartCoroutine(ReloadGun());
                    return;
                }
                isShooting = true;
                shootingCoroutine = StartCoroutine(SingleShot());
            }
        }
    }

    IEnumerator SingleShot()
    {
        Shoot();
        recoil?.ApplyRecoil();

        isShooting = false;
        shootingCoroutine = null;
        yield break;
    }


    void Shoot()
    {
        if (amountOfAmmoInGun <= 0 || PauseMenu.instance.isPaused || !canShoot || isReloading)  return;

        audioManager?.PlayAudioClip(audioManager.playerShootSFX, transform);
        muzzleFlash.Play();

        RaycastHit hit;
        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, range, enemyLayerMask | wallLayerMask))
        {
            Target target = hit.transform.GetComponent<Target>();
            if (target != null)
            {
                target.TakeDamage(damage);
            }

            if (hit.rigidbody != null)
            {
                hit.rigidbody.AddForce(-hit.normal * impactForce);
            }

            int hitObjectLayer = hit.transform.gameObject.layer;
            int enemyLayerID = LayerMask.NameToLayer("Enemy");

            AudioClip hitClip = null;
            if (hitObjectLayer == enemyLayerID)
            {
                hitClip = audioManager.bloodSplatSFX;
                GameObject spawnedImpactEffect = Instantiate(enemyImpactEffect, hit.point, Quaternion.LookRotation(hit.normal));
                Destroy(spawnedImpactEffect, 2f);
            }
            else
            {
                hitClip = audioManager.wallHitSFX;
                GameObject spawnedImpactEffect = Instantiate(wallImpactEffect, hit.point, Quaternion.LookRotation(hit.normal));
                Destroy(spawnedImpactEffect, 2f);
            }

            if (hitClip != null)
            {
                audioManager?.PlayAudioClip(hitClip, hit.transform);
            }

           
        }

        amountOfAmmoInGun--;
    }

    public void OnAim(InputAction.CallbackContext context)
    {
        if (context.canceled || PauseMenu.instance.isPaused || !canShoot)
            {
            isAming = false;
            return;
        }

        if (!weaponSwitch.GetUsingGun())
            return;

        isAming = true;
    }

    void Aim()
    {
        if (isAming)
        {
            transform.localPosition = Vector3.Lerp(transform.localPosition, aimPos, aimSpeed * Time.deltaTime);
            cam.fieldOfView = cam.fieldOfView > aimFieldOfView
                ? cam.fieldOfView - fieldOfViewSpeed * Time.deltaTime
                : aimFieldOfView;
            canRun = false;
        }
        else
        {
            transform.localPosition = Vector3.Lerp(transform.localPosition, startGunPos, aimSpeed * Time.deltaTime);
            cam.fieldOfView = cam.fieldOfView < startFieldOfView
                ? cam.fieldOfView + fieldOfViewSpeed * Time.deltaTime
                : startFieldOfView;
            canRun = true;
        }
    }

    public bool GetIsAiming() => isAming;
    public bool GetCanRun() => canRun;
}
