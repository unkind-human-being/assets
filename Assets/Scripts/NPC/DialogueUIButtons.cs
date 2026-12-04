using UnityEngine;

public class DialogueUIButtons : MonoBehaviour
{
    public void CloseCurrentConversation()
    {
        if (NPC.ActiveNPC != null)
        {
            NPC.ActiveNPC.CancelConversation();
        }
    }
}