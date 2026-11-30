using UnityEngine;

public class ArcherAI : MonoBehaviour
{
    private enum State
    {
        Follow,
        Approach,
        Shoot
    }

    [Header("Target")]
    [SerializeField] private Transform player;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private float detectionRange = 8f;

    [Header("Combat")]
    [SerializeField] private float attackRange = 6f;
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private float aimTime = 0.3f;
    [SerializeField] private float approachTimeout = 4f;
    [SerializeField] private float scanInterval = 0.5f;

    [Header("Arrow")]
    [SerializeField] private ArcherArrow arrowPrefab;
    [SerializeField] private Transform firePoint;

    private CompanionMovement movement;
    private Animator animator;
    private EnemyHealth targetEnemy;
    private State currentState;

    private float currentCooldown;
    private float scanTimer;
    private float aimTimer;
    private float approachTimer;

    private readonly Collider2D[] scanResults = new Collider2D[16];
    private ContactFilter2D enemyFilter;

    private void Awake()
    {
        movement = GetComponent<CompanionMovement>();
        animator = GetComponentInChildren<Animator>();

        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
                player = playerObject.transform;
        }

        enemyFilter = new ContactFilter2D();
        enemyFilter.SetLayerMask(enemyLayer);
        enemyFilter.useLayerMask = true;
        enemyFilter.useTriggers = true;

        currentState = State.Follow;
    }

    private void Update()
    {
        if (player == null)
            return;

        if (currentCooldown > 0f)
            currentCooldown -= Time.deltaTime;

        switch (currentState)
        {
            case State.Follow: HandleFollow(); break;
            case State.Approach: HandleApproach(); break;
            case State.Shoot: HandleShoot(); break;
        }

        UpdateAnimation();
    }

    private void HandleFollow()
    {
        movement.FollowTarget();
        movement.ResumeMovement();

        if (currentCooldown > 0f)
            return;

        scanTimer -= Time.deltaTime;
        if (scanTimer > 0f)
            return;
        scanTimer = scanInterval;

        targetEnemy = FindNearestEnemy();
        if (targetEnemy == null)
            return;

        if (IsInAttackRange(targetEnemy))
            StartShoot();
        else
        {
            approachTimer = approachTimeout;
            currentState = State.Approach;
        }
    }

    private void HandleApproach()
    {
        approachTimer -= Time.deltaTime;

        if (approachTimer <= 0f || targetEnemy == null)
        {
            ReturnToFollow(false);
            return;
        }

        // Enemy chạy quá xa khỏi Player thì bỏ mục tiêu
        float enemyToPlayer = Vector2.Distance(player.position, targetEnemy.transform.position);
        if (enemyToPlayer > detectionRange * 1.5f)
        {
            ReturnToFollow(false);
            return;
        }

        if (IsInAttackRange(targetEnemy))
        {
            StartShoot();
            return;
        }

        movement.SetDestination(targetEnemy.transform.position);
        movement.ResumeMovement();
    }

    private void StartShoot()
    {
        movement.StopMovement();
        movement.FaceTowards(targetEnemy.transform.position);

        aimTimer = aimTime;
        currentState = State.Shoot;
    }

    private void HandleShoot()
    {
        movement.StopMovement();

        if (targetEnemy == null)
        {
            ReturnToFollow(false);
            return;
        }

        movement.FaceTowards(targetEnemy.transform.position);

        aimTimer -= Time.deltaTime;
        if (aimTimer > 0f)
            return;

        FireArrow(targetEnemy.transform.position);
        ReturnToFollow(true);
    }

    private void FireArrow(Vector3 targetPosition)
    {
        if (arrowPrefab == null)
            return;

        Vector3 origin = firePoint != null ? firePoint.position : transform.position;
        Vector2 direction = (Vector2)targetPosition - (Vector2)origin;

        if (direction.sqrMagnitude < 0.0001f)
            direction = movement.FacingLeft ? Vector2.left : Vector2.right;

        ArcherArrow arrow = Instantiate(arrowPrefab, origin, Quaternion.identity);
        arrow.Fire(direction);
    }

    private EnemyHealth FindNearestEnemy()
    {
        int count = Physics2D.OverlapCircle(
            player.position,
            detectionRange,
            enemyFilter,
            scanResults
        );

        EnemyHealth nearest = null;
        float nearestDistance = Mathf.Infinity;

        for (int i = 0; i < count; i++)
        {
            EnemyHealth enemy = scanResults[i].GetComponentInParent<EnemyHealth>();
            if (enemy == null)
                continue;

            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = enemy;
            }
        }

        return nearest;
    }

    private bool IsInAttackRange(EnemyHealth enemy)
    {
        return Vector2.Distance(transform.position, enemy.transform.position) <= attackRange;
    }

    private void ReturnToFollow(bool fired)
    {
        targetEnemy = null;

        movement.FollowTarget();
        movement.ResumeMovement();

        currentCooldown = fired ? attackCooldown : 0.5f;
        currentState = State.Follow;
    }

    private void UpdateAnimation()
    {
        if (animator == null)
            return;

        bool isShooting = currentState == State.Shoot;
        bool isWalking = !isShooting && movement.IsMoving;
        bool isIdle = !isWalking && !isShooting;

        animator.SetBool("Idle", isIdle);
        animator.SetBool("Walk", isWalking);
        animator.SetBool("Attack", isShooting);
    }

    private void OnDrawGizmosSelected()
    {
        if (player != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(player.position, detectionRange);
        }

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}