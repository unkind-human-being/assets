using System.Collections;
using UnityEngine;

public class LighthouseRevealSequence : MonoBehaviour
{
    // =====================================================
    // OLD MAN
    // =====================================================

    [Header("Old Man")]
    public OldManLeadToLighthouse oldManGuide;


    // =====================================================
    // CAMERA
    // =====================================================

    [Header("Camera")]
    public CameraFollow cameraFollow;

    public Transform lighthouseRevealPoint;


    // =====================================================
    // REVEAL UI
    // =====================================================

    [Header("Reveal UI")]
    public GameObject lighthouseRevealUI;


    // =====================================================
    // TIMING
    // =====================================================

    [Header("Timing")]
    public float revealHoldTime = 2.5f;

    public float cameraTolerance = 0.15f;


    [Tooltip(
        "Safety timeout in case the camera cannot reach its exact target."
    )]
    public float cameraMoveTimeout = 4f;


    [Tooltip(
        "Small delay after returning the camera before starting OldMan_GetWrench."
    )]
    public float dialogueDelayAfterReveal = 0.2f;


    // =====================================================
    // DIALOGUE AFTER REVEAL
    // =====================================================

    [Header("Dialogue After Reveal")]

    [Tooltip(
        "Assign the actual Old Man NPC component."
    )]
    public NPC oldManNPC;


    [Tooltip(
        "For the current story flow, assign OldMan_GetWrench here."
    )]
    public NPCdialog oldManAfterRevealDialogue;


    // =====================================================
    // STATE
    // =====================================================

    private bool revealStarted;

    public bool RevealFinished { get; private set; }


    // =====================================================
    // START
    // =====================================================

    void Start()
    {
        if (lighthouseRevealUI != null)
        {
            lighthouseRevealUI.SetActive(false);
        }


        RevealFinished = false;


        // Helpful Inspector/debug warnings.
        if (oldManGuide == null)
        {
            Debug.LogWarning(
                "[LIGHTHOUSE REVEAL] Old Man Guide is not assigned."
            );
        }


        if (cameraFollow == null)
        {
            Debug.LogWarning(
                "[LIGHTHOUSE REVEAL] Camera Follow is not assigned."
            );
        }


        if (lighthouseRevealPoint == null)
        {
            Debug.LogWarning(
                "[LIGHTHOUSE REVEAL] Lighthouse Reveal Point is not assigned."
            );
        }


        if (oldManNPC == null)
        {
            Debug.LogWarning(
                "[LIGHTHOUSE REVEAL] Old Man NPC is not assigned."
            );
        }


        if (oldManAfterRevealDialogue == null)
        {
            Debug.LogWarning(
                "[LIGHTHOUSE REVEAL] Dialogue After Reveal is not assigned."
            );
        }
    }


    // =====================================================
    // UPDATE
    // =====================================================

    void Update()
    {
        if (revealStarted)
            return;


        if (oldManGuide == null)
            return;


        // ==========================================
        // OLD MAN REACHED LIGHTHOUSE
        // ==========================================

        if (oldManGuide.HasArrivedAtLighthouse)
        {
            Debug.Log(
                "[LIGHTHOUSE REVEAL] Old Man reached lighthouse."
            );


            StartCoroutine(
                PlayLighthouseReveal()
            );
        }
    }


    // =====================================================
    // MAIN REVEAL
    // =====================================================

    IEnumerator PlayLighthouseReveal()
    {
        revealStarted = true;


        // ==========================================
        // FREEZE PLAYER / GAMEPLAY
        // ==========================================

        PauseController.SetPause(true);


        // ==========================================
        // MOVE CAMERA TO LIGHTHOUSE
        // ==========================================

        if (cameraFollow != null &&
            lighthouseRevealPoint != null)
        {
            cameraFollow.StartCinematic(
                lighthouseRevealPoint
            );


            float timer = 0f;


            while (
                !cameraFollow.IsAtCinematicTarget(
                    cameraTolerance
                ) &&
                timer < cameraMoveTimeout
            )
            {
                timer +=
                    Time.unscaledDeltaTime;


                yield return null;
            }
        }
        else
        {
            Debug.LogWarning(
                "[LIGHTHOUSE REVEAL] Camera references missing. " +
                "Skipping camera movement."
            );
        }


        // ==========================================
        // SHOW LOCATION TITLE
        // ==========================================

        if (lighthouseRevealUI != null)
        {
            lighthouseRevealUI.SetActive(true);
        }


        yield return new WaitForSecondsRealtime(
            revealHoldTime
        );


        // ==========================================
        // HIDE LOCATION TITLE
        // ==========================================

        if (lighthouseRevealUI != null)
        {
            lighthouseRevealUI.SetActive(false);
        }


        // ==========================================
        // RETURN CAMERA TO PLAYER
        // ==========================================

        if (cameraFollow != null)
        {
            cameraFollow.EndCinematic();


            float timer = 0f;


            while (
                !cameraFollow.IsAtFollowTarget(
                    cameraTolerance
                ) &&
                timer < cameraMoveTimeout
            )
            {
                timer +=
                    Time.unscaledDeltaTime;


                yield return null;
            }
        }


        // ==========================================
        // RETURN PLAYER CONTROL
        // ==========================================

        PauseController.SetPause(false);


        // ==========================================
        // IMPORTANT
        //
        // Wait briefly before starting dialogue.
        // This prevents the reveal / pause state from
        // interfering with the next dialogue.
        // ==========================================

        yield return new WaitForSecondsRealtime(
            dialogueDelayAfterReveal
        );


        // ==========================================
        // START OLD MAN GET-WRENCH DIALOGUE
        // ==========================================

        if (oldManNPC != null &&
            oldManAfterRevealDialogue != null)
        {
            Debug.Log(
                "[LIGHTHOUSE REVEAL] Starting dialogue: " +
                oldManAfterRevealDialogue.name
            );


            oldManNPC.PlayScriptedDialogue(
                oldManAfterRevealDialogue
            );
        }
        else
        {
            Debug.LogError(
                "[LIGHTHOUSE REVEAL] Cannot start after-reveal dialogue. " +
                "Old Man NPC or Dialogue is missing."
            );
        }


        RevealFinished = true;


        Debug.Log(
            "[LIGHTHOUSE REVEAL] Parola Lighthouse reveal complete."
        );
    }
}