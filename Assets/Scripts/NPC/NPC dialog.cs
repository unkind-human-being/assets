using UnityEngine;

[CreateAssetMenu(fileName = "NewNPCDialogue", menuName = "NPC Dialog")]
public class NPCdialog : ScriptableObject
{
    [Header("NPC Info")]
    public string npcId;
    public string npcName;
    public Sprite npcPortrait;

    [Header("Dialogue Lines")]
    [TextArea(2, 5)]
    public string[] dialogLines;

    [Tooltip("Checked = Player speaks. Unchecked = NPC panel.")]
    public bool[] playerLines;

    [Header("Optional Speaker Overrides")]
    [Tooltip("For NPC lines only. Leave empty to use the default NPC name.")]
    public string[] speakerNames;

    [Tooltip("For NPC lines only. Leave empty to use the default NPC portrait.")]
    public Sprite[] speakerPortraits;

    public bool[] autoProgressLines;

    [Header("Dialogue Settings")]
    public float autoProgressDelay = 1.5f;
    public float typingSpeed = 0.05f;

    public AudioClip voiceSound;
    public float voicePitch = 1f;
}