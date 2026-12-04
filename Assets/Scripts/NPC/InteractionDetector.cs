using UnityEngine;
using UnityEngine.InputSystem;

public class InteractionDetector : MonoBehaviour
{
    private IInteractable interactableInRange = null;
    public GameObject interactionIcon;

    void Start()
    {
        interactionIcon.SetActive(false);
    }

    void Update()
    {
        // PC test key
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
        {
            TryInteract();
        }
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            TryInteract();
        }
    }

    // Put this on your mobile button OnClick
    public void MobileInteractButton()
    {
        TryInteract();
    }

    private void TryInteract()
    {
        // ==========================================
        // FIRST:
        // If a dialogue is already active,
        // continue that dialogue.
        // This works even if the NPC approached
        // the player automatically.
        // ==========================================
        if (NPC.ActiveNPC != null &&
            NPC.ActiveNPC.IsDialogActive)
        {
            NPC.ActiveNPC.Interact();
            return;
        }

        // ==========================================
        // OTHERWISE:
        // Normal interaction with nearby object/NPC.
        // ==========================================
        if (interactableInRange != null)
        {
            interactableInRange.Interact();
        }
        else
        {
            Debug.Log("No interactable in range");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IInteractable interactable))
        {
            interactableInRange = interactable;
            interactionIcon.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out IInteractable interactable) && interactable == interactableInRange)
        {
            interactableInRange = null;
            interactionIcon.SetActive(false);
        }
    }
}