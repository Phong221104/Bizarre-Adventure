using UnityEngine;
using UnityEngine.UI;

public class HeartUI : MonoBehaviour
{
    [SerializeField] private Image heartImage;
    [SerializeField] private Animator animator;

    private bool isFilled;

    public bool IsFilled => isFilled;

    private void Reset()
    {
        heartImage = GetComponent<Image>();
        animator = GetComponent<Animator>();
    }

    public void SetFilledInstant(bool filled)
    {
        isFilled = filled;

        if (animator != null)
        {
            animator.enabled = false;
        }

        gameObject.SetActive(true);

        if (heartImage != null)
        {
            heartImage.enabled = true;
        }

        if (animator != null)
        {
            animator.enabled = true;
        }
    }

    public void SetFilled(bool filled, bool playAnimation)
    {
        if (isFilled == filled)
        {
            return;
        }

        bool wasFilled = isFilled;
        isFilled = filled;

        gameObject.SetActive(true);

        if (!playAnimation || animator == null)
        {
            return;
        }

        if (wasFilled && !filled)
        {
            animator.Play("Heart_FullToEmpty", 0, 0f);
        }
        else if (!wasFilled && filled)
        {
            animator.Play("Heart_EmptyToFull", 0, 0f);
        }
    }

    public void SetVisible(bool visible)
    {
        gameObject.SetActive(visible);
    }
}