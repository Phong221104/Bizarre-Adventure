using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image fillImage;
    [SerializeField] private RectTransform barRect;
    [SerializeField] private GameObject visualRoot;

    [Header("Size")]
    [SerializeField] private float barWidth = 120f;
    [SerializeField] private float barHeight = 12f;

    [Header("Position")]
    [SerializeField]
    private Vector3 barOffset =
        new Vector3(0f, -0.65f, 0f);

    [Header("Visibility")]
    [SerializeField] private bool hideWhenFullHealth = false;
    [SerializeField] private bool hideAfterDeath = true;

    private Vector3 initialScale;


    private EnemyHealth enemyHealth;

    private void Awake()
    {
        initialScale = transform.localScale;

        enemyHealth =
            GetComponentInParent<EnemyHealth>();

        if (visualRoot == null)
        {
            visualRoot = gameObject;
        }

        ApplyLayout();
    }

    private void Start()
    {
        if (enemyHealth == null)
        {
            Debug.LogError(
                "EnemyHealthBar không tìm thấy EnemyHealth.",
                this
            );

            return;
        }

        if (fillImage == null)
        {
            Debug.LogError(
                "EnemyHealthBar chưa được gán Fill Image.",
                this
            );

            return;
        }

        if (barRect == null)
        {
            Debug.LogError(
                "EnemyHealthBar chưa được gán Bar Rect.",
                this
            );

            return;
        }

        enemyHealth.HealthChanged += OnHealthChanged;
        enemyHealth.OnDeath += OnEnemyDeath;

        Refresh();
    }

    private void OnDestroy()
    {
        if (enemyHealth == null)
        {
            return;
        }

        enemyHealth.HealthChanged -= OnHealthChanged;
        enemyHealth.OnDeath -= OnEnemyDeath;
    }

    private void OnHealthChanged(
        int oldHealth,
        int newHealth
    )
    {
        Refresh();
    }

    private void OnEnemyDeath()
    {
        if (hideAfterDeath && visualRoot != null)
        {
            visualRoot.SetActive(false);
        }
    }

    private void Refresh()
    {
        if (enemyHealth == null ||
            fillImage == null ||
            enemyHealth.MaxHealth <= 0)
        {
            return;
        }

        fillImage.fillAmount =
            Mathf.Clamp01(
                (float)enemyHealth.CurrentHealth /
                enemyHealth.MaxHealth
            );

        if (hideWhenFullHealth && visualRoot != null)
        {
            bool shouldShow =
                enemyHealth.CurrentHealth <
                enemyHealth.MaxHealth;

            visualRoot.SetActive(shouldShow);
        }
    }

    private void ApplyLayout()
    {
        if (barRect == null)
        {
            return;
        }

        barRect.sizeDelta =
            new Vector2(
                barWidth,
                barHeight
            );

        transform.localPosition = barOffset;
    }

    public void SetBarSize(
        float width,
        float height
    )
    {
        barWidth = width;
        barHeight = height;

        ApplyLayout();
    }

    public void SetBarOffset(Vector3 offset)
    {
        barOffset = offset;

        ApplyLayout();
    }

    private void LateUpdate()
    {
        Transform parent = transform.parent;
        if (parent == null)
            return;

        transform.rotation = Quaternion.identity;

        Vector3 scale = initialScale;
        scale.x = Mathf.Abs(initialScale.x) * Mathf.Sign(parent.lossyScale.x);
        transform.localScale = scale;

        Vector3 parentScale = parent.lossyScale;
        parentScale.x = Mathf.Abs(parentScale.x);
        transform.position = parent.position + Vector3.Scale(barOffset, parentScale);
    }
}