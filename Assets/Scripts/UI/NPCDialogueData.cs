using UnityEngine;

[CreateAssetMenu(
    fileName = "NewNPCDialogue",
    menuName = "NPC Dialogue"
)]
public class NPCDialogueData : ScriptableObject
{
    [Header("NPC Information")]
    public string npcName;

    public Sprite npcPortrait;

    [Header("Dialogue")]
    [TextArea(2, 5)]
    public string[] dialogueLines;

    [Min(0.001f)]
    public float typingSpeed = 0.05f;

    [Header("Voice")]
    public AudioClip voiceSound;

    public float voicePitch = 1f;

    [Header("Auto Progress")]
    [Tooltip(
        "Nếu bật ở một dòng, dòng đó sẽ tự chuyển sau thời gian chờ."
    )]
    public bool[] autoProgressLines;

    [Min(0f)]
    public float autoProgressDelay = 1.5f;
}