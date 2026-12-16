using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button), typeof(Image))]
public class SoundToggleButton : MonoBehaviour
{
    public enum Channel
    {
        Music,
        SFX
    }

    [SerializeField] private Channel channel;
    [SerializeField] private Sprite onSprite;
    [SerializeField] private Sprite offSprite;

    private Button button;
    private Image icon;

    private void Awake()
    {
        button = GetComponent<Button>();
        icon = GetComponent<Image>();
        button.onClick.AddListener(Toggle);
    }

    private void OnDestroy()
    {
        if (button != null)
            button.onClick.RemoveListener(Toggle);
    }

    private void OnEnable()
    {
        Refresh();
    }

    private void Toggle()
    {
        AudioManager audio = AudioManager.Instance;
        if (audio == null)
            return;

        if (channel == Channel.Music)
            audio.ToggleMusic();
        else
            audio.ToggleSFX();

        audio.PlayButtonClick();
        Refresh();
    }

    private void Refresh()
    {
        bool muted = channel == Channel.Music
            ? AudioManager.IsMusicMuted
            : AudioManager.IsSFXMuted;

        Sprite sprite = muted ? offSprite : onSprite;
        if (sprite != null)
            icon.sprite = sprite;
    }
}