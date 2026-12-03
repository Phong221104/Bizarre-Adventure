
using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 4f;

    [Header("Dash")]
    [SerializeField] private float dashSpeed = 14f;
    [SerializeField] private float dashDuration = 0.2f;
    [SerializeField] private float dashCooldown = 2f;
    private float lastDashTime = -2f;
    [SerializeField] private int afterImageCount = 3;
    [SerializeField] private float afterImageDuration = 0.2f;
    [SerializeField] private Color afterImageColor = new Color(0.4f, 0.9f, 1f, 0.6f);
    [SerializeField] private SpriteRenderer afterImagePrefab;

    private Vector2 move;
    private Vector2 lastMoveDirection = Vector2.down;
    private Vector2 dashDirection;

    private bool isDashing;
    private float dashTimer;
    private float afterImageTimer;
    private int afterImageSpawned;

    public float DashCooldownDuration => dashCooldown;

    public float DashCooldownRemaining =>
        Mathf.Max(
            0f,
            lastDashTime + dashCooldown - Time.time
        );

    public bool IsFacingUp { get; private set; }

    private Rigidbody2D rb;
    private SpriteRenderer playerSprite;
    private Animator animator;
    private Camera cam;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerSprite = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();
        cam = Camera.main;
    }

    private void Update()
    {
        MoveInput();
        DashInput();
        DashHandle();
        AnimationHandle();
        Flip();
    }

    private void FixedUpdate()
    {
        if (isDashing)
        {
            rb.MovePosition(
                rb.position + dashDirection * dashSpeed * Time.fixedDeltaTime
            );
            return;
        }

        MoveHandle();
    }

    private void MoveInput()
    {
        move.x = Input.GetAxisRaw("Horizontal");
        move.y = Input.GetAxisRaw("Vertical");

        if (move.sqrMagnitude > 0.01f)
        {
            lastMoveDirection = move.normalized;
        }
    }

    private void MoveHandle()
    {
        rb.MovePosition(rb.position + move * speed * Time.fixedDeltaTime);
    }

    private void DashInput()
    {
        if (Input.GetMouseButtonDown(1) &&
            !isDashing &&
            Time.time >= lastDashTime + dashCooldown)
        {
            isDashing = true;
            dashDirection = lastMoveDirection;

            dashTimer = 0f;
            afterImageTimer = 0f;
            afterImageSpawned = 0;

            lastDashTime = Time.time;
        }
    }

    private void DashHandle()
    {
        if (!isDashing)
            return;

        dashTimer += Time.deltaTime;
        afterImageTimer += Time.deltaTime;

        float interval = dashDuration / (afterImageCount + 1f);

        while (afterImageSpawned < afterImageCount &&
               afterImageTimer >= interval)
        {
            afterImageTimer -= interval;

            SpawnAfterImage();
            afterImageSpawned++;
        }

        if (dashTimer >= dashDuration)
        {
            isDashing = false;
        }
    }

    private void SpawnAfterImage()
    {
        SpriteRenderer renderer = Instantiate(
            afterImagePrefab,
            playerSprite.transform.position,
            playerSprite.transform.rotation
        );

        renderer.sprite = playerSprite.sprite;
        renderer.transform.localScale = playerSprite.transform.localScale;
        renderer.flipX = playerSprite.flipX;
        renderer.flipY = playerSprite.flipY;

        renderer.sortingLayerID = playerSprite.sortingLayerID;
        renderer.sortingOrder = playerSprite.sortingOrder - 1;

        renderer.color = afterImageColor;

        StartCoroutine(FadeAfterImage(renderer));
    }

    private IEnumerator FadeAfterImage(SpriteRenderer renderer)
    {
        Color startColor = renderer.color;
        float timer = 0f;

        while (timer < afterImageDuration)
        {
            timer += Time.deltaTime;

            float alpha = Mathf.Lerp(
                startColor.a,
                0f,
                timer / afterImageDuration
            );

            renderer.color = new Color(
                startColor.r,
                startColor.g,
                startColor.b,
                alpha
            );

            yield return null;
        }

        Destroy(renderer.gameObject);
    }

    private void AnimationHandle()
    {
        animator.SetFloat("moveX", Mathf.Abs(move.x));
        animator.SetFloat("moveY", move.y);
        animator.SetFloat("AbsMoveY", Mathf.Abs(move.y));

        if (Mathf.Abs(move.x) < 0.01f)
        {
            if (move.y > 0.01f)
            {
                IsFacingUp = true;
            }
            else if (move.y < -0.01f)
            {
                IsFacingUp = false;
            }
        }
        else
        {
            IsFacingUp = false;
        }
    }

    private void Flip()
    {
        Vector2 mousePos = cam.ScreenToWorldPoint(Input.mousePosition);

        playerSprite.flipX = mousePos.x <= transform.position.x;
    }
}
