using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public enum State { Patrol, Chase, Attack }
    public State currentState = State.Patrol;

    [Header("References")]
    public Transform[] patrolPoints;
    public Transform player;

    [Header("Gizmo Settings")]
    public float gizmoCenterHeight = 1f;

    [Header("Settings")]
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4f;
    public float chaseDistance = 6f;
    public float attackDistance = 2f;
    public float attackCooldown = 1f;

    [Header("Damage")]
    public float damage = 10f;
    private PlayerHealth playerHealth;

    private NavMeshAgent agent;
    private Animator animator;

    private int patrolIndex = 0;
    private float attackTimer = 0f;

    void Start()
    {
        playerHealth = player.GetComponent<PlayerHealth>();
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();

    }

    void Update()
    {
        switch (currentState)
        {
            case State.Patrol:
                Patrol();
                break;

            case State.Chase:
                Chase();
                break;

            case State.Attack:
                Attack();
                break;
        }

        attackTimer -= Time.deltaTime;
    }

    void Patrol()
    {
        animator.SetBool("IsWalking", true);
        animator.SetBool("IsRunning", false);
        agent.isStopped = false;
        agent.speed = patrolSpeed;

        Transform point = patrolPoints[patrolIndex];

        agent.SetDestination(point.position);

        if (!agent.pathPending && agent.remainingDistance < 0.3f)
        {
            patrolIndex = (patrolIndex + 1) % patrolPoints.Length;
        }

        if (Vector3.Distance(transform.position, player.position) < chaseDistance)
        {
            currentState = State.Chase;
        }
    }

    void Chase()
    {
        animator.SetBool("IsWalking", false);
        animator.SetBool("IsRunning", true);
        agent.isStopped = false;
        agent.speed = chaseSpeed;

        agent.SetDestination(player.position);

        float dist = Vector3.Distance(transform.position, player.position);

        if (dist > chaseDistance + 2f)
        {
            currentState = State.Patrol;
        }

        if (dist < attackDistance)
        {
            currentState = State.Attack;
        }
    }

    void Attack()
    {
        agent.isStopped = true;

        animator.SetBool("IsWalking", false);
        animator.SetBool("IsRunning", false);

        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.01f)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }

        float dist = Vector3.Distance(transform.position, player.position);

        if (dist > attackDistance)
        {
            agent.isStopped = false;
            currentState = State.Chase;
            return;
        }

        if (attackTimer <= 0f)
        {
            playerHealth.TakeDamage(damage);
            attackTimer = attackCooldown;
        }
    }



    void OnDrawGizmosSelected()
   {
      Vector3 center = transform.position + Vector3.up * gizmoCenterHeight;

      Gizmos.color = Color.yellow;
      Gizmos.DrawWireSphere(center, chaseDistance);

      Gizmos.color = Color.red;
      Gizmos.DrawWireSphere(center, attackDistance);
  }
}