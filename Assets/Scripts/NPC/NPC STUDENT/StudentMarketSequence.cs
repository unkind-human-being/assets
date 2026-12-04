using UnityEngine;

public class StudentMarketSequence : MonoBehaviour
{
    // =====================================================
    // CHECKPOINTS
    // =====================================================

    public enum StoryCheckpoint
    {
        StudentIntroduction = 0,
        VendorSequence = 1,
        GuidingToMasjid = 2,
        MasjidSequence = 3,
        GuidingToParola = 4,
        ParolaSequence = 5,
        NidzLeftForSchool = 6,
        OldManSequence = 7
    }

    private StoryCheckpoint currentCheckpoint =
        StoryCheckpoint.StudentIntroduction;


    // =====================================================
    // DETAILED STORY STAGES
    // =====================================================

    private enum StoryStage
    {
        // =========================
        // MARKET
        // =========================

        WaitingForVendorArrival,

        VendorIntroConversation,

        ReturningToPlayerAfterVendor,

        StudentTellsPlayerToAskVendor,

        WaitingForPlayerVendorConversation,

        ApproachingPlayerAfterVendorClue,

        StudentMasjidConversation,

        GuidingToMasjid,


        // =========================
        // MASJID
        // =========================

        ArrivedAtMasjid,

        StudentImamIntroConversation,

        ReturningToPlayerAfterImam,

        StudentTellsPlayerToAskImam,

        WaitingForPlayerImamConversation,

        ApproachingPlayerAfterImamClue,

        StudentParolaConversation,


        // =========================
        // PAROLA
        // =========================

        GuidingToParola,

        ArrivedAtParola,

        ParolaFirstClueConversation,

        ParolaPlayerNidzPlanConversation,

        MovingToOldManForHelpOffer,

        ParolaOfferHelpConversation,

        ReturningToPlayerForGoodbye,

        ParolaNidzGoodbyeConversation,

        WaitingForPlayerOldManConversation,

        Finished
    }


    // =====================================================
    // CHARACTERS
    // =====================================================

    [Header("Characters")]

    public NPC studentNPC;

    public NPC vendorNPC;

    public NPC imamNPC;

    public Transform player;


    // =====================================================
    // EXISTING GUIDE TO VENDOR
    // =====================================================

    [Header("Existing Vendor Guide")]

    public StudentLeadToVendor leadToVendor;


    // =====================================================
    // MARKET DIALOGUES
    // =====================================================

    [Header("Market Dialogue Assets")]

    public NPCdialog studentVendorIntro;

    public NPCdialog studentAfterVendor;

    public NPCdialog fishVendorBrotherClue;

    public NPCdialog studentToMasjid;


    // =====================================================
    // MASJID DIALOGUES
    // =====================================================

    [Header("Masjid Dialogue Assets")]

    public NPCdialog studentImamIntro;

    public NPCdialog studentAfterImam;

    public NPCdialog imamParolaClue;

    public NPCdialog studentToParola;


    // =====================================================
    // PAROLA
    // =====================================================

    [Header("Parola Characters")]

    public NPC parolaOldManNPC;

    public Transform parolaOldManTransform;


    [Header("Parola Dialogue Assets")]

    public NPCdialog parolaFirstClue;

    public NPCdialog parolaPlayerNidzPlan;

    public NPCdialog parolaOfferHelp;

    public NPCdialog parolaNidzGoodbye;

    public NPCdialog parolaOldManLighthouse;


    // =====================================================
    // GUIDE PATHS
    // =====================================================

    [Header("Guide Paths")]

    public Transform guidePathToMasjid;

    public Transform guidePathToParola;


    // =====================================================
    // CHECKPOINT RESUME POINTS
    // =====================================================

    [Header("Checkpoint Resume Points")]

    [Tooltip(
        "Use StudentStopAtVendor here. " +
        "When the game reloads during the Vendor mission, " +
        "Nidz will restart here."
    )]
    public Transform vendorResumePoint;


    // =====================================================
    // MOVEMENT SETTINGS
    // =====================================================

    [Header("Approach Movement")]

    public float approachSpeed = 2f;

    public float talkDistance = 1.2f;


    [Header("Guide Movement")]

    public float guideSpeed = 2f;

    public float pointReachDistance = 0.1f;


    [Header("Wait For Player")]

    public bool waitForPlayer = true;

    public float maxPlayerDistance = 4f;


    // =====================================================
    // SCHOOL DEPARTURE
    // =====================================================

    [Header("Nidz School Departure")]

    public StudentLeaveForSchool studentLeaveForSchool;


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
    // PRIVATE DATA
    // =====================================================

    private StoryStage stage =
        StoryStage.WaitingForVendorArrival;


    private Transform[] masjidPoints;

    private Transform[] parolaPoints;


    // These represent the NEXT point Nidz is heading toward.
    private int currentMasjidPoint;

    private int currentParolaPoint;


    // =====================================================
    // START
    // =====================================================

    void Start()
    {
        if (studentNPC == null)
        {
            studentNPC =
                GetComponent<NPC>();
        }


        if (leadToVendor == null)
        {
            leadToVendor =
                GetComponent<StudentLeadToVendor>();
        }


        if (animator == null)
        {
            animator =
                GetComponent<Animator>();
        }


        if (spriteRenderer == null)
        {
            spriteRenderer =
                GetComponent<SpriteRenderer>();
        }


        if (studentLeaveForSchool == null)
        {
            studentLeaveForSchool =
                GetComponent<StudentLeaveForSchool>();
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
        // LOAD GUIDE PATHS
        // ==========================================

        masjidPoints =
            GetPathPoints(
                guidePathToMasjid
            );


        parolaPoints =
            GetPathPoints(
                guidePathToParola
            );


        // ==========================================
        // PREPARE VENDOR
        // ==========================================

        if (vendorNPC != null)
        {
            vendorNPC.dialogData =
                fishVendorBrotherClue;

            vendorNPC.allowManualInteraction =
                false;
        }


        // ==========================================
        // PREPARE IMAM
        // ==========================================

        if (imamNPC != null)
        {
            imamNPC.dialogData =
                imamParolaClue;

            imamNPC.allowManualInteraction =
                false;
        }


        // ==========================================
        // PREPARE OLD MAN
        // ==========================================

        if (parolaOldManNPC != null)
        {
            parolaOldManNPC.dialogData =
                parolaOldManLighthouse;

            parolaOldManNPC.allowManualInteraction =
                false;
        }
    }


    // =====================================================
    // UPDATE
    // =====================================================

    void Update()
    {
        if (studentNPC == null ||
            player == null ||
            leadToVendor == null)
        {
            return;
        }


        switch (stage)
        {
            // =================================================
            // WAIT UNTIL NIDZ REACHES VENDOR
            // =================================================

            case StoryStage.WaitingForVendorArrival:

                if (leadToVendor.HasArrivedAtVendor)
                {
                    // Vendor mission is now our safe checkpoint.
                    currentCheckpoint =
                        StoryCheckpoint.VendorSequence;


                    DisableBaseStudentMovement();

                    SetIdle();


                    studentNPC.PlayScriptedDialogue(
                        studentVendorIntro
                    );


                    stage =
                        StoryStage
                        .VendorIntroConversation;


                    Debug.Log(
                        "CHECKPOINT: Vendor Sequence"
                    );
                }

                break;


            // =================================================
            // NIDZ <-> VENDOR
            // =================================================

            case StoryStage.VendorIntroConversation:

                SetIdle();


                if (!studentNPC.IsDialogActive)
                {
                    if (studentNPC.LastCompletedDialogue ==
                        studentVendorIntro)
                    {
                        stage =
                            StoryStage
                            .ReturningToPlayerAfterVendor;
                    }
                    else
                    {
                        studentNPC.PlayScriptedDialogue(
                            studentVendorIntro
                        );
                    }
                }

                break;


            // =================================================
            // NIDZ RETURNS TO PLAYER
            // =================================================

            case StoryStage.ReturningToPlayerAfterVendor:

                if (PauseController.IsGamePaused)
                    break;


                if (MoveTowardPlayer())
                {
                    SetIdle();


                    studentNPC.PlayScriptedDialogue(
                        studentAfterVendor
                    );


                    stage =
                        StoryStage
                        .StudentTellsPlayerToAskVendor;
                }

                break;


            // =================================================
            // "GO ASK THE VENDOR"
            // =================================================

            case StoryStage.StudentTellsPlayerToAskVendor:

                SetIdle();


                if (!studentNPC.IsDialogActive)
                {
                    if (studentNPC.LastCompletedDialogue ==
                        studentAfterVendor)
                    {
                        if (vendorNPC != null)
                        {
                            vendorNPC.allowManualInteraction =
                                true;
                        }


                        stage =
                            StoryStage
                            .WaitingForPlayerVendorConversation;


                        Debug.Log(
                            "OBJECTIVE: Talk to the Fish Vendor."
                        );
                    }
                    else
                    {
                        stage =
                            StoryStage
                            .ReturningToPlayerAfterVendor;
                    }
                }

                break;


            // =================================================
            // PLAYER <-> VENDOR
            // =================================================

            case StoryStage.WaitingForPlayerVendorConversation:

                SetIdle();


                if (vendorNPC != null &&
                    vendorNPC.LastCompletedDialogue ==
                    fishVendorBrotherClue)
                {
                    vendorNPC.allowManualInteraction =
                        false;


                    stage =
                        StoryStage
                        .ApproachingPlayerAfterVendorClue;


                    Debug.Log(
                        "CLUE FOUND: Brother went toward Masjid Jamih."
                    );
                }

                break;


            // =================================================
            // NIDZ APPROACHES PLAYER
            // =================================================

            case StoryStage.ApproachingPlayerAfterVendorClue:

                if (PauseController.IsGamePaused)
                    break;


                if (MoveTowardPlayer())
                {
                    SetIdle();


                    studentNPC.PlayScriptedDialogue(
                        studentToMasjid
                    );


                    stage =
                        StoryStage
                        .StudentMasjidConversation;
                }

                break;


            // =================================================
            // "MASJID JAMIH? COME WITH ME."
            // =================================================

            case StoryStage.StudentMasjidConversation:

                SetIdle();


                if (!studentNPC.IsDialogActive)
                {
                    if (studentNPC.LastCompletedDialogue ==
                        studentToMasjid)
                    {
                        StartGuideToMasjid();
                    }
                    else
                    {
                        stage =
                            StoryStage
                            .ApproachingPlayerAfterVendorClue;
                    }
                }

                break;


            // =================================================
            // GUIDE TO MASJID
            // =================================================

            case StoryStage.GuidingToMasjid:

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


                MoveAlongMasjidPath();

                break;


            // =================================================
            // ARRIVED AT MASJID
            // =================================================

            case StoryStage.ArrivedAtMasjid:

                SetIdle();


                studentNPC.PlayScriptedDialogue(
                    studentImamIntro
                );


                stage =
                    StoryStage
                    .StudentImamIntroConversation;

                break;


            // =================================================
            // NIDZ <-> IMAM
            // =================================================

            case StoryStage.StudentImamIntroConversation:

                SetIdle();


                if (!studentNPC.IsDialogActive)
                {
                    if (studentNPC.LastCompletedDialogue ==
                        studentImamIntro)
                    {
                        stage =
                            StoryStage
                            .ReturningToPlayerAfterImam;
                    }
                    else
                    {
                        studentNPC.PlayScriptedDialogue(
                            studentImamIntro
                        );
                    }
                }

                break;


            // =================================================
            // NIDZ RETURNS TO PLAYER
            // =================================================

            case StoryStage.ReturningToPlayerAfterImam:

                if (PauseController.IsGamePaused)
                    break;


                if (MoveTowardPlayer())
                {
                    SetIdle();


                    studentNPC.PlayScriptedDialogue(
                        studentAfterImam
                    );


                    stage =
                        StoryStage
                        .StudentTellsPlayerToAskImam;
                }

                break;


            // =================================================
            // "GO ASK THE IMAM"
            // =================================================

            case StoryStage.StudentTellsPlayerToAskImam:

                SetIdle();


                if (!studentNPC.IsDialogActive)
                {
                    if (studentNPC.LastCompletedDialogue ==
                        studentAfterImam)
                    {
                        if (imamNPC != null)
                        {
                            imamNPC.allowManualInteraction =
                                true;
                        }


                        stage =
                            StoryStage
                            .WaitingForPlayerImamConversation;


                        Debug.Log(
                            "OBJECTIVE: Talk to the Imam."
                        );
                    }
                    else
                    {
                        stage =
                            StoryStage
                            .ReturningToPlayerAfterImam;
                    }
                }

                break;


            // =================================================
            // PLAYER <-> IMAM
            // =================================================

            case StoryStage.WaitingForPlayerImamConversation:

                SetIdle();


                if (imamNPC != null &&
                    imamNPC.LastCompletedDialogue ==
                    imamParolaClue)
                {
                    imamNPC.allowManualInteraction =
                        false;


                    stage =
                        StoryStage
                        .ApproachingPlayerAfterImamClue;


                    Debug.Log(
                        "CLUE FOUND: Brother went toward Parola."
                    );
                }

                break;


            // =================================================
            // NIDZ APPROACHES PLAYER AFTER IMAM
            // =================================================

            case StoryStage.ApproachingPlayerAfterImamClue:

                if (PauseController.IsGamePaused)
                    break;


                if (MoveTowardPlayer())
                {
                    SetIdle();


                    studentNPC.PlayScriptedDialogue(
                        studentToParola
                    );


                    stage =
                        StoryStage
                        .StudentParolaConversation;
                }

                break;


            // =================================================
            // "PAROLA? I KNOW THAT PLACE."
            // =================================================

            case StoryStage.StudentParolaConversation:

                SetIdle();


                if (!studentNPC.IsDialogActive)
                {
                    if (studentNPC.LastCompletedDialogue ==
                        studentToParola)
                    {
                        StartGuideToParola();
                    }
                    else
                    {
                        stage =
                            StoryStage
                            .ApproachingPlayerAfterImamClue;
                    }
                }

                break;


            // =================================================
            // GUIDE TO PAROLA
            // =================================================

            case StoryStage.GuidingToParola:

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


                MoveAlongParolaPath();

                break;


            // =================================================
            // ARRIVED AT PAROLA
            // =================================================

            case StoryStage.ArrivedAtParola:

                SetIdle();


                Debug.Log(
                    "Student and Player arrived at Parola."
                );


                studentNPC.PlayScriptedDialogue(
                    parolaFirstClue
                );


                stage =
                    StoryStage
                    .ParolaFirstClueConversation;

                break;


            // =================================================
            // PAROLA FIRST CLUE
            // =================================================

            case StoryStage.ParolaFirstClueConversation:

                SetIdle();


                if (!studentNPC.IsDialogActive)
                {
                    if (studentNPC.LastCompletedDialogue ==
                        parolaFirstClue)
                    {
                        studentNPC.PlayScriptedDialogue(
                            parolaPlayerNidzPlan
                        );


                        stage =
                            StoryStage
                            .ParolaPlayerNidzPlanConversation;
                    }
                    else
                    {
                        studentNPC.PlayScriptedDialogue(
                            parolaFirstClue
                        );
                    }
                }

                break;


            // =================================================
            // PLAYER + NIDZ PLAN
            // =================================================

            case StoryStage.ParolaPlayerNidzPlanConversation:

                SetIdle();


                if (!studentNPC.IsDialogActive)
                {
                    if (studentNPC.LastCompletedDialogue ==
                        parolaPlayerNidzPlan)
                    {
                        stage =
                            StoryStage
                            .MovingToOldManForHelpOffer;
                    }
                    else
                    {
                        studentNPC.PlayScriptedDialogue(
                            parolaPlayerNidzPlan
                        );
                    }
                }

                break;


            // =================================================
            // NIDZ WALKS TO OLD MAN
            // =================================================

            case StoryStage.MovingToOldManForHelpOffer:

                if (PauseController.IsGamePaused)
                    break;


                if (MoveTowardTarget(
                        parolaOldManTransform,
                        talkDistance))
                {
                    SetIdle();


                    studentNPC.PlayScriptedDialogue(
                        parolaOfferHelp
                    );


                    stage =
                        StoryStage
                        .ParolaOfferHelpConversation;
                }

                break;


            // =================================================
            // OFFER HELP
            // =================================================

            case StoryStage.ParolaOfferHelpConversation:

                SetIdle();


                if (!studentNPC.IsDialogActive)
                {
                    if (studentNPC.LastCompletedDialogue ==
                        parolaOfferHelp)
                    {
                        stage =
                            StoryStage
                            .ReturningToPlayerForGoodbye;
                    }
                    else
                    {
                        studentNPC.PlayScriptedDialogue(
                            parolaOfferHelp
                        );
                    }
                }

                break;


            // =================================================
            // NIDZ RETURNS TO PLAYER
            // =================================================

            case StoryStage.ReturningToPlayerForGoodbye:

                if (PauseController.IsGamePaused)
                    break;


                if (MoveTowardPlayer())
                {
                    SetIdle();


                    studentNPC.PlayScriptedDialogue(
                        parolaNidzGoodbye
                    );


                    stage =
                        StoryStage
                        .ParolaNidzGoodbyeConversation;
                }

                break;


            // =================================================
            // NIDZ GOODBYE
            // =================================================

            case StoryStage.ParolaNidzGoodbyeConversation:

                SetIdle();


                if (!studentNPC.IsDialogActive)
                {
                    if (studentNPC.LastCompletedDialogue ==
                        parolaNidzGoodbye)
                    {
                        // --------------------------------------
                        // New major checkpoint.
                        // Nidz is no longer the active guide.
                        // --------------------------------------

                        currentCheckpoint =
                            StoryCheckpoint
                            .NidzLeftForSchool;


                        if (studentLeaveForSchool != null)
                        {
                            studentLeaveForSchool
                                .BeginDeparture();
                        }


                        if (parolaOldManNPC != null)
                        {
                            parolaOldManNPC
                                .allowManualInteraction =
                                true;
                        }


                        Debug.Log(
                            "CHECKPOINT: Nidz Left For School"
                        );


                        Debug.Log(
                            "OBJECTIVE: Talk to the Old Man."
                        );


                        stage =
                            StoryStage
                            .WaitingForPlayerOldManConversation;
                    }
                    else
                    {
                        studentNPC.PlayScriptedDialogue(
                            parolaNidzGoodbye
                        );
                    }
                }

                break;


            // =================================================
            // WAIT FOR PLAYER TO TALK TO OLD MAN
            // =================================================

            case StoryStage.WaitingForPlayerOldManConversation:

                // IMPORTANT:
                // Do not keep forcing Nidz to Idle
                // while StudentLeaveForSchool is moving him.

                if (!IsStudentLeavingForSchool())
                {
                    SetIdle();
                }


                if (parolaOldManNPC != null &&
                    parolaOldManNPC.LastCompletedDialogue ==
                    parolaOldManLighthouse)
                {
                    parolaOldManNPC.allowManualInteraction =
                        false;


                    currentCheckpoint =
                        StoryCheckpoint.OldManSequence;


                    Debug.Log(
                        "CHECKPOINT: Old Man Sequence"
                    );


                    Debug.Log(
                        "OLD MAN: Follow me."
                    );


                    stage =
                        StoryStage.Finished;
                }

                break;


            // =================================================
            // STUDENT STORY FINISHED
            // =================================================

            case StoryStage.Finished:

                // Old Man / school scripts control things now.
                // Do NOT fight StudentLeaveForSchool animation.

                if (!IsStudentLeavingForSchool())
                {
                    SetIdle();
                }

                break;
        }
    }


    // =====================================================
    // PATH ARRAY
    // =====================================================

    Transform[] GetPathPoints(
        Transform pathParent
    )
    {
        if (pathParent == null)
        {
            return null;
        }


        Transform[] points =
            new Transform[
                pathParent.childCount
            ];


        for (int i = 0;
             i < pathParent.childCount;
             i++)
        {
            points[i] =
                pathParent.GetChild(i);
        }


        return points;
    }


    // =====================================================
    // MOVE TOWARD TARGET
    // =====================================================

    bool MoveTowardTarget(
        Transform target,
        float stopDistance)
    {
        if (target == null)
            return true;


        float distance =
            Vector2.Distance(
                transform.position,
                target.position
            );


        if (distance <= stopDistance)
        {
            SetIdle();

            return true;
        }


        Vector2 direction =
            (
                target.position -
                transform.position
            ).normalized;


        transform.position =
            Vector2.MoveTowards(
                transform.position,
                target.position,
                approachSpeed *
                Time.deltaTime
            );


        SetWalking(
            direction
        );


        return false;
    }


    // =====================================================
    // MOVE TOWARD PLAYER
    // =====================================================

    bool MoveTowardPlayer()
    {
        float distance =
            Vector2.Distance(
                transform.position,
                player.position
            );


        if (distance <= talkDistance)
        {
            return true;
        }


        Vector2 direction =
            (
                player.position -
                transform.position
            ).normalized;


        transform.position =
            Vector2.MoveTowards(
                transform.position,
                player.position,
                approachSpeed *
                Time.deltaTime
            );


        SetWalking(
            direction
        );


        return false;
    }


    // =====================================================
    // WAIT FOR PLAYER
    // =====================================================

    bool ShouldWaitForPlayer()
    {
        if (!waitForPlayer)
        {
            return false;
        }


        float distance =
            Vector2.Distance(
                transform.position,
                player.position
            );


        return distance >
               maxPlayerDistance;
    }


    // =====================================================
    // START MASJID GUIDE
    // =====================================================

    void StartGuideToMasjid()
    {
        if (masjidPoints == null ||
            masjidPoints.Length == 0)
        {
            Debug.LogWarning(
                "GuidePathToMasjid has no points."
            );

            return;
        }


        DisableBaseStudentMovement();


        currentCheckpoint =
            StoryCheckpoint.GuidingToMasjid;


        currentMasjidPoint = 0;


        stage =
            StoryStage.GuidingToMasjid;


        // ==========================================
        // FOLLOW NIDZ UI
        // ==========================================

        StartFollowNidzReminder();


        Debug.Log(
            "CHECKPOINT: Guiding To Masjid"
        );


        Debug.Log(
            "OBJECTIVE: Follow Nidz to Masjid Jamih."
        );
    }


    // =====================================================
    // MOVE ALONG MASJID PATH
    // =====================================================

    void MoveAlongMasjidPath()
    {
        if (currentMasjidPoint >=
            masjidPoints.Length)
        {
            ArriveAtMasjid();

            return;
        }


        Transform target =
            masjidPoints[
                currentMasjidPoint
            ];


        Vector2 difference =
            target.position -
            transform.position;


        if (difference.magnitude <=
            pointReachDistance)
        {
            currentMasjidPoint++;


            if (currentMasjidPoint >=
                masjidPoints.Length)
            {
                ArriveAtMasjid();
            }


            return;
        }


        Vector2 direction =
            difference.normalized;


        transform.position =
            Vector2.MoveTowards(
                transform.position,
                target.position,
                guideSpeed *
                Time.deltaTime
            );


        SetWalking(
            direction
        );
    }


    // =====================================================
    // ARRIVE MASJID
    // =====================================================

    void ArriveAtMasjid()
    {
        SetIdle();


        // Stop reminder because destination reached.
        StopFollowNidzReminder();


        currentCheckpoint =
            StoryCheckpoint.MasjidSequence;


        stage =
            StoryStage.ArrivedAtMasjid;


        Debug.Log(
            "CHECKPOINT: Masjid Sequence"
        );
    }


    // =====================================================
    // START PAROLA GUIDE
    // =====================================================

    void StartGuideToParola()
    {
        if (parolaPoints == null ||
            parolaPoints.Length == 0)
        {
            Debug.LogWarning(
                "GuidePathToParola has no points."
            );

            return;
        }


        DisableBaseStudentMovement();


        currentCheckpoint =
            StoryCheckpoint.GuidingToParola;


        currentParolaPoint = 0;


        stage =
            StoryStage.GuidingToParola;


        // ==========================================
        // FOLLOW NIDZ UI
        // ==========================================

        StartFollowNidzReminder();


        Debug.Log(
            "CHECKPOINT: Guiding To Parola"
        );


        Debug.Log(
            "OBJECTIVE: Follow Nidz to Parola."
        );
    }


    // =====================================================
    // MOVE ALONG PAROLA PATH
    // =====================================================

    void MoveAlongParolaPath()
    {
        if (currentParolaPoint >=
            parolaPoints.Length)
        {
            ArriveAtParola();

            return;
        }


        Transform target =
            parolaPoints[
                currentParolaPoint
            ];


        Vector2 difference =
            target.position -
            transform.position;


        if (difference.magnitude <=
            pointReachDistance)
        {
            currentParolaPoint++;


            if (currentParolaPoint >=
                parolaPoints.Length)
            {
                ArriveAtParola();
            }


            return;
        }


        Vector2 direction =
            difference.normalized;


        transform.position =
            Vector2.MoveTowards(
                transform.position,
                target.position,
                guideSpeed *
                Time.deltaTime
            );


        SetWalking(
            direction
        );
    }


    // =====================================================
    // ARRIVE PAROLA
    // =====================================================

    void ArriveAtParola()
    {
        SetIdle();


        // ==========================================
        // DESTINATION REACHED
        // ==========================================

        StopFollowNidzReminder();


        currentCheckpoint =
            StoryCheckpoint.ParolaSequence;


        stage =
            StoryStage.ArrivedAtParola;


        Debug.Log(
            "CHECKPOINT: Parola Sequence"
        );
    }


    // =====================================================
    // ANIMATION
    // =====================================================

    void SetWalking(
        Vector2 direction
    )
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
            Mathf.Abs(direction.x) > 0.1f)
        {
            spriteRenderer.flipX =
                direction.x > 0f;
        }
    }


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


    // =====================================================
    // CHECK IF NIDZ IS LEAVING
    // =====================================================

    bool IsStudentLeavingForSchool()
    {
        if (studentLeaveForSchool == null)
        {
            return false;
        }


        return
            studentLeaveForSchool.DepartureStarted &&
            !studentLeaveForSchool.DepartureFinished;
    }


    // =====================================================
    // DISABLE OLD MOVEMENT CONTROLLERS
    // =====================================================

    void DisableBaseStudentMovement()
    {
        waypointmover patrol =
            GetComponent<waypointmover>();


        NPCAutoApproach approach =
            GetComponent<NPCAutoApproach>();


        StudentLeadToVendor vendorGuide =
            GetComponent<StudentLeadToVendor>();


        if (patrol != null)
        {
            patrol.enabled = false;
        }


        if (approach != null)
        {
            approach.enabled = false;
        }


        if (vendorGuide != null)
        {
            vendorGuide.enabled = false;
        }
    }


    // =====================================================
    // ENABLE INITIAL MOVEMENT
    // =====================================================

    void EnableInitialStudentMovement()
    {
        waypointmover patrol =
            GetComponent<waypointmover>();


        NPCAutoApproach approach =
            GetComponent<NPCAutoApproach>();


        StudentLeadToVendor vendorGuide =
            GetComponent<StudentLeadToVendor>();


        if (patrol != null)
        {
            patrol.enabled = true;
        }


        if (approach != null)
        {
            approach.enabled = true;
        }


        if (vendorGuide != null)
        {
            vendorGuide.enabled = true;
        }
    }


    // =====================================================
    //
    // SAVE GETTERS
    //
    // =====================================================

    public int GetSaveStage()
    {
        return (int)stage;
    }


    public int GetCheckpoint()
    {
        return (int)currentCheckpoint;
    }


    public int GetMasjidGuidePoint()
    {
        return currentMasjidPoint;
    }


    public int GetParolaGuidePoint()
    {
        return currentParolaPoint;
    }


    // =====================================================
    //
    // NEW CHECKPOINT RESTORE
    //
    // =====================================================

    public void RestoreFromCheckpoint(
        int checkpointValue,
        int savedMasjidPoint,
        int savedParolaPoint)
    {
        checkpointValue =
            Mathf.Clamp(
                checkpointValue,
                0,
                (int)StoryCheckpoint.OldManSequence
            );


        currentCheckpoint =
            (StoryCheckpoint)
            checkpointValue;


        // Make sure old movement scripts cannot
        // fight with the restored story.
        DisableBaseStudentMovement();


        // Lock all story NPCs first.
        if (vendorNPC != null)
        {
            vendorNPC.allowManualInteraction =
                false;
        }


        if (imamNPC != null)
        {
            imamNPC.allowManualInteraction =
                false;
        }


        if (parolaOldManNPC != null)
        {
            parolaOldManNPC.allowManualInteraction =
                false;
        }


        Debug.Log(
            "RESTORING CHECKPOINT: " +
            currentCheckpoint
        );


        switch (currentCheckpoint)
        {
            case StoryCheckpoint.StudentIntroduction:

                RestoreStudentIntroductionCheckpoint();

                break;


            case StoryCheckpoint.VendorSequence:

                RestoreVendorCheckpoint();

                break;


            case StoryCheckpoint.GuidingToMasjid:

                RestoreMasjidGuide(
                    savedMasjidPoint
                );

                break;


            case StoryCheckpoint.MasjidSequence:

                RestoreMasjidCheckpoint();

                break;


            case StoryCheckpoint.GuidingToParola:

                RestoreParolaGuide(
                    savedParolaPoint
                );

                break;


            case StoryCheckpoint.ParolaSequence:

                RestoreParolaCheckpoint();

                break;


            case StoryCheckpoint.NidzLeftForSchool:

                RestoreNidzLeftCheckpoint();

                break;


            case StoryCheckpoint.OldManSequence:

                RestoreOldManCheckpoint();

                break;
        }
    }


    // =====================================================
    // RESTORE: INITIAL STUDENT
    // =====================================================

    void RestoreStudentIntroductionCheckpoint()
    {
        currentCheckpoint =
            StoryCheckpoint.StudentIntroduction;


        stage =
            StoryStage.WaitingForVendorArrival;


        EnableInitialStudentMovement();


        Debug.Log(
            "RESUME: Student Introduction"
        );
    }


    // =====================================================
    // RESTORE: VENDOR
    // =====================================================

    void RestoreVendorCheckpoint()
    {
        currentCheckpoint =
            StoryCheckpoint.VendorSequence;


        DisableBaseStudentMovement();


        if (vendorResumePoint != null)
        {
            transform.position =
                vendorResumePoint.position;
        }
        else
        {
            Debug.LogWarning(
                "Vendor Resume Point is missing. " +
                "Assign StudentStopAtVendor."
            );
        }


        SetIdle();


        if (vendorNPC != null)
        {
            vendorNPC.allowManualInteraction =
                false;
        }


        // Replay the Vendor mission from its safe beginning.
        studentNPC.PlayScriptedDialogue(
            studentVendorIntro
        );


        stage =
            StoryStage.VendorIntroConversation;


        Debug.Log(
            "RESUME CHECKPOINT: Vendor Sequence"
        );
    }


    // =====================================================
    // RESTORE: WALKING TO MASJID
    // =====================================================

    void RestoreMasjidGuide(
        int savedPoint)
    {
        currentCheckpoint =
            StoryCheckpoint.GuidingToMasjid;


        DisableBaseStudentMovement();


        if (masjidPoints == null ||
            masjidPoints.Length == 0)
        {
            Debug.LogWarning(
                "Cannot restore Masjid guide. " +
                "GuidePathToMasjid has no points."
            );

            return;
        }


        int targetIndex =
            Mathf.Clamp(
                savedPoint,
                0,
                masjidPoints.Length - 1
            );


        int snapIndex;


        if (targetIndex > 0)
        {
            snapIndex =
                targetIndex - 1;
        }
        else
        {
            snapIndex = 0;
        }


        transform.position =
            masjidPoints[
                snapIndex
            ].position;


        // Continue toward the next point.
        if (masjidPoints.Length > 1)
        {
            currentMasjidPoint =
                Mathf.Min(
                    snapIndex + 1,
                    masjidPoints.Length - 1
                );
        }
        else
        {
            currentMasjidPoint = 0;
        }


        stage =
            StoryStage.GuidingToMasjid;


        SetIdle();

        StartFollowNidzReminder();


        Debug.Log(
            "RESUME GUIDE TO MASJID. " +
            "Nidz placed at point " +
            snapIndex +
            ", heading to point " +
            currentMasjidPoint
        );
    }


    // =====================================================
    // RESTORE: MASJID STORY
    // =====================================================

    void RestoreMasjidCheckpoint()
    {
        currentCheckpoint =
            StoryCheckpoint.MasjidSequence;


        DisableBaseStudentMovement();


        if (masjidPoints != null &&
            masjidPoints.Length > 0)
        {
            transform.position =
                masjidPoints[
                    masjidPoints.Length - 1
                ].position;
        }


        SetIdle();


        if (imamNPC != null)
        {
            imamNPC.allowManualInteraction =
                false;
        }


        // Replay Masjid section from the safe beginning.
        studentNPC.PlayScriptedDialogue(
            studentImamIntro
        );


        stage =
            StoryStage
            .StudentImamIntroConversation;


        Debug.Log(
            "RESUME CHECKPOINT: Masjid Sequence"
        );
    }


    // =====================================================
    // RESTORE: WALKING TO PAROLA
    // =====================================================

    void RestoreParolaGuide(
        int savedPoint)
    {
        currentCheckpoint =
            StoryCheckpoint.GuidingToParola;


        DisableBaseStudentMovement();


        if (parolaPoints == null ||
            parolaPoints.Length == 0)
        {
            Debug.LogWarning(
                "Cannot restore Parola guide. " +
                "GuidePathToParola has no points."
            );

            return;
        }


        int targetIndex =
            Mathf.Clamp(
                savedPoint,
                0,
                parolaPoints.Length - 1
            );


        int snapIndex;


        if (targetIndex > 0)
        {
            snapIndex =
                targetIndex - 1;
        }
        else
        {
            snapIndex = 0;
        }


        transform.position =
            parolaPoints[
                snapIndex
            ].position;


        if (parolaPoints.Length > 1)
        {
            currentParolaPoint =
                Mathf.Min(
                    snapIndex + 1,
                    parolaPoints.Length - 1
                );
        }
        else
        {
            currentParolaPoint = 0;
        }


        stage =
            StoryStage.GuidingToParola;


        SetIdle();

        StartFollowNidzReminder();


        Debug.Log(
            "RESUME GUIDE TO PAROLA. " +
            "Nidz placed at point " +
            snapIndex +
            ", heading to point " +
            currentParolaPoint
        );
    }


    // =====================================================
    // RESTORE: PAROLA STORY
    // =====================================================

    void RestoreParolaCheckpoint()
    {
        currentCheckpoint =
            StoryCheckpoint.ParolaSequence;


        DisableBaseStudentMovement();


        if (parolaPoints != null &&
            parolaPoints.Length > 0)
        {
            transform.position =
                parolaPoints[
                    parolaPoints.Length - 1
                ].position;
        }


        SetIdle();


        if (parolaOldManNPC != null)
        {
            parolaOldManNPC.allowManualInteraction =
                false;
        }


        // Replay Parola section from its safe beginning.
        studentNPC.PlayScriptedDialogue(
            parolaFirstClue
        );


        stage =
            StoryStage
            .ParolaFirstClueConversation;


        Debug.Log(
            "RESUME CHECKPOINT: Parola Sequence"
        );
    }


    // =====================================================
    // RESTORE: NIDZ HAS LEFT
    // =====================================================

    void RestoreNidzLeftCheckpoint()
    {
        currentCheckpoint =
            StoryCheckpoint.NidzLeftForSchool;


        DisableBaseStudentMovement();


        // Nidz's exact position will come from SaveableNPC.
        // StudentLeaveForSchool.RestoreDeparture will restore
        // whether he is still walking or already finished.


        if (parolaOldManNPC != null)
        {
            parolaOldManNPC.allowManualInteraction =
                true;
        }


        stage =
            StoryStage
            .WaitingForPlayerOldManConversation;


        Debug.Log(
            "RESUME: Nidz has left / Old Man available."
        );
    }


    // =====================================================
    // RESTORE: OLD MAN SECTION
    // =====================================================

    void RestoreOldManCheckpoint()
    {
        currentCheckpoint =
            StoryCheckpoint.OldManSequence;


        DisableBaseStudentMovement();


        if (parolaOldManNPC != null)
        {
            parolaOldManNPC.allowManualInteraction =
                false;
        }


        stage =
            StoryStage.Finished;


        Debug.Log(
            "RESUME: Old Man lighthouse sequence."
        );
    }


    // =====================================================
    // LEGACY RESTORE
    // Keep this so old code will still compile if referenced.
    // =====================================================

    public void RestoreSaveStage(
        int savedStage)
    {
        savedStage =
            Mathf.Clamp(
                savedStage,
                0,
                (int)StoryStage.Finished
            );


        stage =
            (StoryStage)savedStage;


        RestoreInteractionLocks();
    }


    // =====================================================
    // INTERACTION LOCK RESTORE
    // =====================================================

    void RestoreInteractionLocks()
    {
        if (vendorNPC != null)
        {
            vendorNPC.allowManualInteraction =
                false;
        }


        if (imamNPC != null)
        {
            imamNPC.allowManualInteraction =
                false;
        }


        if (parolaOldManNPC != null)
        {
            parolaOldManNPC.allowManualInteraction =
                false;
        }


        if (stage ==
            StoryStage
            .WaitingForPlayerVendorConversation)
        {
            if (vendorNPC != null)
            {
                vendorNPC.allowManualInteraction =
                    true;
            }
        }


        if (stage ==
            StoryStage
            .WaitingForPlayerImamConversation)
        {
            if (imamNPC != null)
            {
                imamNPC.allowManualInteraction =
                    true;
            }
        }


        if (stage ==
            StoryStage
            .WaitingForPlayerOldManConversation)
        {
            if (parolaOldManNPC != null)
            {
                parolaOldManNPC.allowManualInteraction =
                    true;
            }
        }
    }


    // =====================================================
    // GUIDE OBJECTIVE UI
    // =====================================================

    void StartFollowNidzReminder()
    {
        if (GuideObjectiveUI.Instance != null)
        {
            GuideObjectiveUI.Instance
                .StartFollowingStudent();
        }
    }


    void StopFollowNidzReminder()
    {
        if (GuideObjectiveUI.Instance != null)
        {
            GuideObjectiveUI.Instance
                .StopFollowingStudent();
        }
    }

}