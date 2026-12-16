using System.Collections;
using Pathfinding;
using UnityEngine;

public class ThornSlimeAI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform target;
    [SerializeField] private GameObject thornProjectilePrefab;

    [Header("Movement")]
    [SerializeField] private float walkSpeed;
    [SerializeField] private float jumpSpeed;

    [SerializeField] private float jumpDistance;
    [SerializeField] private float attackDistance;

    [SerializeField] private float minWalkTime;
    [SerializeField] private float maxWalkTime;

    [SerializeField] private float minIdleTime;
    [SerializeField] private float maxIdleTime;

    [Header("Jump")]
    [Tooltip("Timeout an toàn cho Jump. Phải >= độ dài clip Jump.")]
    [SerializeField] private float jumpDuration = 1.5f;
    [SerializeField] private Collider2D bodyCollider;

    [Header("Jump Burst")]
    [SerializeField] private ThornSlimeBullet bulletPrefab;
    [SerializeField] private int bulletCount = 6;
    [SerializeField] private float bulletSpawnRadius = 0.5f;

    [Header("Attack")]
    [Tooltip("Timeout an toàn cho Attack. Phải > thời gian event + 1s bắn gai.")]
    [SerializeField] private float attackTimeout = 4f;
    [SerializeField] private float projectileInterval = 0.5f;
    [SerializeField] private int projectileCount = 3;

    private Path path;
    private Seeker seeker;
    private Rigidbody2D rb;
    private Animator animator;

    private int currentWaypoint;
    private float nextWaypointDistance = 0.3f;

    private bool isFacingRight = true;

    private bool isActionRunning;
    private bool isJumping;
    private bool isAttacking;

    private Coroutine actionCoroutine;
    private Coroutine projectileCoroutine;

    private int nextDecideFrame;

    public enum States
    {
        Walk,
        Idle,
        Attack,
        Jump
    }

    [SerializeField] private States currentState;
    [SerializeField] private States previousState;

    #region Unity Callbacks

    private void Awake()
    {
        seeker = GetComponent<Seeker>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        if (bodyCollider == null)
            bodyCollider = GetComponent<Collider2D>();
    }

    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
            target = player.transform;

        InvokeRepeating(nameof(UpdatePath), 0f, 0.5f);

        currentState = States.Walk;
        previousState = currentState;
    }

    private void OnDisable()
    {
        // Coroutine tự dừng khi object bị disable, nên phải reset thủ công
        // để lần enable sau không bị kẹt isActionRunning = true.
        actionCoroutine = null;
        projectileCoroutine = null;
        isJumping = false;
        isAttacking = false;
        isActionRunning = false;

        EnableCollider();

        if (animator != null)
        {
            animator.SetBool("Jump", false);
            animator.SetBool("Attack", false);
        }
    }

    private void Update()
    {
        if (target == null)
            return;

        HandleFlip();

        if (currentState != previousState)
        {
            HandleStateTransition(currentState, previousState);
            previousState = currentState;
        }

        if (isActionRunning)
            return;

        if (Time.frameCount < nextDecideFrame)
            return;

        DecideNextAction();
    }

    private void FixedUpdate()
    {
        if (path == null)
            return;

        if (currentState != States.Walk)
        {
            if (!isJumping)
                rb.linearVelocity = Vector2.zero;

            return;
        }

        Walk();
    }

    #endregion

    #region Action Core

    private void ForceEndAction()
    {
        ResetActionState();

        // Chờ 2 frame để Animator thấy Jump/Attack = false rồi mới chọn hành động tiếp
        nextDecideFrame = Time.frameCount + 2;
        isActionRunning = false;
    }

    private void ResetActionState()
    {
        if (actionCoroutine != null)
            StopCoroutine(actionCoroutine);

        if (projectileCoroutine != null)
            StopCoroutine(projectileCoroutine);

        actionCoroutine = null;
        projectileCoroutine = null;

        isJumping = false;
        isAttacking = false;

        animator.SetBool("Jump", false);
        animator.SetBool("Attack", false);

        EnableCollider();
        rb.linearVelocity = Vector2.zero;
    }

    private void BeginAction(States state, IEnumerator routine)
    {
        ResetActionState(); // đảm bảo không có gì chồng lên nhau

        currentState = state;
        isActionRunning = true;
        actionCoroutine = StartCoroutine(routine);
    }

    #endregion

    #region Decision

    private void DecideNextAction()
    {
        float distance = Vector2.Distance(transform.position, target.position);

        if (distance > jumpDistance)
        {
            BeginAction(States.Walk, WalkRoutine());
            return;
        }

        if (distance <= attackDistance)
        {
            DecideInAttackRange();
            return;
        }

        DecideInJumpRange();
    }

    private void DecideInJumpRange()
    {
        float roll = Random.Range(0f, 100f);

        if (roll < 50f)
            BeginAction(States.Walk, WalkRoutine());
        else if (roll < 80f)
            BeginAction(States.Idle, IdleRoutine());
        else
            BeginAction(States.Jump, JumpRoutine());
    }

    private void DecideInAttackRange()
    {
        float roll = Random.Range(0f, 100f);

        if (roll < 40f)
            BeginAction(States.Attack, AttackRoutine());
        else if (roll < 70f)
            BeginAction(States.Walk, WalkRoutine());
        else
            BeginAction(States.Idle, IdleRoutine());
    }

    #endregion

    #region Walk

    private IEnumerator WalkRoutine()
    {
        float duration = Random.Range(minWalkTime, maxWalkTime);
        yield return new WaitForSeconds(duration);

        actionCoroutine = null;
        if (currentState == States.Walk)
            isActionRunning = false;
    }

    private void Walk()
    {
        if (path == null)
            return;

        if (currentWaypoint >= path.vectorPath.Count)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        float distance = Vector2.Distance(rb.position, path.vectorPath[currentWaypoint]);

        if (distance < nextWaypointDistance)
        {
            currentWaypoint++;

            if (currentWaypoint >= path.vectorPath.Count)
            {
                rb.linearVelocity = Vector2.zero;
                return;
            }
        }

        Vector2 direction =
            ((Vector2)path.vectorPath[currentWaypoint] - rb.position).normalized;

        rb.linearVelocity = direction * walkSpeed;
    }

    #endregion

    #region Idle

    private IEnumerator IdleRoutine()
    {
        rb.linearVelocity = Vector2.zero;

        float duration = Random.Range(minIdleTime, maxIdleTime);
        yield return new WaitForSeconds(duration);

        actionCoroutine = null;
        if (currentState == States.Idle)
            isActionRunning = false;
    }

    #endregion

    #region Jump

    private IEnumerator JumpRoutine()
    {
        isJumping = true;
        rb.linearVelocity = Vector2.zero;
        animator.SetBool("Jump", true);

        float timeout = jumpDuration > 0f ? jumpDuration : 2f;
        float timer = 0f;

        while (isJumping && timer < timeout)
        {
            timer += Time.fixedDeltaTime;

            if (path != null && currentWaypoint < path.vectorPath.Count)
            {
                float distance = Vector2.Distance(rb.position, path.vectorPath[currentWaypoint]);

                if (distance < nextWaypointDistance)
                    currentWaypoint++;

                if (currentWaypoint < path.vectorPath.Count)
                {
                    Vector2 direction =
                        ((Vector2)path.vectorPath[currentWaypoint] - rb.position).normalized;

                    rb.linearVelocity = direction * jumpSpeed;
                }
            }

            yield return new WaitForFixedUpdate();
        }

        // Event không tới (hoặc hết giờ) -> tự kết thúc.
        actionCoroutine = null;
        ForceEndAction();
    }

    public void DisableCollider()
    {
        if (!isJumping) return; // bỏ qua event muộn/thừa

        if (bodyCollider != null)
            bodyCollider.enabled = false;
    }

    public void EnableCollider()
    {
        if (bodyCollider != null)
            bodyCollider.enabled = true;
    }

    public void CancelJumpAnimation()
    {
        if (!isJumping) return;

        SpawnBulletRing();
        ForceEndAction();
    }

    #endregion

    #region Attack

    private IEnumerator AttackRoutine()
    {
        isAttacking = true;
        rb.linearVelocity = Vector2.zero;
        animator.SetBool("Attack", true);

        float timer = 0f;
        while (isAttacking && timer < attackTimeout)
        {
            timer += Time.deltaTime;
            yield return null;
        }

        actionCoroutine = null;
        ForceEndAction();
    }

    public void StartProjectileSequence()
    {
        if (!isAttacking || projectileCoroutine != null) return;

        projectileCoroutine = StartCoroutine(ProjectileSequence());
    }

    private IEnumerator ProjectileSequence()
    {
        for (int i = 0; i < projectileCount; i++)
        {
            SpawnThornProjectile();

            if (i < projectileCount - 1)
                yield return new WaitForSeconds(projectileInterval);
        }

        projectileCoroutine = null;
        FinishAttack();
    }

    public void SpawnThornProjectile()
    {
        if (target == null || thornProjectilePrefab == null)
            return;

        Instantiate(thornProjectilePrefab, target.position, Quaternion.identity);
    }

    private void SpawnBulletRing()
    {
        if (bulletPrefab == null || bulletCount <= 0) return;

        float angleStep = 360f / bulletCount;

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = i * angleStep * Mathf.Deg2Rad;
            Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            Vector2 spawnPosition = (Vector2)transform.position + direction * bulletSpawnRadius;

            ThornSlimeBullet bullet = Instantiate(bulletPrefab, spawnPosition, Quaternion.identity);
            bullet.Launch(direction);
        }
    }

    public void FinishAttack()
    {
        if (!isAttacking) return;

        if (projectileCoroutine != null) return;

        ForceEndAction();
    }

    #endregion

    #region Pathfinding

    private void UpdatePath()
    {
        if (target == null)
            return;

        if (!seeker.IsDone())
            return;

        seeker.StartPath(rb.position, target.position, OnPathComplete);
    }

    private void OnPathComplete(Path p)
    {
        if (p.error)
            return;

        path = p;
        currentWaypoint = 0;
    }

    #endregion

    private void HandleStateTransition(States current, States previous)
    {
        //
    }

    #region Flip

    private void HandleFlip()
    {
        if (rb.linearVelocity.x < -0.01f && isFacingRight)
            Flip();
        else if (rb.linearVelocity.x > 0.01f && !isFacingRight)
            Flip();
    }

    private void Flip()
    {
        isFacingRight = !isFacingRight;

        Vector3 scale = transform.localScale;
        scale.x *= -1f;
        transform.localScale = scale;
    }

    #endregion
}