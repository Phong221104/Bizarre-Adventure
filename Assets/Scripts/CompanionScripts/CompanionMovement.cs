
using Pathfinding;
using UnityEngine;

public class CompanionMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private float nextWaypointDistance;
    [SerializeField] private float pathUpdateInterval;

    [Header("Sprite")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    private Seeker seeker;
    private Rigidbody2D rb;
    private Path path;

    private Transform followTarget;
    private Vector3 customDestination;

    private int currentWaypoint;
    private bool canMove;
    private bool useCustomDestination;
    private bool isInitialized;

    [Header("Teleport")]
    [SerializeField] private float teleportCooldown = 10f;
    [SerializeField] private float unreachableTimeBeforeTeleport = 2f;
    [SerializeField] private float minTeleportDistance = 4f; // optional
    private float nextTeleportTime;
    private float unreachableStartTime = -1f;

    public bool FacingLeft => spriteRenderer != null && spriteRenderer.flipX;

    public bool IsMoving { get; private set; }

    private void Awake()
    {
        seeker = GetComponent<Seeker>();
        rb = GetComponent<Rigidbody2D>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        rb.gravityScale = 0f;
    }

    public void Initialize(Transform target)
    {
        if (target == null || isInitialized)
            return;

        followTarget = target;
        canMove = true;
        isInitialized = true;

        UpdatePath();

        InvokeRepeating(
            nameof(UpdatePath),
            0f,
            pathUpdateInterval
        );
    }

    private void FixedUpdate()
    {
        if (!canMove || path == null)
        {
            rb.linearVelocity = Vector2.zero;
            IsMoving = false;
            return;
        }

        while (currentWaypoint < path.vectorPath.Count)
        {
            float distance = Vector2.Distance(
                rb.position,
                path.vectorPath[currentWaypoint]
            );

            if (distance >= nextWaypointDistance)
                break;

            currentWaypoint++;
        }

        if (currentWaypoint >= path.vectorPath.Count)
        {
            rb.linearVelocity = Vector2.zero;
            IsMoving = false;
            return;
        }

        Vector2 direction =
            ((Vector2)path.vectorPath[currentWaypoint] - rb.position).normalized;

        rb.linearVelocity = direction * moveSpeed;

        IsMoving = true;

        HandleFlip();
    }

    private void UpdatePath()
    {
        if (!isInitialized || seeker == null || !seeker.IsDone())
            return;

        Vector3 destination;

        if (useCustomDestination)
            destination = customDestination;
        else
        {
            if (followTarget == null)
                return;

            destination = followTarget.position;
        }

        seeker.StartPath(
            rb.position,
            destination,
            OnPathComplete
        );
    }

    private void OnPathComplete(Path newPath)
    {
        if (newPath.error)
        {
            if (useCustomDestination || followTarget == null)
                return;

            if (unreachableStartTime < 0f)
                unreachableStartTime = Time.time;

            // Chưa đủ lâu thì chưa tele
            if (Time.time - unreachableStartTime < unreachableTimeBeforeTeleport)
                return;

            if (Time.time < nextTeleportTime)
                return;

            // Gần Player rồi thì không cần tele
            if (Vector2.Distance(rb.position, followTarget.position) < minTeleportDistance)
                return;

            PlayerStatus playerStatus = followTarget.GetComponentInParent<PlayerStatus>();
            if (playerStatus == null || playerStatus.IsDead)
                return;

            rb.position = followTarget.position;
            rb.linearVelocity = Vector2.zero;

            path = null;
            currentWaypoint = 0;

            nextTeleportTime = Time.time + teleportCooldown;
            unreachableStartTime = -1f;
            return;
        }

        // Tìm đường thành công -> reset
        unreachableStartTime = -1f;

        path = newPath;
        currentWaypoint = path.vectorPath.Count > 1 ? 1 : 0;
    }

    private void HandleFlip()
    {
        if (spriteRenderer == null || Mathf.Abs(rb.linearVelocity.x) < 0.01f)
            return;

        spriteRenderer.flipX = rb.linearVelocity.x < 0f;
    }

    public void StopMovement()
    {
        canMove = false;
        rb.linearVelocity = Vector2.zero;
        IsMoving = false;
    }

    public void ResumeMovement()
    {
        canMove = true;
    }

    public void FaceTowards(Vector3 worldPos)
    {
        if (spriteRenderer == null) return;
        float dx = worldPos.x - transform.position.x;
        if (Mathf.Abs(dx) < 0.01f) return;
        spriteRenderer.flipX = dx < 0f;
    }

    public void SetDestination(Vector3 destination)
    {
        bool changed = !useCustomDestination ||
                       Vector2.Distance(customDestination, destination) > 0.5f;

        customDestination = destination;
        useCustomDestination = true;
        unreachableStartTime = -1f;

        if (changed) UpdatePath();
    }

    public void FollowTarget()
    {
        if (!useCustomDestination) return;
        useCustomDestination = false;
        UpdatePath();
    }
}
