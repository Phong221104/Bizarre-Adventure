using System.Collections;
using Pathfinding;
using UnityEngine;

public class WereBearAI : MonoBehaviour
{
    private enum State { Locomotion, Attack, Recover, Dead }

    [Header("References")]
    [SerializeField] private Transform slamPoint;          // chỗ nắm đấm dậm xuống
    [SerializeField] private GameObject spikePrefab;

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float nextWaypointDistance = 0.3f;

    [Header("Attack")]
    [SerializeField] private float attackRange = 3f;
    [SerializeField] private float slamDelay = 0.5f;       // từ lúc bắt đầu clip tới frame tay dậm xuống
    [SerializeField] private float attackEnding = 0.4f;    // từ frame dậm tới hết clip Attack
    [SerializeField] private float attackRecovery = 0.8f;  // đứng yên (Idle) sau khi xong đòn
    [SerializeField] private float attackCooldown = 2f;
    [SerializeField] private float thinkDelay = 0.3f;

    [Header("Spikes")]
    // Vị trí cộng thêm so với SlamPoint (x tự đảo theo hướng boss)
    [SerializeField]
    private Vector2[] spikeOffsets =
    {
        new Vector2(0f, 0f),     // giữa
        new Vector2(0f, 1f),     // trên
        new Vector2(0f, -1f)     // dưới
    };

    private static readonly int IdleHash = Animator.StringToHash("WereBear_Idle");
    private static readonly int WalkHash = Animator.StringToHash("WereBear_Walk");
    private static readonly int AttackHash = Animator.StringToHash("WereBear_Attack");
    private static readonly int DeathHash = Animator.StringToHash("WereBear_Death");

    private Transform target;
    private Rigidbody2D rb;
    private Animator animator;
    private Seeker seeker;
    private Path path;
    private int currentWaypoint;

    private State state = State.Locomotion;
    private int currentAnim;
    private float nextActionTime;
    private float nextAttackTime;
    private bool facingRight = true;

    private void Start()
    {
        target = GameObject.FindGameObjectWithTag("Player").transform;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        seeker = GetComponent<Seeker>();
        rb.gravityScale = 0;

        currentAnim = IdleHash;
        InvokeRepeating(nameof(UpdatePath), 0f, 0.5f);
    }

    private void Update()
    {
        if (state != State.Locomotion || target == null)
            return;

        FaceTarget();

        if (Time.time < nextActionTime || Time.time < nextAttackTime)
            return;

        float dist = Vector2.Distance(transform.position, target.position);

        if (dist <= attackRange)
            StartCoroutine(AttackRoutine());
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
        FaceTarget();                                   // khóa hướng trong suốt đòn

        currentAnim = AttackHash;
        animator.Play(AttackHash, 0, 0f);

        // 1) Giơ tay lên
        yield return new WaitForSeconds(slamDelay);

        // 2) Frame dậm xuống: spawn gai
        SpawnSpikes();

        // 3) Phần còn lại của clip Attack
        yield return new WaitForSeconds(attackEnding);

        nextAttackTime = Time.time + attackCooldown;
        yield return Recover(attackRecovery);
    }

    private IEnumerator Recover(float time)
    {
        rb.linearVelocity = Vector2.zero;
        state = State.Recover;
        PlayAnim(IdleHash);

        yield return new WaitForSeconds(time);

        nextActionTime = Time.time + thinkDelay;
        state = State.Locomotion;                       // lối ra DUY NHẤT về Locomotion
    }

    private void SpawnSpikes()
    {
        if (spikePrefab == null || slamPoint == null)
            return;

        float dir = facingRight ? 1f : -1f;

        foreach (Vector2 offset in spikeOffsets)
        {
            Vector3 pos = slamPoint.position + new Vector3(offset.x * dir, offset.y, 0f);
            GameObject spike = Instantiate(spikePrefab, pos, Quaternion.identity);

            // Lật gai theo hướng boss
            Vector3 s = spike.transform.localScale;
            s.x = Mathf.Abs(s.x) * dir;
            spike.transform.localScale = s;
        }
    }

    public void Die()
    {
        if (state == State.Dead)
            return;

        state = State.Dead;
        StopAllCoroutines();
        CancelInvoke();

        rb.linearVelocity = Vector2.zero;
        currentAnim = DeathHash;
        animator.Play(DeathHash, 0, 0f);
    }

    // ================= Animation =================

    private void PlayAnim(int hash, float fade = 0.05f)
    {
        if (currentAnim == hash)
            return;

        currentAnim = hash;
        animator.CrossFade(hash, fade);
    }

    // ================= Di chuyển =================

    private void UpdatePath()
    {
        if (state != State.Locomotion || target == null || seeker == null || !seeker.IsDone())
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

    // ================= Gizmos =================

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        if (slamPoint == null || spikeOffsets == null)
            return;

        // Xem trước vị trí spawn gai (theo hướng đang chọn ở Scene)
        Gizmos.color = Color.yellow;
        float dir = Application.isPlaying && !facingRight ? -1f : 1f;

        foreach (Vector2 offset in spikeOffsets)
            Gizmos.DrawWireSphere(slamPoint.position + new Vector3(offset.x * dir, offset.y, 0f), 0.25f);
    }
}