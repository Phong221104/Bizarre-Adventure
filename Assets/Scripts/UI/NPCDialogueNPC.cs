using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NPCDialogueNPC : MonoBehaviour
{
    [Header("Dialogue Data")]
    [SerializeField]
    private NPCDialogueData dialogueData;

    [Header("Dialogue UI")]
    [SerializeField]
    private GameObject dialoguePanel;

    [SerializeField]
    private TMP_Text dialogueText;

    [SerializeField]
    private TMP_Text nameText;

    [SerializeField]
    private Image portraitImage;

    [Header("Interaction")]
    [Tooltip("Bật để Player chạm NPC là mở hội thoại.")]
    [SerializeField]
    private bool startDialogueOnTouch = true;

    [SerializeField]
    private KeyCode nextDialogueKey = KeyCode.F;

    [Header("Boss Unlock")]
    [Tooltip(
        "Chỉ bật cho Priest. Witch và Merchant phải tắt."
    )]
    [SerializeField]
    private bool lockedUntilBossDeath = false;

    [Tooltip(
        "Có thể để trống nếu boss được spawn runtime. " +
        "Script sẽ tự tìm ThornSlimeHealth."
    )]
    [SerializeField]
    private EnemyHealth requiredBoss;

    [Header("After Dialogue")]
    [Tooltip("Script shop được bật sau khi hội thoại kết thúc.")]
    [SerializeField]
    private Behaviour shopScriptToEnable;

    [Tooltip("InteractText được bật sau khi hội thoại kết thúc.")]
    [SerializeField]
    private GameObject interactTextToEnable;

    [Header("Pause")]
    [SerializeField]
    private bool pauseGameDuringDialogue = true;

    [Header("Face Player")]
    [SerializeField]
    private SpriteRenderer npcSprite;

    [SerializeField]
    private bool flipSpriteWhenPlayerIsLeft = true;

    private int dialogueIndex;

    private bool isTyping;
    private bool isDialogueActive;
    private bool isUnlocked;
    private bool hasActivatedAfterDialogue;
    private bool playerInside;

    private Coroutine typingCoroutine;

    private EnemyHealth registeredBoss;

    private void Awake()
    {
        npcSprite = GetComponent<SpriteRenderer>();
        // NPC không yêu cầu boss thì được mở khóa ngay.
        isUnlocked = !lockedUntilBossDeath;

        if (lockedUntilBossDeath)
        {
            RegisterBoss();
        }

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }

        if (shopScriptToEnable != null)
        {
            shopScriptToEnable.enabled = false;
        }

        if (interactTextToEnable != null)
        {
            interactTextToEnable.SetActive(false);
        }

        Debug.Log(
            gameObject.name +
            " | Locked Until Boss Death: " +
            lockedUntilBossDeath +
            " | Is Unlocked: " +
            isUnlocked
        );
    }

    private void Update()
    {
        FacePlayer();
        // Chỉ Priest mới chạy logic tìm boss.
        if (lockedUntilBossDeath && !isUnlocked)
        {
            RegisterBoss();

            if (registeredBoss != null &&
                registeredBoss.IsDead)
            {
                UnlockNPC();
            }
        }

        if (!isDialogueActive)
            return;

        if (!Input.GetKeyDown(nextDialogueKey) &&
            !Input.GetKeyDown(KeyCode.Space) &&
            !Input.GetMouseButtonDown(0))
        {
            return;
        }

        if (isTyping)
        {
            CompleteCurrentLine();
        }
        else
        {
            NextLine();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!startDialogueOnTouch)
            return;

        if (!IsPlayer(collision))
            return;

        playerInside = true;

        if (!CanInteract())
            return;

        StartDialogue();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (!IsPlayer(collision))
            return;

        playerInside = false;
    }

    private bool IsPlayer(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
            return true;

        return collision.GetComponentInParent<PlayerStatus>() != null;
    }

    public bool CanInteract()
    {
        // Witch, Merchant, Knight và Archer sẽ đi qua điều kiện này
        // vì lockedUntilBossDeath = false => isUnlocked = true.
        if (!isUnlocked)
            return false;

        if (isDialogueActive)
            return false;

        if (dialogueData == null)
            return false;

        if (dialogueData.dialogueLines == null)
            return false;

        if (dialogueData.dialogueLines.Length == 0)
            return false;

        return true;
    }

    public void Interact()
    {
        if (isDialogueActive)
        {
            if (isTyping)
            {
                CompleteCurrentLine();
            }
            else
            {
                NextLine();
            }

            return;
        }

        if (!CanInteract())
            return;

        StartDialogue();
    }

    private void StartDialogue()
    {
        if (!CanInteract())
            return;

        isDialogueActive = true;
        dialogueIndex = 0;

        if (pauseGameDuringDialogue)
        {
            Time.timeScale = 0f;
        }

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(true);
        }

        if (nameText != null)
        {
            nameText.text = dialogueData.npcName;
        }

        if (portraitImage != null)
        {
            portraitImage.sprite =
                dialogueData.npcPortrait;
        }

        StartTypingCurrentLine();
    }

    private void StartTypingCurrentLine()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        typingCoroutine =
            StartCoroutine(TypeLine());
    }

    private IEnumerator TypeLine()
    {
        isTyping = true;

        if (dialogueText != null)
        {
            dialogueText.text = string.Empty;
        }

        string currentLine =
            dialogueData.dialogueLines[dialogueIndex];

        foreach (char letter in currentLine)
        {
            if (dialogueText != null)
            {
                dialogueText.text += letter;
            }

            PlayVoiceSound();

            yield return new WaitForSecondsRealtime(
                dialogueData.typingSpeed
            );
        }

        isTyping = false;
        typingCoroutine = null;

        if (!ShouldAutoProgressCurrentLine())
            yield break;

        yield return new WaitForSecondsRealtime(
            dialogueData.autoProgressDelay
        );

        if (isDialogueActive && !isTyping)
        {
            NextLine();
        }
    }

    private bool ShouldAutoProgressCurrentLine()
    {
        if (dialogueData.autoProgressLines == null)
            return false;

        if (dialogueIndex < 0 ||
            dialogueIndex >=
            dialogueData.autoProgressLines.Length)
        {
            return false;
        }

        return dialogueData.autoProgressLines[
            dialogueIndex
        ];
    }

    private void CompleteCurrentLine()
    {
        if (!isTyping)
            return;

        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        if (dialogueText != null)
        {
            dialogueText.text =
                dialogueData.dialogueLines[dialogueIndex];
        }

        isTyping = false;
    }

    private void NextLine()
    {
        if (isTyping)
        {
            CompleteCurrentLine();
            return;
        }

        dialogueIndex++;

        if (dialogueIndex >=
            dialogueData.dialogueLines.Length)
        {
            EndDialogue();
            return;
        }

        StartTypingCurrentLine();
    }

    private void EndDialogue()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        isTyping = false;
        isDialogueActive = false;

        if (dialoguePanel != null)
        {
            dialoguePanel.SetActive(false);
        }

        if (dialogueText != null)
        {
            dialogueText.text = string.Empty;
        }

        if (pauseGameDuringDialogue)
        {
            Time.timeScale = 1f;
        }

        ActivateAfterDialogue();
    }

    private void ActivateAfterDialogue()
    {
        if (hasActivatedAfterDialogue)
            return;

        hasActivatedAfterDialogue = true;

        if (shopScriptToEnable != null)
        {
            shopScriptToEnable.enabled = true;
        }

        if (interactTextToEnable != null)
        {
            interactTextToEnable.SetActive(true);
        }
    }

    private void RegisterBoss()
    {
        if (isUnlocked)
            return;

        if (registeredBoss != null)
            return;

        // Nếu Inspector có gán boss cụ thể thì dùng boss đó.
        if (requiredBoss != null)
        {
            registeredBoss = requiredBoss;
        }
        else
        {
            // Tìm ThornSlime đang tồn tại trong Scene.
            registeredBoss =
                FindFirstObjectByType<ThornSlimeHealth>();
        }

        if (registeredBoss == null)
            return;

        registeredBoss.OnDeath -= UnlockNPC;
        registeredBoss.OnDeath += UnlockNPC;

        Debug.Log(
            gameObject.name +
            " đang theo dõi boss: " +
            registeredBoss.gameObject.name +
            " | ID: " +
            registeredBoss.GetInstanceID()
        );

        if (registeredBoss.IsDead)
        {
            UnlockNPC();
        }
    }

    private void UnlockNPC()
    {
        if (isUnlocked)
            return;

        isUnlocked = true;

        Debug.Log(
            gameObject.name +
            " đã được mở khóa hội thoại."
        );
    }

    private void PlayVoiceSound()
    {
        if (dialogueData.voiceSound == null)
            return;

        AudioSource audioSource =
            GetComponent<AudioSource>();

        if (audioSource == null)
            return;

        audioSource.pitch =
            dialogueData.voicePitch;

        audioSource.PlayOneShot(
            dialogueData.voiceSound
        );
    }

    private void OnDestroy()
    {
        if (registeredBoss != null)
        {
            registeredBoss.OnDeath -= UnlockNPC;
        }

        if (requiredBoss != null &&
            requiredBoss != registeredBoss)
        {
            requiredBoss.OnDeath -= UnlockNPC;
        }

        if (Time.timeScale == 0f)
        {
            Time.timeScale = 1f;
        }
    }

    private void FacePlayer()
    {
        if (Player.Instance == null)
            return;

        if (npcSprite == null)
            return;

        float playerX =
            Player.Instance.transform.position.x;

        float npcX =
            transform.position.x;

        bool playerIsLeft =
            playerX < npcX;

        npcSprite.flipX =
            flipSpriteWhenPlayerIsLeft
                ? playerIsLeft
                : !playerIsLeft;
    }
}