using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;

public class PlayerMelee : MonoBehaviour
{
    [Header("Physics")]
    [SerializeField] float range;
    [SerializeField] float damage;
    [Header("Delays")]
    [SerializeField] float attackDelay;
    [SerializeField] float chargeDelay;
    [Header("Effects")]
    [SerializeField] GameObject wallImpactEffect;
    [SerializeField] GameObject enemyImpactEffect;

    [SerializeField] bool usingGun;
    [SerializeField] bool isAttacking;

    Camera cam;
    SwitchWeapon weaponSwitch;
    AudioManager audioManager;
    Animator animator;

    void Awake()
    {
        weaponSwitch = FindFirstObjectByType<SwitchWeapon>();
        audioManager = FindFirstObjectByType<AudioManager>();
        animator = GetComponent<Animator>();
    }

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (PauseMenu.instance.isPaused) { return; }

        usingGun = weaponSwitch.GetUsingGun();
    }

    public void OnAttack(InputAction.CallbackContext context)
    {
        if (context.canceled || PauseMenu.instance.isPaused)
        {
            return;
        }

        if (usingGun || isAttacking || !gameObject.activeSelf) { return; }

        if (context.interaction is TapInteraction)
        {
            StartCoroutine(Melee());
        }
    }

    IEnumerator Melee()
    {
        isAttacking = true;

        animator.SetBool("isAttacking", true);

        yield return new WaitForSeconds(attackDelay);

        Attack();

        yield return new WaitForSeconds(chargeDelay);

        animator.SetBool("isAttacking", false);
        isAttacking = false;
    }

    void Attack()
    {
        if (PauseMenu.instance.isPaused) { return; }

        audioManager.PlayAudioClip(audioManager.meleeSFX, transform);

        RaycastHit hit;
        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, range))
        {
            // Debug logs to help determine which layer was hit.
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

            Target target = hit.transform.GetComponent<Target>();
            if (target != null)
            {
                target.TakeDamage(damage);
            }
        }
    }

    public void CancelAttack()
    {
        isAttacking = false;
        animator.SetBool("isAttacking", false);
    }
}
