
using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public enum State { Patrol, Chase, Attack }
    public State currentState = State.Patrol;

    [Header("References")]
    public Transform[] patrolPoints;
    public Transform player;

    [Header("Settings")]
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4f;
    public float chaseDistance = 8f;
    public float attackDistance = 2f;
    public float attackCooldown = 1f;

    [Header("Damage")]
    public float damage = 20f;
    private PlayerHealth playerHealth;

    [Header("State Materials")]
    public Material patrolMaterial;
    public Material chaseMaterial;
    public Material attackMaterial;

    private Renderer rend;
    private NavMeshAgent agent;

    private int patrolIndex = 0;
    private float attackTimer = 0f;

    void Start()
    {
        playerHealth = player.GetComponent<PlayerHealth>();
        rend = GetComponent<Renderer>();
        agent = GetComponent<NavMeshAgent>();

        rend.material = patrolMaterial;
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
        rend.material = patrolMaterial;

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
        rend.material = chaseMaterial;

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
        rend.material = attackMaterial;

        transform.LookAt(player);

        float dist = Vector3.Distance(transform.position, player.position);

        if (dist > attackDistance)
        {
            currentState = State.Chase;
            return;
        }

        if (attackTimer <= 0f)
        {
            playerHealth.TakeDamage(damage);

            attackTimer = attackCooldown;
        }
    }

    void MoveTowards(Vector3 target, float speed)
    {
        Vector3 dir = (target - transform.position).normalized;
        transform.position += dir * speed * Time.deltaTime;
        transform.LookAt(target);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseDistance);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackDistance);
    }
}
