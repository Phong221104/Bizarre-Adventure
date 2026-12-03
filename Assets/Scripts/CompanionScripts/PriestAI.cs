using System.Collections;
using UnityEngine;

public class PriestAI : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform player;

    [Header("Heal")]
    [SerializeField] private int healAmount = 1;
    [SerializeField] private bool skipIfFullHealth = true;
    [SerializeField] private float healDuration = 1f;

    [Header("Effect")]
    [SerializeField] private GameObject healingEffectPrefab;
    [SerializeField] private float healingEffectLifeTime = 1.5f;

    private Coroutine healRoutine;

    private CompanionMovement movement;
    private Rigidbody2D rb;
    private Animator animator;
    private PlayerStatus playerStatus;

    private bool isHealing;
    private bool healPending;
    private void Awake()
    {
        movement = GetComponent<CompanionMovement>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();

        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }

        if (player != null)
            playerStatus = player.GetComponentInParent<PlayerStatus>();
    }

    private void OnEnable()
    {
        EnemyRoom.OnAnyRoomCleared += HandleRoomCleared;
    }

    private void OnDisable()
    {
        EnemyRoom.OnAnyRoomCleared -= HandleRoomCleared;

        StopAllCoroutines();
        healRoutine = null;
        isHealing = false;
    }

    private void Update()
    {
        if (animator == null)
            return;

        float speed = isHealing ? 0f : rb.linearVelocity.magnitude;

        animator.SetFloat("Speed", speed);
        animator.SetBool("Heal", isHealing);
    }

    private void HandleRoomCleared()
    {
        if (isHealing || !CanHeal())
            return;

        healRoutine = StartCoroutine(HealRoutine());
    }

    private bool CanHeal()
    {
        if (player == null || playerStatus == null || playerStatus.IsDead)
            return false;

        if (skipIfFullHealth && playerStatus.CurrentHealth >= playerStatus.MaxHealth)
            return false;

        return true;
    }

    private IEnumerator HealRoutine()
    {
        isHealing = true;
        healPending = true;

        movement.StopMovement();
        movement.FaceTowards(player.position);

        yield return new WaitForSeconds(healDuration);

        FinishHeal();
    }

    public void HealEvent()
    {
        if (!healPending)
            return;

        healPending = false;

        if (!CanHeal())
            return;

        playerStatus.RestoreHealth(healAmount);

        if (healingEffectPrefab != null)
        {
            GameObject effect = Instantiate(
                                healingEffectPrefab,
                                player.position,
                                Quaternion.identity,
                                player
            );

            Destroy(effect, healingEffectLifeTime);
        }
    }

    public void HealFinished()
    {
        if (!isHealing)
            return;

        FinishHeal();
    }

    private void FinishHeal()
    {
        if (healRoutine != null)
        {
            StopCoroutine(healRoutine);
            healRoutine = null;
        }

        movement.ResumeMovement();
        isHealing = false;
    }
}