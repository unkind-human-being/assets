using UnityEngine;

public class OldManWrenchSequence : MonoBehaviour
{
    // =====================================================
    // STAGES
    // =====================================================

    private enum WrenchStage
    {
        WaitingForGetWrenchConversation,

        WalkingToWrench,

        WrenchFoundConversation,

        WaitingForPlayerPickup,

        ReturnConversation,

        WalkingBackToLighthouse,

        HistoryConversation,

        ReadyForQuiz
    }


    // =====================================================
    // OLD MAN
    // =====================================================

    [Header("Old Man")]
    public NPC oldManNPC;


    // =====================================================
    // LIGHTHOUSE GUIDE
    //
    // IMPORTANT:
    // This tells this script when the first
    // lighthouse guide currently owns movement.
    // =====================================================

    [Header("Lighthouse Guide")]

    public OldManLeadToLighthouse lighthouseGuide;


    // =====================================================
    // DIALOGUES
    // =====================================================

    [Header("Dialogue Assets")]

    public NPCdialog getWrenchDialogue;

    public NPCdialog wrenchFoundDialogue;

    [Tooltip(
        "Dialogue played immediately after Player takes wrench."
    )]
    public NPCdialog returnDialogue;

    [Tooltip(
        "Short history dialogue after returning to lighthouse."
    )]
    public NPCdialog lighthouseHistoryDialogue;


    // =====================================================
    // WRENCH
    // =====================================================

    [Header("Wrench")]

    public WrenchPickup wrenchPickup;


    // =====================================================
    // PATHS
    // =====================================================

    [Header("Paths")]

    public Transform pathToWrench;

    public Transform pathBackToLighthouse;


    // =====================================================
    // PLAYER
    // =====================================================

    [Header("Player")]

    public Transform player;


    // =====================================================
    // WAIT FOR PLAYER
    // =====================================================

    [Header("Wait For Player")]

    public bool waitForPlayer = true;

    public float maxPlayerDistance = 4f;


    // =====================================================
    // MOVEMENT
    // =====================================================

    [Header("Movement")]

    public float moveSpeed = 2f;

    public float pointReachDistance = 0.1f;


    // =====================================================
    // ANIMATION
    // =====================================================

    [Header("Animation")]

    public Animator animator;

    public SpriteRenderer spriteRenderer;


    [Header("Animator Parameters")]

    public string xParameter = "XInput";

    public string yParameter = "YInput";


    // =====================================================
    // STATE
    // =====================================================

    private WrenchStage stage =
        WrenchStage
            .WaitingForGetWrenchConversation;


    private Transform[] wrenchPathPoints;

    private Transform[] returnPathPoints;


    private int currentPathPoint;

    private bool getWrenchHandled;

    private bool returnDialogueStarted;


    // =====================================================
    // QUIZ STATUS
    // =====================================================

    public bool RepairQuizReady
    {
        get
        {
            return
                stage ==
                WrenchStage.ReadyForQuiz;
        }
    }


    // =====================================================
    // START
    // =====================================================

    void Start()
    {
        // ==========================================
        // NPC
        // ==========================================

        if (oldManNPC == null)
        {
            oldManNPC =
                GetComponent<NPC>();
        }


        // ==========================================
        // LIGHTHOUSE GUIDE
        // ==========================================

        if (lighthouseGuide == null)
        {
            lighthouseGuide =
                GetComponent<OldManLeadToLighthouse>();
        }


        // ==========================================
        // ANIMATOR
        // ==========================================

        if (animator == null)
        {
            animator =
                GetComponent<Animator>();
        }


        // ==========================================
        // SPRITE RENDERER
        // ==========================================

        if (spriteRenderer == null)
        {
            spriteRenderer =
                GetComponent<SpriteRenderer>();
        }


        // ==========================================
        // PLAYER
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
        // PATHS
        // ==========================================

        wrenchPathPoints =
            GetPathPoints(
                pathToWrench
            );


        returnPathPoints =
            GetPathPoints(
                pathBackToLighthouse
            );


        // ==========================================
        // WRENCH
        // ==========================================

        if (wrenchPickup != null)
        {
            wrenchPickup.canPickup =
                false;
        }
    }


    // =====================================================
    // UPDATE
    // =====================================================

    void Update()
    {
        if (oldManNPC == null)
            return;


        // =================================================
        // VERY IMPORTANT:
        //
        // The Old Man is currently walking from his
        // original position to Parola Lighthouse.
        //
        // OldManLeadToLighthouse owns:
        //
        //      movement
        //      XInput
        //      YInput
        //
        // DO NOT call SetIdle() from this script.
        // =================================================

        if (lighthouseGuide != null &&
            lighthouseGuide.GuideStarted &&
            !lighthouseGuide.HasArrivedAtLighthouse)
        {
            return;
        }


        // =================================================
        // WRENCH SEQUENCE
        // =================================================

        switch (stage)
        {
            // =================================================
            // WAIT FOR:
            // OldMan_GetWrench
            // =================================================

            case WrenchStage
                .WaitingForGetWrenchConversation:


                // Now it is safe to idle because
                // Old Man has already reached
                // Parola Lighthouse.
                SetIdle();


                if (getWrenchHandled)
                    break;


                if (oldManNPC.LastCompletedDialogue ==
                    getWrenchDialogue)
                {
                    getWrenchHandled = true;


                    oldManNPC.allowManualInteraction =
                        false;


                    StartWalkingToWrench();
                }


                break;


            // =================================================
            // WALK TO WRENCH
            // =================================================

            case WrenchStage
                .WalkingToWrench:


                if (PauseController.IsGamePaused)
                {
                    SetIdle();

                    break;
                }


                if (ShouldWaitForPlayer())
                {
                    SetIdle();

                    break;
                }


                MoveAlongPath(
                    wrenchPathPoints,
                    true
                );


                break;


            // =================================================
            // WRENCH FOUND
            // =================================================

            case WrenchStage
                .WrenchFoundConversation:


                SetIdle();


                if (!oldManNPC.IsDialogActive)
                {
                    if (oldManNPC.LastCompletedDialogue ==
                        wrenchFoundDialogue)
                    {
                        if (wrenchPickup != null)
                        {
                            wrenchPickup.EnablePickup();
                        }


                        stage =
                            WrenchStage
                                .WaitingForPlayerPickup;


                        Debug.Log(
                            "OBJECTIVE: Take the wrench."
                        );
                    }
                    else
                    {
                        oldManNPC.PlayScriptedDialogue(
                            wrenchFoundDialogue
                        );
                    }
                }


                break;


            // =================================================
            // WAIT FOR PLAYER TO TAKE WRENCH
            // =================================================

            case WrenchStage
                .WaitingForPlayerPickup:


                SetIdle();


                if (wrenchPickup != null &&
                    wrenchPickup.HasBeenCollected &&
                    !returnDialogueStarted)
                {
                    returnDialogueStarted =
                        true;


                    oldManNPC.PlayScriptedDialogue(
                        returnDialogue
                    );


                    stage =
                        WrenchStage
                            .ReturnConversation;


                    Debug.Log(
                        "Wrench taken. Starting ReturnToLighthouse."
                    );
                }


                break;


            // =================================================
            // RETURN DIALOGUE
            // =================================================

            case WrenchStage
                .ReturnConversation:


                SetIdle();


                if (!oldManNPC.IsDialogActive)
                {
                    if (oldManNPC.LastCompletedDialogue ==
                        returnDialogue)
                    {
                        StartWalkingBack();
                    }
                    else
                    {
                        oldManNPC.PlayScriptedDialogue(
                            returnDialogue
                        );
                    }
                }


                break;


            // =================================================
            // WALK BACK TO LIGHTHOUSE
            // =================================================

            case WrenchStage
                .WalkingBackToLighthouse:


                if (PauseController.IsGamePaused)
                {
                    SetIdle();

                    break;
                }


                if (ShouldWaitForPlayer())
                {
                    SetIdle();

                    break;
                }


                MoveAlongPath(
                    returnPathPoints,
                    false
                );


                break;


            // =================================================
            // HISTORY CONVERSATION
            // =================================================

            case WrenchStage
                .HistoryConversation:


                SetIdle();


                if (!oldManNPC.IsDialogActive)
                {
                    if (oldManNPC.LastCompletedDialogue ==
                        lighthouseHistoryDialogue)
                    {
                        stage =
                            WrenchStage
                                .ReadyForQuiz;


                        Debug.Log(
                            "Parola history completed."
                        );


                        Debug.Log(
                            "LIGHTHOUSE REPAIR QUIZ READY."
                        );
                    }
                    else
                    {
                        oldManNPC.PlayScriptedDialogue(
                            lighthouseHistoryDialogue
                        );
                    }
                }


                break;


            // =================================================
            // READY FOR QUIZ
            // =================================================

            case WrenchStage
                .ReadyForQuiz:


                SetIdle();


                break;
        }
    }


    // =====================================================
    // START WALKING TO WRENCH
    // =====================================================

    void StartWalkingToWrench()
    {
        if (wrenchPathPoints == null ||
            wrenchPathPoints.Length == 0)
        {
            Debug.LogWarning(
                "GuidePathToWrench has no points."
            );


            return;
        }


        currentPathPoint = 0;


        stage =
            WrenchStage
                .WalkingToWrench;


        Debug.Log(
            "OBJECTIVE: Follow Old Man to wrench."
        );
    }


    // =====================================================
    // ARRIVED AT WRENCH
    // =====================================================

    void ArrivedAtWrench()
    {
        SetIdle();


        oldManNPC.PlayScriptedDialogue(
            wrenchFoundDialogue
        );


        stage =
            WrenchStage
                .WrenchFoundConversation;


        Debug.Log(
            "Old Man reached wrench location."
        );
    }


    // =====================================================
    // START WALKING BACK
    // =====================================================

    void StartWalkingBack()
    {
        if (returnPathPoints == null ||
            returnPathPoints.Length == 0)
        {
            Debug.LogWarning(
                "GuidePathBackToLighthouse has no points."
            );


            return;
        }


        currentPathPoint = 0;


        stage =
            WrenchStage
                .WalkingBackToLighthouse;


        Debug.Log(
            "OBJECTIVE: Return to Parola Lighthouse."
        );
    }


    // =====================================================
    // ARRIVED BACK AT LIGHTHOUSE
    // =====================================================

    void ArrivedBackAtLighthouse()
    {
        SetIdle();


        Debug.Log(
            "Old Man and Player returned to lighthouse."
        );


        // ==========================================
        // HISTORY / QUIZ INFORMATION
        // ==========================================

        oldManNPC.PlayScriptedDialogue(
            lighthouseHistoryDialogue
        );


        stage =
            WrenchStage
                .HistoryConversation;
    }


    // =====================================================
    // MOVE ALONG PATH
    // =====================================================

    void MoveAlongPath(
        Transform[] points,
        bool goingToWrench)
    {
        if (points == null ||
            points.Length == 0)
        {
            return;
        }


        // ==========================================
        // END OF PATH
        // ==========================================

        if (currentPathPoint >=
            points.Length)
        {
            if (goingToWrench)
            {
                ArrivedAtWrench();
            }
            else
            {
                ArrivedBackAtLighthouse();
            }


            return;
        }


        Transform target =
            points[
                currentPathPoint
            ];


        Vector2 difference =
            target.position -
            transform.position;


        // ==========================================
        // REACHED POINT
        // ==========================================

        if (difference.magnitude <=
            pointReachDistance)
        {
            currentPathPoint++;


            if (currentPathPoint >=
                points.Length)
            {
                if (goingToWrench)
                {
                    ArrivedAtWrench();
                }
                else
                {
                    ArrivedBackAtLighthouse();
                }
            }


            return;
        }


        // ==========================================
        // WALK
        // ==========================================

        Vector2 direction =
            difference.normalized;


        transform.position =
            Vector2.MoveTowards(
                transform.position,
                target.position,
                moveSpeed *
                Time.deltaTime
            );


        SetWalking(
            direction
        );
    }


    // =====================================================
    // SHOULD WAIT FOR PLAYER
    // =====================================================

    bool ShouldWaitForPlayer()
    {
        if (!waitForPlayer ||
            player == null)
        {
            return false;
        }


        float distance =
            Vector2.Distance(
                transform.position,
                player.position
            );


        return
            distance >
            maxPlayerDistance;
    }


    // =====================================================
    // GET PATH POINTS
    // =====================================================

    Transform[] GetPathPoints(
        Transform parent)
    {
        if (parent == null)
            return null;


        Transform[] points =
            new Transform[
                parent.childCount
            ];


        for (int i = 0;
             i < parent.childCount;
             i++)
        {
            points[i] =
                parent.GetChild(i);
        }


        return points;
    }


    // =====================================================
    // WALK ANIMATION
    // =====================================================

    void SetWalking(
        Vector2 direction)
    {
        if (animator != null)
        {
            animator.SetFloat(
                xParameter,
                direction.x
            );


            animator.SetFloat(
                yParameter,
                direction.y
            );
        }


        if (spriteRenderer != null &&
            Mathf.Abs(direction.x) >
            0.1f)
        {
            spriteRenderer.flipX =
                direction.x > 0f;
        }
    }


    // =====================================================
    // IDLE ANIMATION
    // =====================================================

    void SetIdle()
    {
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
}