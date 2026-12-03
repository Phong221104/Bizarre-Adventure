using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BuffIconUI : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler
{
    [Header("Icon")]
    [SerializeField] private Image iconImage;

    [Header("Tooltip")]
    [SerializeField] private BuffTooltip tooltip;

    [SerializeField] private string buffName;

    [TextArea]
    [SerializeField] private string buffDescription;

    private bool isActive;
    private bool initialized;

    private void Awake()
    {
        if (iconImage == null)
        {
            iconImage = GetComponent<Image>();
        }

        isActive = false;
        initialized = false;

        SetVisualState(false);
    }

    public void SetActive(bool active)
    {
        if (initialized && isActive == active)
        {
            return;
        }

        initialized = true;
        isActive = active;

        SetVisualState(active);
    }

    private void SetVisualState(bool active)
    {
        if (iconImage != null)
        {
            iconImage.enabled = active;
        }

        if (!active && tooltip != null)
        {
            tooltip.Hide();
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!isActive)
        {
            return;
        }

        if (tooltip == null)
        {
            Debug.LogError(
                $"{name} chưa được gán BuffTooltip.",
                this
            );

            return;
        }

        tooltip.Show(
            buffName,
            buffDescription
        );
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (tooltip != null)
        {
            tooltip.Hide();
        }
    }
}