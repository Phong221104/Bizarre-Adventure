
using System.Collections.Generic;
using UnityEngine;

public class KnightAI : MonoBehaviour
{
    private enum State
    {
        Follow,
        Approach,
        PrepareAttack,
        Attack
    }

    [Header("Target")]
    [SerializeField] private Transform player;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private float detectionRange;

    [Header("Combat")]
    [SerializeField] private int damage;
    [SerializeField] private float attackCooldown;
    [SerializeField] private float approachDistance;
    [SerializeField] private float attackRange;
    [SerializeField] private float prepareTime;
    [SerializeField] private float attackTimeout = 2f;
    private float attackTimer;
    private int approachSide;

    [Header("Attack")]
    [SerializeField] private Transform attackPoint;
    private float attackPointBaseX;
    [SerializeField] private float attackRadius;

    private float approachTimer;
    [SerializeField] private float approachTimeout = 4f;

    private CompanionMovement movement;
    private Animator animator;

    private EnemyHealth targetEnemy;
    private State currentState;

    private float currentCooldown;
    private float prepareTimer;

    private readonly HashSet<EnemyHealth> hitEnemies =
        new HashSet<EnemyHealth>();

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
        if (attackPoint != null) attackPointBaseX = Mathf.Abs(attackPoint.localPosition.x);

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
            case State.Follow:
                HandleFollow();
                break;

            case State.Approach:
                HandleApproach();
                break;

            case State.PrepareAttack:
                HandlePrepareAttack();
                break;

            case State.Attack:
                movement.StopMovement();
                attackTimer -= Time.deltaTime;
                if (attackTimer <= 0f) ReturnToFollow();
                break;
        }

        UpdateAnimation();
        UpdateAttackPointSide();
    }

    private void HandleFollow()
    {
        movement.FollowTarget();
        movement.ResumeMovement();

        if (currentCooldown > 0f)
            return;

        targetEnemy = FindNearestEnemy();

        if (targetEnemy == null)
        {
            currentCooldown = 1f;
            return;
        }

        approachSide = transform.position.x < targetEnemy.transform.position.x ? -1 : 1;
        approachTimer = approachTimeout;
        currentState = State.Approach;
    }

    private void HandleApproach()
    {
        approachTimer -= Time.deltaTime;
        if (approachTimer <= 0f || targetEnemy == null)
        {
            ReturnToFollow();
            return;
        }

        Vector3 approachPosition = GetApproachPosition();
        movement.SetDestination(approachPosition);
        movement.ResumeMovement();

        float distToPoint = Vector2.Distance(transform.position, approachPosition);
        float distToEnemy = Vector2.Distance(transform.position, targetEnemy.transform.position);

        // Tới điểm HOẶC đã nằm trong tầm đánh thì dừng lại
        bool arrived = distToPoint <= approachDistance ||
                       distToEnemy <= attackRange + approachDistance;

        // Hoặc đã đứng yên (path hết) mà vẫn trong tầm chấp nhận được
        bool stoppedNearby = !movement.IsMoving && distToEnemy <= attackRange * 1.5f;

        if (arrived || stoppedNearby)
        {
            movement.StopMovement();
            prepareTimer = prepareTime;
            currentState = State.PrepareAttack;
        }
    }

    private void HandlePrepareAttack()
    {
        movement.StopMovement();

        if (targetEnemy == null)
        {
            ReturnToFollow();
            return;
        }

        movement.FaceTowards(targetEnemy.transform.position);

        prepareTimer -= Time.deltaTime;

        if (prepareTimer <= 0f)
        {
            hitEnemies.Clear();
            currentState = State.Attack;
        }

        hitEnemies.Clear();
        attackTimer = attackTimeout;
        currentState = State.Attack;
    }

    private EnemyHealth FindNearestEnemy()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(
            transform.position,
            detectionRange,
            enemyLayer
        );

        EnemyHealth nearestEnemy = null;
        float nearestDistance = Mathf.Infinity;

        foreach (Collider2D enemyCollider in enemies)
        {
            EnemyHealth enemy =
                enemyCollider.GetComponentInParent<EnemyHealth>();

            if (enemy == null)
                continue;

            float distance = Vector2.Distance(
                player.position,
                enemy.transform.position
            );

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestEnemy = enemy;
            }
        }

        return nearestEnemy;
    }

    private Vector3 GetApproachPosition()
    {
        return targetEnemy.transform.position +
               Vector3.right * (approachSide * attackRange);
    }

    private void UpdateAttackPointSide()
    {
        if (attackPoint == null) return;
        Vector3 p = attackPoint.localPosition;
        p.x = movement.FacingLeft ? -attackPointBaseX : attackPointBaseX;
        attackPoint.localPosition = p;
    }

    public void AttackHit()
    {
        if (currentState != State.Attack || attackPoint == null)
            return;

        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(
            attackPoint.position,
            attackRadius,
            enemyLayer
        );

        foreach (Collider2D hitCollider in hitColliders)
        {
            EnemyHealth enemy =
                hitCollider.GetComponentInParent<EnemyHealth>();

            if (enemy == null || !hitEnemies.Add(enemy))
                continue;

            enemy.TakeDamage(damage);
        }
    }

    public void AttackFinished()
    {
        if (currentState != State.Attack)
            return;

        ReturnToFollow();
    }

    private void ReturnToFollow()
    {
        targetEnemy = null;

        movement.FollowTarget();
        movement.ResumeMovement();

        currentCooldown = attackCooldown;
        currentState = State.Follow;
    }

    private void UpdateAnimation()
    {
        if (animator == null)
            return;

        bool isAttacking = currentState == State.Attack;

        bool isWalking =
            currentState == State.Follow ||
            currentState == State.Approach
                ? movement.IsMoving
                : false;

        bool isIdle = !isWalking && !isAttacking;

        animator.SetBool("Idle", isIdle);
        animator.SetBool("Walk", isWalking);
        animator.SetBool("Attack", isAttacking);
    }

    private void OnDrawGizmosSelected()
    {
        if (player != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRange);   // DetectRange
        }

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);       // AttackRange

        if (attackPoint != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius); // AttackRadius
        }
    }
}
