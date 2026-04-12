using UnityEngine;
using UnityEngine.AI;

public class Target : MonoBehaviour
{
    [SerializeField] float health;
    [SerializeField] float deathAnimationLength = 4.2f;

    [Header("Loot")]
    [SerializeField] Transform lootSpawnPoint;
    [SerializeField] GameObject lootItem;

    bool isDead = false;
    bool hasDropped = false;
    Animator animator;
    EnemyMovement enemyMovement;
    CapsuleCollider myCapsuleCollider;
    NavMeshAgent myNavMeshAgent;

    private void Start()
    {
        myCapsuleCollider = GetComponent<CapsuleCollider>();
        myNavMeshAgent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
        enemyMovement = GetComponent<EnemyMovement>();
    }

    public void TakeDamage(float damage)
    {
        health -= damage;

        if (health <= 0 && !isDead)
        {
            DropLoot();
            animator.SetTrigger("Die");
            enemyMovement.Die();
            isDead = true;
            myCapsuleCollider.enabled = false;
            myNavMeshAgent.enabled = false;
            Destroy(gameObject, deathAnimationLength);
        }
    }

    void DropLoot()
    {
        if (lootItem != null && !hasDropped)
        {
            Instantiate(lootItem, lootSpawnPoint.position, Quaternion.identity);
            hasDropped = true;
        }
    }
}