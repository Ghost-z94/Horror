using UnityEngine;
using UnityEngine.AI;

public class Monster : MonoBehaviour
{
    private enum State
    {
        Patrol,
        Chase,
        Search
    }

    [Header("Referencias")]
    public Transform player;
    public LayerMask obstacleMask;
    public Transform[] patrolPoints;
    public Animator animator;

    [Header("Nombres de Parámetros (Animator)")]
    public string speedParam = "Speed";
    public string searchingParam = "IsSearching";
    public string attackTrigger = "Attack";

    [Header("Campo de Visión (FOV)")]
    public float viewRadius = 15f;
    [Range(0f, 360f)]
    public float viewAngle = 90f;
    public float eyeHeight = 1.5f;

    [Header("Velocidades")]
    public float patrolSpeed = 3.5f;
    public float chaseSpeed = 6.5f;

    [Header("Tiempos y Búsqueda")]
    public float waitAtWaypoint = 1.5f;
    public float searchSweepDuration = 2.5f;
    public float searchSweepAngle = 60f;
    public float sweepTurnSpeed = 120f;

    [Header("Ataque")]
    public float attackRange = 1.8f;
    public float hitForgivenessMargin = 0.35f;
    public int attackDamage = 25;
    public float attackCooldown = 1.2f;
    public AudioSource enemyAudioSource;
    public AudioClip attackClip;

    private NavMeshAgent agent;
    private Player playerScript;
    private State currentState = State.Patrol;

    private int currentWaypointIndex;
    private float waitTimer;
    private float sweepElapsed;
    private float searchBaseYaw;
    private bool isSweeping;
    private Vector3 lastKnownPosition;
    private float nextAttackTime = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.speed = patrolSpeed;
        agent.updateRotation = true;

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        if (enemyAudioSource == null)
        {
            enemyAudioSource = GetComponent<AudioSource>();
        }

        if (player != null)
        {
            playerScript = player.GetComponent<Player>();
        }
        else
        {
            playerScript = FindAnyObjectByType<Player>();
            if (playerScript != null)
            {
                player = playerScript.transform;
            }
        }

        if (patrolPoints != null && patrolPoints.Length > 0)
        {
            agent.SetDestination(patrolPoints[0].position);
        }
    }

    void Update()
    {
        if (playerScript != null && playerScript.IsDead)
        {
            agent.isStopped = true;
            UpdateAnimator();
            return;
        }

        if (player != null && CanSeePlayer())
        {
            lastKnownPosition = player.position;
            ResetSearchState();
            agent.updateRotation = true;
            currentState = State.Chase;
        }
        else if (currentState == State.Chase)
        {
            ResetSearchState();
            agent.updateRotation = true;
            agent.isStopped = false;
            agent.speed = chaseSpeed;
            agent.SetDestination(lastKnownPosition);
            currentState = State.Search;
        }

        switch (currentState)
        {
            case State.Patrol:
                HandlePatrol();
                break;

            case State.Chase:
                HandleChase();
                break;

            case State.Search:
                HandleSearch();
                break;
        }

        HandleAttack();
        UpdateAnimator();
    }

    private void HandlePatrol()
    {
        agent.isStopped = false;
        agent.stoppingDistance = 0.2f;
        agent.updateRotation = true;
        agent.speed = patrolSpeed;

        if (patrolPoints == null || patrolPoints.Length == 0)
            return;

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
        {
            waitTimer += Time.deltaTime;
            if (waitTimer >= waitAtWaypoint)
            {
                waitTimer = 0f;
                currentWaypointIndex = (currentWaypointIndex + 1) % patrolPoints.Length;
                agent.SetDestination(patrolPoints[currentWaypointIndex].position);
            }
        }
    }

    private void HandleChase()
    {
        if (player == null)
        {
            agent.isStopped = false;
            agent.updateRotation = true;
            currentState = State.Patrol;
            return;
        }

        float distanceToPlayer = GetFlatDistanceToPlayer();
        agent.updateRotation = true;
        agent.speed = chaseSpeed;

        // Se detiene un poco antes del límite máximo de ataque para no quedar justo en el borde
        float stopDist = Mathf.Max(0.5f, attackRange - 0.25f);
        agent.stoppingDistance = stopDist;

        if (distanceToPlayer <= attackRange)
        {
            agent.isStopped = true;
            FaceTargetFlat(player.position);
        }
        else
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
    }

    private void HandleSearch()
    {
        if (!isSweeping)
        {
            agent.isStopped = false;
            agent.stoppingDistance = 0.2f;
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
            {
                isSweeping = true;
                sweepElapsed = 0f;
                searchBaseYaw = transform.eulerAngles.y;
                agent.updateRotation = false;
            }
            return;
        }

        sweepElapsed += Time.deltaTime;
        float normalizedTime = Mathf.Clamp01(sweepElapsed / searchSweepDuration);

        float wave = Mathf.Sin(normalizedTime * Mathf.PI * 2f);
        float targetYaw = searchBaseYaw + wave * searchSweepAngle;
        Quaternion targetRotation = Quaternion.Euler(0f, targetYaw, 0f);

        transform.rotation = Quaternion.RotateTowards(
            transform.rotation,
            targetRotation,
            sweepTurnSpeed * Time.deltaTime
        );

        if (sweepElapsed >= searchSweepDuration)
        {
            ResetSearchState();
            agent.updateRotation = true;
            agent.isStopped = false;
            agent.speed = patrolSpeed;
            currentState = State.Patrol;

            if (patrolPoints != null && patrolPoints.Length > 0)
            {
                agent.SetDestination(patrolPoints[currentWaypointIndex].position);
            }
        }
    }

    private void HandleAttack()
    {
        if (player == null || playerScript == null || playerScript.IsDead) return;

        float distanceToPlayer = GetFlatDistanceToPlayer();
        if (distanceToPlayer <= attackRange)
        {
            FaceTargetFlat(player.position);

            if (Time.time >= nextAttackTime)
            {
                nextAttackTime = Time.time + attackCooldown;

                if (animator != null && !string.IsNullOrEmpty(attackTrigger))
                {
                    animator.ResetTrigger(attackTrigger);
                    animator.SetTrigger(attackTrigger);
                }
            }
        }
    }

    // Llamado desde el Animation Event en el frame de impacto del golpe
    public void OnAttackHit()
    {
        if (player == null || playerScript == null || playerScript.IsDead) return;

        float distanceToPlayer = GetFlatDistanceToPlayer();
        if (distanceToPlayer <= attackRange + hitForgivenessMargin)
        {
            playerScript.TakeDamage(attackDamage);

            if (enemyAudioSource != null && attackClip != null)
            {
                enemyAudioSource.PlayOneShot(attackClip);
            }
        }
    }

    private float GetFlatDistanceToPlayer()
    {
        Vector3 flatEnemyPos = new Vector3(transform.position.x, 0f, transform.position.z);
        Vector3 flatPlayerPos = new Vector3(player.position.x, 0f, player.position.z);
        return Vector3.Distance(flatEnemyPos, flatPlayerPos);
    }

    private void UpdateAnimator()
    {
        if (animator == null) return;

        float currentSpeed = 0f;
        if (agent != null && !agent.isStopped)
        {
            Vector3 horizontalVelocity = new Vector3(agent.velocity.x, 0f, agent.velocity.z);
            currentSpeed = horizontalVelocity.magnitude;
        }

        if (!string.IsNullOrEmpty(speedParam))
        {
            animator.SetFloat(speedParam, currentSpeed);
        }

        if (!string.IsNullOrEmpty(searchingParam))
        {
            animator.SetBool(searchingParam, currentState == State.Search && isSweeping);
        }
    }

    private void FaceTargetFlat(Vector3 targetPosition)
    {
        Vector3 direction = targetPosition - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(direction.normalized);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 10f * Time.deltaTime);
        }
    }

    private void ResetSearchState()
    {
        sweepElapsed = 0f;
        isSweeping = false;
    }

    private bool CanSeePlayer()
    {
        Vector3 eyePosition = transform.position + Vector3.up * eyeHeight;
        Vector3 targetPosition = player.position + Vector3.up * eyeHeight;

        Vector3 directionToPlayer = targetPosition - eyePosition;
        float distanceToPlayer = directionToPlayer.magnitude;

        if (distanceToPlayer > viewRadius)
            return false;

        Vector3 flatDirection = new Vector3(directionToPlayer.x, 0f, directionToPlayer.z).normalized;
        float angle = Vector3.Angle(transform.forward, flatDirection);
        if (angle > viewAngle * 0.5f)
            return false;

        if (Physics.Raycast(eyePosition, directionToPlayer.normalized, out RaycastHit hit, distanceToPlayer, obstacleMask))
        {
            return false;
        }

        return true;
    }

    void OnDrawGizmosSelected()
    {
        Vector3 eyePosition = transform.position + Vector3.up * eyeHeight;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(eyePosition, viewRadius);

        Vector3 leftBoundary = DirectionFromAngle(-viewAngle * 0.5f);
        Vector3 rightBoundary = DirectionFromAngle(viewAngle * 0.5f);

        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(eyePosition, eyePosition + leftBoundary * viewRadius);
        Gizmos.DrawLine(eyePosition, eyePosition + rightBoundary * viewRadius);

        if (player != null)
        {
            Gizmos.color = currentState == State.Chase ? Color.red : Color.green;
            Gizmos.DrawLine(eyePosition, player.position + Vector3.up * eyeHeight);
        }

        if (patrolPoints != null && patrolPoints.Length > 0)
        {
            Gizmos.color = Color.magenta;
            for (int i = 0; i < patrolPoints.Length; i++)
            {
                if (patrolPoints[i] == null) continue;
                Gizmos.DrawSphere(patrolPoints[i].position, 0.25f);

                Transform next = patrolPoints[(i + 1) % patrolPoints.Length];
                if (next != null)
                {
                    Gizmos.DrawLine(patrolPoints[i].position, next.position);
                }
            }
        }
    }

    private Vector3 DirectionFromAngle(float angleInDegrees)
    {
        float totalAngle = angleInDegrees + transform.eulerAngles.y;
        return new Vector3(Mathf.Sin(totalAngle * Mathf.Deg2Rad), 0f, Mathf.Cos(totalAngle * Mathf.Deg2Rad));
    }
}