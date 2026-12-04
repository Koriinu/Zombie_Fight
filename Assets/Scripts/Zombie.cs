using System;
using UnityEngine;
using UnityEngine.AI;

// Chases the player over the NavMesh and hits them when close enough.
// Needs: NavMeshAgent + Health on the same object. The player needs the "Player" tag
// (or a spawner can call SetTarget).
[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Health))]
public class Zombie : MonoBehaviour
{
    // The wave spawner listens to this to count kills.
    public static event Action<Zombie> Died;

    [Header("Movement")]
    [SerializeField] float moveSpeed = 3f;
    [SerializeField] float pathUpdateInterval = 0.2f;

    [Header("Attack")]
    [SerializeField] float attackRange = 1.8f;
    [SerializeField] float attackDamage = 10f;
    [SerializeField] float attackCooldown = 1f;

    [Header("Death")]
    [SerializeField] float despawnDelay = 0.5f;

    Transform target;
    Health targetHealth;
    NavMeshAgent agent;
    Health health;
    SimpleTimer attackTimer;
    SimpleTimer pathTimer;
    bool dead;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        health = GetComponent<Health>();

        agent.speed = moveSpeed;
        agent.stoppingDistance = attackRange * 0.7f;

        attackTimer = new SimpleTimer(attackCooldown);
        attackTimer.Tick(attackCooldown); // ready to attack on arrival
        pathTimer = new SimpleTimer(pathUpdateInterval);
        pathTimer.Tick(pathUpdateInterval); // pick a path on the first frame

        health.onDied.AddListener(HandleDied);
    }

    void Start()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindWithTag("Player");
            if (player != null)
            {
                SetTarget(player.transform);
            }
        }

        if (target == null)
        {
            Debug.LogError("Zombie: no target. Give the player object the 'Player' tag.", this);
            enabled = false;
        }
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        targetHealth = newTarget.GetComponentInParent<Health>();
    }

    void Update()
    {
        if (dead || target == null) return;

        float dt = Time.deltaTime;
        attackTimer.Tick(dt);
        pathTimer.Tick(dt);

        if (pathTimer.IsFinished && agent.isOnNavMesh)
        {
            agent.SetDestination(target.position);
            pathTimer.Reset();
        }

        // Flat distance, so height differences don't matter.
        Vector3 toTarget = target.position - transform.position;
        toTarget.y = 0f;

        if (toTarget.magnitude <= attackRange
            && attackTimer.IsFinished
            && targetHealth != null
            && !targetHealth.IsDead)
        {
            targetHealth.TakeDamage(attackDamage);
            attackTimer.Reset();
        }
    }

    void HandleDied()
    {
        if (dead) return;
        dead = true;

        agent.enabled = false;

        // Turn off colliders so bullets and the player pass through the body.
        foreach (Collider c in GetComponentsInChildren<Collider>())
        {
            c.enabled = false;
        }

        Died?.Invoke(this);
        Destroy(gameObject, despawnDelay);
    }
}
