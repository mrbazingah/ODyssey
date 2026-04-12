using System.Collections;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyMovement : MonoBehaviour
{
    [SerializeField] float updateSpeed = 0.1f; // How frequently the path to the target is calculated
    [SerializeField] bool isRanged;
    [SerializeField] LayerMask notEnemyLayers;
    [SerializeField] EnemyState DefaultState;
    [SerializeField] float playerDistanceTolerance;
    [SerializeField] float reverseDistance = 3f;

    NavMeshAgent agent;
    EnemyState state;
    Coroutine movementCoroutine;
    Transform player;
    RangedEnemy myRangedEnemy;
    CloseCombatEnemy myCloseCombatEnemy;
    float attackRange;
    bool lookAtPlayer;
    bool dead = false;
    Animator animator;


    public EnemyState State
    {
        get
        {
            return state;
        }
        set
        {
            OnStateChange?.Invoke(state, value);
            state = value;
        }
    }

    public delegate void StateChangeEvent(EnemyState oldState, EnemyState newState);
    public StateChangeEvent OnStateChange;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();

        animator = GetComponentInChildren<Animator>();

        OnStateChange += HandleStateChange;

        if (isRanged)
        {
            myRangedEnemy = GetComponent<RangedEnemy>();
            attackRange = myRangedEnemy.attackRange;
        }
        else
        {
            myCloseCombatEnemy = GetComponent<CloseCombatEnemy>();
            attackRange = myCloseCombatEnemy.attackRange;
        }
    }

    private void Start()
    {
        agent.stoppingDistance = attackRange;
        state = DefaultState;
        player = PlayerMovement.instance.transform;
        StartCoroutine(FollowTarget());
        Spawn();
        agent.updateRotation = true;
    }
    
    private void Update()
    {
        if (lookAtPlayer && !dead)
        {
            Vector3 playerXZPosition = new Vector3(player.position.x, transform.position.y, player.position.z);

            Quaternion lookRotation = Quaternion.LookRotation(playerXZPosition - transform.position);

            transform.rotation = Quaternion.Lerp(transform.rotation, lookRotation, agent.angularSpeed * Time.deltaTime);
        }
    }

    private void OnEnable()
    {
        if (player)
        {
            StartCoroutine(FollowTarget());
        }
        Spawn();
        agent.updateRotation = true;
    }

    private void OnDisable()
    {
        state = DefaultState;
    }

    public void Spawn()
    {
        OnStateChange?.Invoke(EnemyState.Spawn, DefaultState);
    }

    void HandleStateChange(EnemyState oldState, EnemyState newState)
    {
        if (oldState != newState)
        {
            if (movementCoroutine != null)
            {
                StopCoroutine(movementCoroutine);
            }

            switch (newState)
            {
                case EnemyState.Spawn:

                    break;

                case EnemyState.Chase:
                    state = EnemyState.Chase;

                    if (movementCoroutine != null)
                    {
                        StopCoroutine(movementCoroutine);
                    }

                    movementCoroutine = StartCoroutine(FollowTarget());
                    break;
            }
        }
    }

    IEnumerator FollowTarget()
    {
        while (enabled)
        {
            WaitForSeconds wait = new WaitForSeconds(updateSpeed);

            if (isRanged)
            {
                agent.updateRotation = true;

                float distanceToPlayer = Vector3.Distance(transform.position, player.position);

                // Make sure the enemy is always looking at the player when in line of sight
                Vector3 direction = (player.position - transform.position).normalized;

                if (Physics.Raycast(transform.position, direction, out RaycastHit hit, int.MaxValue, notEnemyLayers))
                {
                    if (hit.transform.tag == "Player")
                    {
                        lookAtPlayer = true;
                    }
                    else
                    {
                        lookAtPlayer = false;
                    }
                }

                if (distanceToPlayer < playerDistanceTolerance)
                {
                    agent.updateRotation = false;

                    agent.stoppingDistance = 0;

                    // Calculate the direction away from the player
                    Vector3 directionAwayFromPlayer = (transform.position - player.position).normalized;

                    // Determine the target position by moving in the opposite direction
                    Vector3 targetPosition = transform.position + directionAwayFromPlayer * reverseDistance;

                    // Set the destination to the target position
                    if (agent.enabled)
                    {
                        agent.SetDestination(targetPosition);
                    }

                    animator.SetBool("RunBackward", true);
                    animator.SetBool("RunForward", false);
                    animator.SetBool("Idle", false);
                }
                else
                {
                    agent.stoppingDistance = attackRange;

                    if (agent.destination.x != player.position.x && agent.destination.z != player.position.z)
                    {
                        agent.updateRotation = false;
                        animator.SetBool("RunBackward", true);
                        animator.SetBool("RunForward", false);
                        animator.SetBool("Idle", false);
                    }
                    else
                    {
                        agent.updateRotation = true;
                    }

                    if (agent.enabled)
                    {
                        agent.SetDestination(player.position);
                    }

                    animator.SetBool("RunBackward", false);
                    animator.SetBool("RunForward", true);
                    animator.SetBool("Idle", false);

                }

                // Check if the agent is not moving
                if (agent.velocity == Vector3.zero)
                {
                    animator.SetBool("RunBackward", false);
                    animator.SetBool("RunForward", false);
                    animator.SetBool("Idle", true);
                }
            }
            else if (player)
            {
                if (agent.enabled)
                {
                    agent.SetDestination(player.position);
                }
            }
            yield return wait;
        }
    }

    public void StopMovement()
    {
        agent.isStopped = true;
        agent.updateRotation = false;
        lookAtPlayer = false;
        if (isRanged)
        {
            animator.SetBool("RunBackward", false);
            animator.SetBool("RunForward", false);
            animator.SetBool("Idle", true);

            myRangedEnemy.StopShooting();
        }
    }

    public void Die()
    {
        dead = true;
        StopMovement();
    }
}