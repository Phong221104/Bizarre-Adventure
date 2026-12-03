using System.Collections;
using Pathfinding;
using UnityEngine;

public class EliteOrcAI : MonoBehaviour
{
    private enum State { Locomotion, Attack, Spin, Recover, Dead }

    private int currentAnim;

    [Header("Hitboxes")]
    [SerializeField] private GameObject attackHitbox;
    [SerializeField] private GameObject spinHitbox;

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float spinSpeed = 6f;
    [SerializeField] private float nextWaypointDistance = 0.3f;

    [Header("Attack")]
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float attackWindup = 0.4f;
    [SerializeField] private float attackActive = 0.2f;
    [SerializeField] private float attackRecovery = 0.6f;
    [SerializeField] private float attackCooldown = 2f;

    [Header("Spin")]
    [SerializeField] private float spinTriggerRange = 8f;
    [SerializeField] private float spinStartup = 0.25f;        // frame đầu của clip (chuẩn bị)
    [SerializeField] private float spinChaseDuration = 2f;     // frame giữa (đã lặp): lao tới + hitbox + miễn đạn
    [SerializeField] private float spinEnding = 0.25f;         // frame cuối của clip (kết thúc)
    [SerializeField] private float spinRecovery = 1.5f;
    [SerializeField] private float spinCooldown = 8f;

    [Header("Decision")]
    [SerializeField] private float thinkDelay = 0.3f;
    [Range(0f, 1f)][SerializeField] private float spinChance = 0.4f;

    private static readonly int IdleHash = Animator.StringToHash("EliteOrc_Idle");
    private static readonly int WalkHash = Animator.StringToHash("EliteOrc_Walk");
    private static readonly int AttackHash = Animator.StringToHash("EliteOrc_Attack");
    private static readonly int SpinHash = Animator.StringToHash("EliteOrc_Spin");
    private static readonly int DeathHash = Animator.StringToHash("EliteOrc_Death");

    private Transform target;
    private Rigidbody2D rb;
    private Animator animator;
    private Seeker seeker;
    private Path path;
    private int currentWaypoint;

    private State state = State.Locomotion;
    private float nextActionTime;
    private float nextAttackTime;
    private float nextSpinTime;
    private bool facingRight = true;

    public bool BulletImmune { get; private set; }

    private void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        seeker = GetComponent<Seeker>();
        rb.gravityScale = 0;

        currentAnim = IdleHash;

        EndAction();
        InvokeRepeating(nameof(UpdatePath), 0f, 0.5f);
    }

    private void Update()
    {
        if (state != State.Locomotion || target == null)
            return;

        FaceTarget();

        if (Time.time < nextActionTime)
            return;

        float dist = Vector2.Distance(transform.position, target.position);
        bool canAttack = dist <= attackRange && Time.time >= nextAttackTime;
        bool canSpin = dist <= spinTriggerRange && Time.time >= nextSpinTime;

        if (canAttack && canSpin)
            StartCoroutine(Random.value < spinChance ? SpinRoutine() : AttackRoutine());
        else if (canAttack)
            StartCoroutine(AttackRoutine());
        else if (canSpin)
            StartCoroutine(SpinRoutine());
    }

    private void FixedUpdate()
    {
        if (state != State.Locomotion)
            return;

        bool moving = MoveAlongPath(walkSpeed);

        if (!moving)
            rb.linearVelocity = Vector2.zero;

        PlayAnim(moving ? WalkHash : IdleHash);
    }

    // ================= Hành động =================

    private IEnumerator AttackRoutine()
    {
        state = State.Attack;
        rb.linearVelocity = Vector2.zero;
        FaceTarget();                                   // khóa hướng trong suốt đòn chém
        currentAnim = AttackHash;
        animator.Play(AttackHash, 0, 0f);

        yield return new WaitForSeconds(attackWindup);
        attackHitbox.SetActive(true);
        yield return new WaitForSeconds(attackActive);
        attackHitbox.SetActive(false);

        nextAttackTime = Time.time + attackCooldown;
        yield return Recover(attackRecovery);
    }

    private IEnumerator SpinRoutine()
    {
        state = State.Spin;
        rb.linearVelocity = Vector2.zero;
        currentAnim = SpinHash;
        animator.Play(SpinHash, 0, 0f);

        // 1) Frame đầu: chuẩn bị, đứng yên, chưa hitbox, chưa miễn đạn
        yield return new WaitForSeconds(spinStartup);

        // 2) Frame giữa (đã lặp): lao tới Player, có hitbox, chặn đạn
        spinHitbox.SetActive(true);
        BulletImmune = true;

        float chaseEnd = Time.time + spinChaseDuration;
        while (Time.time < chaseEnd)
        {
            FaceTarget();

            if (!MoveAlongPath(spinSpeed))
            {
                // Hết đường A*: lao thẳng vào Player
                Vector2 dir = ((Vector2)target.position - rb.position).normalized;
                rb.linearVelocity = dir * spinSpeed;
            }

            yield return new WaitForFixedUpdate();
        }

        // 3) Frame cuối: khựng lại, clip chạy nốt phần kết thúc
        spinHitbox.SetActive(false);
        BulletImmune = false;
        rb.linearVelocity = Vector2.zero;
        yield return new WaitForSeconds(spinEnding);

        nextSpinTime = Time.time + spinCooldown;
        yield return Recover(spinRecovery);
    }

    private IEnumerator Recover(float time)
    {
        EndAction();
        state = State.Recover;
        PlayAnim(IdleHash);

        yield return new WaitForSeconds(time);

        nextActionTime = Time.time + thinkDelay;
        state = State.Locomotion;                       // lối ra DUY NHẤT về Locomotion
    }

    private void EndAction()
    {
        attackHitbox.SetActive(false);
        spinHitbox.SetActive(false);
        BulletImmune = false;

        if (rb != null)
            rb.linearVelocity = Vector2.zero;
    }

    public void Die()
    {
        if (state == State.Dead)
            return;

        state = State.Dead;
        StopAllCoroutines();
        CancelInvoke();
        EndAction();
        currentAnim = DeathHash;
        animator.Play(DeathHash, 0, 0f);
    }

    // ================= Di chuyển =================

    private void UpdatePath()
    {
        if (target == null || seeker == null || !seeker.IsDone())
            return;

        if (state != State.Locomotion && state != State.Spin)
            return;

        seeker.StartPath(rb.position, target.position, p =>
        {
            if (!p.error)
            {
                path = p;
                currentWaypoint = 0;
            }
        });
    }

    // Trả về false nếu không có đường để đi
    private bool MoveAlongPath(float speed)
    {
        if (path == null || currentWaypoint >= path.vectorPath.Count)
            return false;

        if (Vector2.Distance(rb.position, path.vectorPath[currentWaypoint]) < nextWaypointDistance)
            currentWaypoint++;

        if (currentWaypoint >= path.vectorPath.Count)
            return false;

        Vector2 dir = ((Vector2)path.vectorPath[currentWaypoint] - rb.position).normalized;
        rb.linearVelocity = dir * speed;
        return true;
    }

    private void FaceTarget()
    {
        bool targetOnRight = target.position.x > transform.position.x;

        if (targetOnRight == facingRight)
            return;

        facingRight = targetOnRight;

        Vector3 s = transform.localScale;
        s.x *= -1;
        transform.localScale = s;
    }

    private void PlayAnim(int hash, float fade = 0.05f)
    {
        if (currentAnim == hash)
            return;                       // đang chạy rồi thì không gọi lại

        currentAnim = hash;
        animator.CrossFade(hash, fade);
    }

    // ================= Gizmos =================

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        Gizmos.color = new Color(1f, 0.5f, 0f);
        Gizmos.DrawWireSphere(transform.position, spinTriggerRange);
    }
}