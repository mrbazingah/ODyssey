using UnityEngine;


public class RangedEnemy : MonoBehaviour
{
    [Header("Attacking")]
    [field: SerializeField] public float attackRange { get; private set; }
    [SerializeField] float timeBetweenShots;
    [SerializeField] LayerMask attackLayer;
    [SerializeField] Transform shootingPoint;

    [Header("Projectile")]
    [SerializeField] GameObject projectile;
    [SerializeField] float projectileSpeed;

    Transform player;
    bool shooting = false;
    bool readyToShoot = true;
    bool canShoot = true;

    void Start()
    {
        player = PlayerMovement.instance.transform;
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
        if (!readyToShoot || shooting || !canShoot) { return; }

        readyToShoot = false;
        shooting = true;

        Rigidbody projectileRigidbody = Instantiate(projectile, shootingPoint.position, Quaternion.identity).GetComponent<Rigidbody>();
        projectileRigidbody.AddForce(transform.forward * projectileSpeed, ForceMode.Impulse);

        Invoke(nameof(ResetAttack), timeBetweenShots);
    }

    void ResetAttack()
    {
        shooting = false;
        readyToShoot = true;
    }

    public void StopShooting()
    {
        canShoot = false;
    }
}