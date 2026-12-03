using Pathfinding;
using UnityEngine;

public class CrowKeeperAI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform target;
    [SerializeField] private Transform shootPosition;
    [SerializeField] private GameObject magicBulletPrefabs;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float teleRange = 6f;
    [SerializeField] private float teleportDistance = 3f;
    [SerializeField] private float nextWaypointDistance = 0.3f;

    [Header("Cooldown")]
    [SerializeField] private float teleportCooldown = 8f;
    [SerializeField] private float shootCooldown = 5f;
    [SerializeField] private float firstTeleportDelay = 6f;

    [Header("Safety")]
    [Tooltip("Nếu Shoot/Teleport kéo dài quá thời gian này mà animation event chưa gọi, tự kết thúc.")]
    [SerializeField] private float maxActionDuration = 3f;

    [Header("Debug (chỉ để xem)")]
    [SerializeField] private bool isTeleporting;
    [SerializeField] private bool isShooting;

    public enum States
    {
        Walk,
        Shoot,
        Teleport
    }

    public States currentState = States.Walk;

    private bool isFacingRight = true;

    private Path path;
    private Seeker seeker;
    private Rigidbody2D rb;
    private Animator animator;

    private int currentWaypoint;

    private float nextShootTime;
    private float nextTeleportTime;
    private float actionStartTime;

    private bool IsBusy => isTeleporting || isShooting;
    private bool CanShoot => !IsBusy && Time.time >= nextShootTime;
    private bool CanTeleport => !IsBusy && Time.time >= nextTeleportTime;

    private void Start()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null) target = player.transform;
        }

        seeker = GetComponent<Seeker>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        rb.gravityScale = 0;

        nextShootTime = Time.time;
        nextTeleportTime = Time.time + firstTeleportDelay;

        SetAnim(walk: true, shoot: false, jump: false, land: false);

        InvokeRepeating(nameof(UpdatePath), 0f, 0.5f);
    }

    private void Update()
    {
        HandleFlip();

        if (IsBusy)
        {
            // Watchdog: tránh kẹt vĩnh viễn nếu animation event không được gọi
            if (Time.time - actionStartTime > maxActionDuration)
            {
                Debug.LogWarning($"{name}: action timeout, force end.", this);
                if (isShooting) EndShoot();
                if (isTeleporting) EndTeleport();
            }
            return;
        }

        if (target == null)
            return;

        if (CanShoot)
        {
            StartShoot();
        }
        else if (CanTeleport)
        {
            StartTeleport();
        }
        else
        {
            currentState = States.Walk;
        }
    }

    private void FixedUpdate()
    {
        if (IsBusy)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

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

        Walk();
    }

    #region Pathfinding

    private void UpdatePath()
    {
        if (target == null)
            return;

        if (seeker.IsDone())
        {
            seeker.StartPath(rb.position, target.position, OnPathComplete);
        }
    }

    private void OnPathComplete(Path p)
    {
        if (!p.error)
        {
            path = p;
            currentWaypoint = 0;
        }
    }

    #endregion

    #region Actions

    private void Walk()
    {
        Vector2 dir = ((Vector2)path.vectorPath[currentWaypoint] - rb.position).normalized;
        rb.linearVelocity = dir * moveSpeed;
    }

    private void StartShoot()
    {
        isShooting = true;
        currentState = States.Shoot;
        actionStartTime = Time.time;
        nextShootTime = Time.time + shootCooldown;

        rb.linearVelocity = Vector2.zero;
        SetAnim(walk: false, shoot: true, jump: false, land: false);
    }

    private void EndShoot()
    {
        isShooting = false;
        currentState = States.Walk;
        SetAnim(walk: true, shoot: false, jump: false, land: false);
    }

    private void StartTeleport()
    {
        isTeleporting = true;
        currentState = States.Teleport;
        actionStartTime = Time.time;
        nextTeleportTime = Time.time + teleportCooldown;

        rb.linearVelocity = Vector2.zero;
        SetAnim(walk: false, shoot: false, jump: true, land: false);
    }

    private void EndTeleport()
    {
        isTeleporting = false;
        currentState = States.Walk;
        SetAnim(walk: true, shoot: false, jump: false, land: false);
    }

    // Luôn set đủ 4 bool để chúng loại trừ nhau
    private void SetAnim(bool walk, bool shoot, bool jump, bool land)
    {
        animator.SetBool("Walk", walk);
        animator.SetBool("Shooting", shoot);
        animator.SetBool("Jump", jump);
        animator.SetBool("Land", land);
    }

    #endregion

    #region Animation Events (giữ nguyên tên)

    // Event cuối clip Jump
    private void CancelJumpAnimation()
    {
        if (!isTeleporting || target == null)
            return;

        Vector2 dir = (target.position - transform.position).normalized;
        float distance = Vector2.Distance(target.position, transform.position);

        Vector2 targetPos;

        if (distance > teleRange)
        {
            targetPos = (Vector2)transform.position + dir * teleportDistance;
        }
        else
        {
            targetPos = (Vector2)transform.position + dir * (distance * 0.7f);
        }

        transform.position = targetPos;
        rb.position = targetPos;

        SetAnim(walk: false, shoot: false, jump: false, land: true);
    }

    // Event cuối clip Land
    private void CancelLandAnimation()
    {
        if (!isTeleporting)
            return;

        EndTeleport();
    }

    // Event cuối clip Shooting
    private void CancelShootAnimation()
    {
        if (!isShooting)
            return;

        EndShoot();
    }

    // Event giữa clip Shooting
    private void SpawnMagicBullet()
    {
        if (!isShooting)
            return;

        Instantiate(magicBulletPrefabs, shootPosition.position, shootPosition.rotation);
    }

    #endregion

    #region Flip

    private void HandleFlip()
    {
        bool faceRight;

        if (IsBusy && target != null)
        {
            // Đang bắn/teleport: luôn quay mặt về phía Player
            float dx = target.position.x - transform.position.x;
            if (Mathf.Abs(dx) < 0.05f) return;   // tránh rung khi đứng thẳng hàng
            faceRight = dx > 0f;
        }
        else
        {
            if (rb.linearVelocity.x < -0.01f) faceRight = false;
            else if (rb.linearVelocity.x > 0.01f) faceRight = true;
            else return;
        }

        if (faceRight != isFacingRight) Flip();
    }

    private void Flip()
    {
        isFacingRight = !isFacingRight;

        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    #endregion

    #region Gizmos

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, teleRange);
    }

    #endregion
}