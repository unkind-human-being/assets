using UnityEngine;

public class NPCAutoApproach : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public NPC npc;
    public waypointmover waypointMovement;
    public Animator animator;
    public SpriteRenderer spriteRenderer;

    [Header("Detection")]
    public float detectionRadius = 4f;
    public float stopDistance = 1.2f;

    [Header("Movement")]
    public float approachSpeed = 2f;

    [Header("Ignore / Retry")]
    public float retryDelay = 3f;

    private float nextRetryTime;

    private bool wasTalking;
    private bool introductionFinished;

    void Start()
    {
        if (npc == null)
            npc = GetComponent<NPC>();

        if (waypointMovement == null)
            waypointMovement = GetComponent<waypointmover>();

        if (animator == null)
            animator = GetComponent<Animator>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }
    }

    void Update()
    {
        if (player == null || npc == null)
            return;


        // ======================================
        // Dialogue just closed
        // ======================================

        if (wasTalking && !npc.IsDialogActive)
        {
            // Full conversation finished
            if (npc.DialogueCompletedOnce)
            {
                introductionFinished = true;

                if (waypointMovement != null)
                    waypointMovement.enabled = false;

                SetIdle();

                wasTalking = false;

                return;
            }

            // Player pressed X / ignored
            nextRetryTime =
                Time.unscaledTime + retryDelay;

            if (waypointMovement != null)
                waypointMovement.enabled = true;
        }


        wasTalking = npc.IsDialogActive;


        // Student already completed introduction.
        // StudentLeadToVendor now controls him.
        if (introductionFinished)
            return;


        // ======================================
        // During conversation = IDLE
        // ======================================

        if (npc.IsDialogActive)
        {
            SetIdle();
            return;
        }


        if (PauseController.IsGamePaused)
        {
            SetIdle();
            return;
        }


        float distance =
            Vector2.Distance(
                transform.position,
                player.position
            );


        // ======================================
        // Student sees Player
        // ======================================

        if (distance <= detectionRadius &&
            Time.unscaledTime >= nextRetryTime)
        {
            // Stop normal patrol
            if (waypointMovement != null)
                waypointMovement.enabled = false;


            // ======================================
            // WALK TOWARD PLAYER
            // ======================================

            if (distance > stopDistance)
            {
                Vector2 direction =
                    (player.position - transform.position).normalized;


                transform.position =
                    Vector2.MoveTowards(
                        transform.position,
                        player.position,
                        approachSpeed * Time.deltaTime
                    );


                SetWalkingAnimation(direction);
            }


            // ======================================
            // REACHED PLAYER
            // ======================================

            else
            {
                SetIdle();

                npc.Interact();

                wasTalking = true;
            }
        }


        // ======================================
        // Player not nearby
        // ======================================

        else
        {
            // Let normal patrol take control again
            if (waypointMovement != null &&
                !waypointMovement.enabled)
            {
                waypointMovement.enabled = true;
            }
        }
    }


    void SetWalkingAnimation(Vector2 direction)
    {
        if (animator == null)
            return;

        animator.SetFloat("XInput", direction.x);
        animator.SetFloat("YInput", direction.y);


        if (spriteRenderer != null &&
            Mathf.Abs(direction.x) > 0.1f)
        {
            spriteRenderer.flipX =
                direction.x > 0;
        }
    }


    void SetIdle()
    {
        if (animator == null)
            return;

        animator.SetFloat("XInput", 0f);
        animator.SetFloat("YInput", 0f);
    }


    void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(
            transform.position,
            detectionRadius
        );

        Gizmos.DrawWireSphere(
            transform.position,
            stopDistance
        );
    }
}