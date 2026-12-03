using TMPro;
using UnityEngine;

public class BuffTooltip : MonoBehaviour
{
    [Header("Tooltip")]
    [SerializeField] private GameObject tooltipPanel;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text descriptionText;

    [Header("Position")]
    private Vector2 mouseOffset = new Vector2(24f, -56f);
        
    private RectTransform tooltipRect;
    private RectTransform canvasRect;
    private Canvas canvas;

    private void Awake()
    {
        if (tooltipPanel == null)
        {
            Debug.LogError(
                "BuffTooltip chưa được gán Tooltip Panel.",
                this
            );

            return;
        }

        tooltipRect =
            tooltipPanel.GetComponent<RectTransform>();

        canvas =
            GetComponentInParent<Canvas>();

        if (canvas != null)
        {
            canvasRect =
                canvas.GetComponent<RectTransform>();
        }

        Hide();
    }

    private void Update()
    {
        if (tooltipPanel == null ||
            !tooltipPanel.activeSelf)
        {
            return;
        }

        UpdatePosition();
    }

    public void Show(string title, string description)
    {
        if (tooltipPanel == null)
        {
            return;
        }

        if (titleText != null)
        {
            titleText.text = title;
        }

        if (descriptionText != null)
        {
            descriptionText.text = description;
        }

        tooltipPanel.SetActive(true);
        tooltipPanel.transform.SetAsLastSibling();

        UpdatePosition();
    }

    public void Hide()
    {
        if (tooltipPanel != null)
        {
            tooltipPanel.SetActive(false);
        }
    }

    private void UpdatePosition()
    {
        if (tooltipRect == null ||
            canvasRect == null ||
            canvas == null)
        {
            return;
        }

        Vector2 screenPosition =
            (Vector2)Input.mousePosition + mouseOffset;

        Camera eventCamera =
            canvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : canvas.worldCamera;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            screenPosition,
            eventCamera,
            out Vector2 localPosition
        );

        tooltipRect.localPosition = localPosition;
    }
}