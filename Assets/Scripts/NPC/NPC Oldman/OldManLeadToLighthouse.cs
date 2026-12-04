using UnityEngine;

public class OldManLeadToLighthouse : MonoBehaviour
{
    // =====================================================
    // STORY
    // =====================================================

    [Header("Story")]
    public NPC oldManNPC;

    [Tooltip("Dialogue that ends with: Follow me.")]
    public NPCdialog oldManLighthouseDialogue;


    // =====================================================
    // PLAYER
    // =====================================================

    [Header("Player")]
    public Transform player;


    // =====================================================
    // PATH
    // =====================================================

    [Header("Lighthouse Path")]
    public Transform pathParent;


    // =====================================================
    // MOVEMENT
    // =====================================================

    [Header("Movement")]
    public float moveSpeed = 2f;
    public float pointReachDistance = 0.1f;


    // =====================================================
    // GUIDE
    // =====================================================

    [Header("Guide Behaviour")]
    public bool waitForPlayer = true;
    public float maxPlayerDistance = 4f;


    // =====================================================
    // ANIMATION
    // =====================================================

    [Header("Animation")]
    public Animator animator;
    public SpriteRenderer spriteRenderer;

    public string xParameter = "XInput";
    public string yParameter = "YInput";


    // =====================================================
    // STATE
    // =====================================================

    private Transform[] pathPoints;

    private int currentPointIndex;

    private bool started;
    private bool walking;
    private bool arrived;

    // Current direction used by LateUpdate.
    private Vector2 currentMoveDirection =
        Vector2.zero;


    // =====================================================
    // PUBLIC SAVE STATE
    // =====================================================

    public bool GuideStarted
    {
        get
        {
            return started;
        }
    }


    public int CurrentPointIndex
    {
        get
        {
            return currentPointIndex;
        }
    }


    public bool HasArrivedAtLighthouse
    {
        get
        {
            return arrived;
        }
    }


    // =====================================================
    // START
    // =====================================================

    void Start()
    {
        // ==========================================
        // GET NPC
        // ==========================================

        if (oldManNPC == null)
        {
            oldManNPC =
                GetComponent<NPC>();
        }


        // ==========================================
        // GET ANIMATOR
        // ==========================================

        if (animator == null)
        {
            animator =
                GetComponent<Animator>();
        }


        // ==========================================
        // GET SPRITE RENDERER
        // ==========================================

        if (spriteRenderer == null)
        {
            spriteRenderer =
                GetComponent<SpriteRenderer>();
        }


        // ==========================================
        // FIND PLAYER
        // ==========================================

        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag(
                    "Player"
                );


            if (playerObject != null)
            {
                player =
                    playerObject.transform;
            }
        }


        // ==========================================
        // GET PATH POINTS
        // ==========================================

        BuildPathPoints();


        // ==========================================
        // CHECK ANIMATOR PARAMETERS
        // ==========================================

        ValidateAnimatorParameters();
    }


    // =====================================================
    // BUILD PATH
    // =====================================================

    void BuildPathPoints()
    {
        if (pathParent == null)
        {
            Debug.LogWarning(
                "[OLD MAN GUIDE] Path Parent is missing."
            );

            return;
        }


        pathPoints =
            new Transform[
                pathParent.childCount
            ];


        for (int i = 0;
             i < pathParent.childCount;
             i++)
        {
            pathPoints[i] =
                pathParent.GetChild(i);
        }


        Debug.Log(
            "[OLD MAN GUIDE] Loaded " +
            pathPoints.Length +
            " lighthouse path points."
        );
    }


    // =====================================================
    // UPDATE
    // =====================================================

    void Update()
    {
        if (oldManNPC == null)
            return;


        // ==========================================
        // "FOLLOW ME" DIALOGUE FINISHED
        // ==========================================

        if (!started &&
            oldManNPC.LastCompletedDialogue ==
            oldManLighthouseDialogue)
        {
            StartLighthouseGuide();
        }


        // ==========================================
        // NOT CURRENTLY GUIDING
        // ==========================================

        if (!walking ||
            arrived)
        {
            return;
        }


        // ==========================================
        // GAME PAUSED
        // ==========================================

        if (PauseController.IsGamePaused)
        {
            currentMoveDirection =
                Vector2.zero;

            return;
        }


        // ==========================================
        // WAIT FOR PLAYER
        // ==========================================

        if (waitForPlayer &&
            player != null)
        {
            float distance =
                Vector2.Distance(
                    transform.position,
                    player.position
                );


            if (distance >
                maxPlayerDistance)
            {
                currentMoveDirection =
                    Vector2.zero;

                return;
            }
        }


        MoveAlongPath();
    }


    // =====================================================
    // LATE UPDATE
    //
    // IMPORTANT:
    //
    // We apply animation AFTER normal Update calls.
    // This prevents another Old Man script from
    // resetting XInput/YInput to idle while this
    // lighthouse guide owns movement.
    // =====================================================

    void LateUpdate()
    {
        if (!started)
            return;


        if (!walking)
            return;


        if (arrived)
            return;


        ApplyAnimation(
            currentMoveDirection
        );
    }


    // =====================================================
    // START LIGHTHOUSE GUIDE
    // =====================================================

    void StartLighthouseGuide()
    {
        if (started)
            return;


        started = true;


        // ==========================================
        // JOURNAL:
        // VISIT OLD MAN
        // ==========================================

        if (QuestManager.Instance != null)
        {
            QuestManager.Instance
                .MarkParolaOldManVisited();


            Debug.Log(
                "[JOURNAL] Old Man star awarded."
            );
        }
        else
        {
            Debug.LogWarning(
                "[JOURNAL] QuestManager.Instance is NULL."
            );
        }


        // ==========================================
        // CHECK PATH
        // ==========================================

        if (pathPoints == null ||
            pathPoints.Length == 0)
        {
            BuildPathPoints();
        }


        if (pathPoints == null ||
            pathPoints.Length == 0)
        {
            Debug.LogWarning(
                "[OLD MAN GUIDE] " +
                "OldManPathToLighthouse has no points."
            );

            return;
        }


        // ==========================================
        // BEGIN WALK
        // ==========================================

        currentPointIndex = 0;

        walking = true;
        if (GuideObjectiveUI.Instance != null)
        {
            GuideObjectiveUI.Instance
                .StartFollowingOldMan();
        }

        arrived = false;

        currentMoveDirection =
            Vector2.zero;


        // ==========================================
        // LOCK MANUAL TALK
        // ==========================================

        if (oldManNPC != null)
        {
            oldManNPC.allowManualInteraction =
                false;
        }


        Debug.Log(
            "OBJECTIVE: Follow the Old Man."
        );


        Debug.Log(
            "[OLD MAN GUIDE] Walking animation control ACTIVE."
        );
    }


    // =====================================================
    // MOVE ALONG PATH
    // =====================================================

    void MoveAlongPath()
    {
        if (pathPoints == null ||
            pathPoints.Length == 0)
        {
            currentMoveDirection =
                Vector2.zero;

            return;
        }


        if (currentPointIndex >=
            pathPoints.Length)
        {
            ArriveAtLighthouse();

            return;
        }


        Transform target =
            pathPoints[
                currentPointIndex
            ];


        if (target == null)
        {
            currentPointIndex++;

            return;
        }


        Vector2 difference =
            (Vector2)target.position -
            (Vector2)transform.position;


        // ==========================================
        // REACHED CURRENT POINT
        // ==========================================

        if (difference.magnitude <=
            pointReachDistance)
        {
            currentPointIndex++;


            if (currentPointIndex >=
                pathPoints.Length)
            {
                ArriveAtLighthouse();

                return;
            }


            return;
        }


        // ==========================================
        // GET DIRECTION
        // ==========================================

        Vector2 direction =
            difference.normalized;


        currentMoveDirection =
            direction;


        // ==========================================
        // MOVE
        // ==========================================

        transform.position =
            Vector2.MoveTowards(
                transform.position,
                target.position,
                moveSpeed *
                Time.deltaTime
            );


        // We also apply here for immediate response.
        // LateUpdate applies it again after other scripts.
        ApplyAnimation(
            direction
        );
    }


    // =====================================================
    // APPLY WALK ANIMATION
    // =====================================================

    void ApplyAnimation(
        Vector2 direction)
    {
        if (animator == null)
            return;


        animator.SetFloat(
            xParameter,
            direction.x
        );


        animator.SetFloat(
            yParameter,
            direction.y
        );


        // ==========================================
        // FLIP LEFT / RIGHT
        // ==========================================

        if (spriteRenderer != null &&
            Mathf.Abs(direction.x) >
            0.1f)
        {
            spriteRenderer.flipX =
                direction.x > 0f;
        }
    }


    // =====================================================
    // IDLE
    // =====================================================

    void SetIdle()
    {
        currentMoveDirection =
            Vector2.zero;


        if (animator == null)
            return;


        animator.SetFloat(
            xParameter,
            0f
        );


        animator.SetFloat(
            yParameter,
            0f
        );
    }


    // =====================================================
    // ARRIVED
    // =====================================================

    void ArriveAtLighthouse()
    {

        if (GuideObjectiveUI.Instance != null)
        {
            GuideObjectiveUI.Instance
                .StopFollowingOldMan();
        }


        if (arrived)
            return;


        walking = false;

        arrived = true;


        currentMoveDirection =
            Vector2.zero;


        SetIdle();


        Debug.Log(
            "Old Man arrived at Parola Lighthouse."
        );


        Debug.Log(
            "LIGHTHOUSE REVEAL READY."
        );


        Debug.Log(
            "[OLD MAN GUIDE] Walking animation control RELEASED."
        );
    }


    // =====================================================
    // CHECK ANIMATOR PARAMETERS
    // =====================================================

    void ValidateAnimatorParameters()
    {
        if (animator == null)
        {
            Debug.LogWarning(
                "[OLD MAN GUIDE] Animator is missing."
            );

            return;
        }


        bool foundX =
            false;

        bool foundY =
            false;


        foreach (
            AnimatorControllerParameter parameter
            in animator.parameters)
        {
            if (parameter.name ==
                xParameter)
            {
                foundX = true;
            }


            if (parameter.name ==
                yParameter)
            {
                foundY = true;
            }
        }


        if (!foundX)
        {
            Debug.LogError(
                "[OLD MAN GUIDE] Animator parameter '" +
                xParameter +
                "' does not exist."
            );
        }


        if (!foundY)
        {
            Debug.LogError(
                "[OLD MAN GUIDE] Animator parameter '" +
                yParameter +
                "' does not exist."
            );
        }


        if (foundX &&
            foundY)
        {
            Debug.Log(
                "[OLD MAN GUIDE] Animator parameters OK: " +
                xParameter +
                " / " +
                yParameter
            );
        }
    }


    // =====================================================
    // GIZMOS
    // =====================================================

    void OnDrawGizmosSelected()
    {
        if (pathParent == null)
            return;


        for (int i = 0;
             i < pathParent.childCount;
             i++)
        {
            Transform point =
                pathParent.GetChild(i);


            Gizmos.DrawWireSphere(
                point.position,
                0.15f
            );


            if (i > 0)
            {
                Transform previous =
                    pathParent.GetChild(
                        i - 1
                    );


                Gizmos.DrawLine(
                    previous.position,
                    point.position
                );
            }
        }
    }


    // =====================================================
    // RESTORE SAVE
    // =====================================================

    public void RestoreGuideState(
        bool savedStarted,
        bool savedArrived,
        int savedPointIndex)
    {
        started =
            savedStarted;


        arrived =
            savedArrived;


        currentPointIndex =
            savedPointIndex;


        walking =
            started &&
            !arrived;


        currentMoveDirection =
            Vector2.zero;


        // ==========================================
        // REPAIR JOURNAL STATE
        // ==========================================

        if (started &&
            QuestManager.Instance != null &&
            !QuestManager.Instance
                .visitedParolaOldMan)
        {
            QuestManager.Instance
                .MarkParolaOldManVisited();
        }


        if (arrived)
        {
            SetIdle();
        }


        Debug.Log(
            "[OLD MAN GUIDE RESTORE] Started = " +
            started +
            " | Walking = " +
            walking +
            " | Arrived = " +
            arrived +
            " | Point = " +
            currentPointIndex
        );
    }
}