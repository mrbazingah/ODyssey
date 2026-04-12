using UnityEngine;

public class CloseCombatEnemy : MonoBehaviour
{
    [Header("Attacking")]
    [SerializeField] float attackDamage;
    [field: SerializeField] public float attackRange { get; private set; }
    [SerializeField] float attackDelay;
    [SerializeField] float attackTime;
    [SerializeField] LayerMask attackLayer;

    Transform player;
    bool attacking = false;
    bool readyToAttack = true;
    PlayerHealth playerHealth;
    Animator animator;

    void Start()
    {
        player = PlayerMovement.instance.transform;
        animator = GetComponentInChildren<Animator>();

        ResetAttack();
    }

    void Update()
    {
        if (Vector3.Distance(player.transform.position, transform.position) <= attackRange)
        {
            AttackPlayer();
        }
    }

    void AttackPlayer()
    {
        if (!readyToAttack || attacking) { return; }

        readyToAttack = false;
        attacking = true;

        animator.SetBool("Attack", true);

        Invoke(nameof(AttackRaycast), attackDelay);
        Invoke(nameof(ResetAttack), attackTime);
    }

    void ResetAttack()
    {
        attacking = false;
        readyToAttack = true;
        animator.SetBool("Attack", false);
    }

    void AttackRaycast()
    {
        Vector3 lookrotation = Quaternion.LookRotation(player.position).eulerAngles;
        transform.rotation.eulerAngles.Set(transform.rotation.x, lookrotation.y, transform.rotation.z);
        

        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, Vector3.Distance(player.transform.position, transform.position)))
        {
            if (hit.transform.tag == "Player")
            {
                playerHealth = hit.transform.GetComponent<PlayerHealth>();

                playerHealth.TakeDamage(attackDamage);
            }
        }
    }
}