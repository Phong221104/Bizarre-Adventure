using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ArmorBar : MonoBehaviour
{
    [Header("Armor sprites ordered from 0 to 5")]
    [SerializeField] private Sprite[] armorSprites;

    [Header("Images used for crossfade")]
    [SerializeField] private Image frontImage;
    [SerializeField] private Image backImage;

    [SerializeField] private float transitionDuration = 0.2f;

    private Coroutine transitionCoroutine;
    private PlayerStatus playerStatus;
    private int currentArmor;

    private void Start()
    {
        playerStatus = Player.Instance.GetComponent<PlayerStatus>();

        if (playerStatus == null)
        {
            Debug.LogError("ArmorBar không tìm thấy PlayerStatus.");
            return;
        }

        playerStatus.ArmorChanged += OnArmorChanged;

        currentArmor = Mathf.Clamp(
            playerStatus.CurrentArmor,
            0,
            armorSprites.Length - 1
        );

        SetInitialSprite(currentArmor);
    }

    private void OnDestroy()
    {
        if (playerStatus != null)
        {
            playerStatus.ArmorChanged -= OnArmorChanged;
        }
    }

    private void OnArmorChanged(int oldArmor, int newArmor)
    {
        newArmor = Mathf.Clamp(
            newArmor,
            0,
            armorSprites.Length - 1
        );

        if (newArmor == currentArmor)
        {
            return;
        }

        currentArmor = newArmor;

        if (transitionCoroutine != null)
        {
            StopCoroutine(transitionCoroutine);
        }

        transitionCoroutine = StartCoroutine(
            CrossFadeArmor(newArmor)
        );
    }

    private void SetInitialSprite(int armor)
    {
        Sprite sprite = armorSprites[armor];

        frontImage.sprite = sprite;
        backImage.sprite = sprite;

        SetAlpha(frontImage, 1f);
        SetAlpha(backImage, 1f);
    }

    private IEnumerator CrossFadeArmor(int newArmor)
    {
        Sprite oldSprite = frontImage.sprite;
        Sprite newSprite = armorSprites[newArmor];

        backImage.sprite = oldSprite;
        frontImage.sprite = newSprite;

        SetAlpha(backImage, 1f);
        SetAlpha(frontImage, 0f);

        float elapsed = 0f;

        while (elapsed < transitionDuration)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / transitionDuration;
            t = Mathf.SmoothStep(0f, 1f, t);

            SetAlpha(backImage, 1f - t);
            SetAlpha(frontImage, t);

            yield return null;
        }

        SetAlpha(backImage, 0f);
        SetAlpha(frontImage, 1f);

        transitionCoroutine = null;
    }

    private void SetAlpha(Image image, float alpha)
    {
        Color color = image.color;
        color.a = alpha;
        image.color = color;
    }
}