using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class SlimeAI : MonoBehaviour
{
    public enum State
    {
        Patrol,
        Chase,
        Attack
    }

    public State currentState;

    [Header("References")]
    public Transform player;
    private NavMeshAgent agent;
    private Animator animator;

    [Header("Ranges")]
    public float detectRange = 10f;
    public float attackRange = 2f;

    [Header("Patrol")]
    public float patrolRadius = 8f;
    public float patrolDelay = 2f;
    public float patrolSpeed = 3.5f;

    [Header("Chase")]
    public float chaseSpeed = 5f;
    public float maxChaseTime = 3f;

    [Header("Cooldown")]
    public float chaseCooldown = 5f;

    [Header("Combat")]
    public int attackDamage = 20;
    public float attackInterval = 2f;

    private float attackTimer;
    private PlayerHealth playerHealth;

    private float patrolTimer;
    private float chaseTimer;
    private float cooldownTimer;

    private bool canChase = true;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponentInChildren<Animator>();
    }

    private void Start()
    {
        currentState = State.Patrol;
        agent.stoppingDistance = attackRange - 0.1f;

        playerHealth = player.GetComponent<PlayerHealth>();
    }

    private void Update()
    {
        if (player == null || !agent.isOnNavMesh) return;

        float distance = Vector3.Distance(transform.position, player.position);

        // 🔥 쿨타임 처리
        if (!canChase)
        {
            cooldownTimer += Time.deltaTime;

            if (cooldownTimer >= chaseCooldown)
            {
                canChase = true;
                cooldownTimer = 0f;
            }
        }

        switch (currentState)
        {
            case State.Patrol:
                Patrol(distance);
                break;

            case State.Chase:
                Chase(distance);
                break;

            case State.Attack:
                Attack(distance);
                break;
        }

        UpdateAnimator();
    }

    private void Patrol(float distance)
    {
        agent.speed = patrolSpeed;

        patrolTimer += Time.deltaTime;

        if (!agent.hasPath || patrolTimer >= patrolDelay)
        {
            Vector3 randomPoint = Random.insideUnitSphere * patrolRadius;
            randomPoint.y = 0f;
            randomPoint += transform.position;

            if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, patrolRadius, NavMesh.AllAreas))
            {
                agent.SetDestination(hit.position);
            }

            patrolTimer = 0f;
        }

        // 🔥 쿨타임 끝났을 때만 추적 가능
        if (distance <= detectRange && canChase)
        {
            currentState = State.Chase;
            chaseTimer = 0f;
        }
    }

    private void Chase(float distance)
    {
        agent.speed = chaseSpeed;

        chaseTimer += Time.deltaTime;
        agent.SetDestination(player.position);

        if (distance <= attackRange)
        {
            currentState = State.Attack;
        }

        // 🔥 3초 지나면 추적 종료 + 쿨타임 시작
        if (chaseTimer >= maxChaseTime)
        {
            currentState = State.Patrol;
            canChase = false;
            cooldownTimer = 0f;
        }
    }

    private void Attack(float distance)
    {
        agent.ResetPath();

        attackTimer += Time.deltaTime;

        if (distance <= attackRange)
        {
            if (attackTimer >= attackInterval)
            {
                playerHealth.TakeDamage(attackDamage);
                attackTimer = 0f;
            }
        }
        else
        {
            currentState = State.Chase;
            chaseTimer = 0f;
        }
    }

    private void UpdateAnimator()
    {
        if (animator == null) return;
        animator.SetFloat("Speed", agent.velocity.magnitude);
    }
}

