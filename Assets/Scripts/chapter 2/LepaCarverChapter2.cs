using UnityEngine;

public class LepaCarverChapter2 : MonoBehaviour
{
    // =====================================================
    // REFERENCES
    // =====================================================

    [Header("References")]

    public NPC npc;

    public Chapter2LepaManager chapterManager;


    // =====================================================
    // DIALOGUES
    // =====================================================

    [Header("Dialogue Assets")]

    [Tooltip(
        "First conversation with the Lepa Carver."
    )]
    public NPCdialog firstDialogue;


    [Tooltip(
        "Dialogue started by the Brother button."
    )]
    public NPCdialog brotherDialogue;


    // =====================================================
    // RUNTIME STATE
    // =====================================================

    private bool firstDialogueHandled;

    private bool brotherDialogueStarted;

    private bool brotherDialogueHandled;


    // =====================================================
    // START
    // =====================================================

    void Start()
    {
        if (npc == null)
        {
            npc =
                GetComponent<NPC>();
        }


        if (chapterManager == null)
        {
            chapterManager =
                Chapter2LepaManager.Instance;
        }


        RefreshSavedState();


        // First normal interaction uses
        // Lepa_FirstTalk.
        if (npc != null &&
            firstDialogue != null)
        {
            npc.dialogData =
                firstDialogue;
        }
    }


    // =====================================================
    // UPDATE
    // =====================================================

    void Update()
    {
        if (npc == null)
            return;


        // =================================================
        // FIRST DIALOGUE FINISHED
        // =================================================

        if (!firstDialogueHandled &&
            firstDialogue != null &&
            !npc.IsDialogActive &&
            npc.LastCompletedDialogue ==
            firstDialogue)
        {
            firstDialogueHandled =
                true;


            if (chapterManager != null)
            {
                chapterManager
                    .OnFirstDialogueFinished();
            }


            Debug.Log(
                "CHAPTER 2: Met the Lepa Carver."
            );
        }


        // =================================================
        // BROTHER DIALOGUE FINISHED
        // =================================================

        if (brotherDialogueStarted &&
            !brotherDialogueHandled &&
            brotherDialogue != null &&
            !npc.IsDialogActive &&
            npc.LastCompletedDialogue ==
            brotherDialogue)
        {
            brotherDialogueHandled =
                true;


            brotherDialogueStarted =
                false;


            if (chapterManager != null)
            {
                chapterManager
                    .OnBrotherDialogueFinished();
            }


            Debug.Log(
                "CHAPTER 2: Brother clue received."
            );
        }
    }


    // =====================================================
    // CALLED FROM NPC.INTERACT()
    // =====================================================

    public bool HandleInteraction()
    {
        if (npc == null)
            return false;


        GameData data =
            SaveSystem.LoadGame();


        bool alreadyMet =
            data != null &&
            data.metLepaCarver;


        // ==========================================
        // FIRST MEETING
        // ==========================================

        if (!alreadyMet)
        {
            // Award Star 1 immediately.
            if (chapterManager != null)
            {
                chapterManager
                    .MarkLepaCarverMet();
            }


            // Use Lepa_FirstTalk.
            if (firstDialogue != null)
            {
                npc.dialogData =
                    firstDialogue;
            }


            // FALSE means:
            // let NPC.cs open normal dialogue.
            return false;
        }


        // ==========================================
        // RETURN VISIT
        // ==========================================

        if (chapterManager != null)
        {
            chapterManager
                .OpenChoices();
        }


        return true;
    }


    // =====================================================
    // BROTHER BUTTON
    // =====================================================

    public void PlayBrotherDialogue()
    {
        if (npc == null)
        {
            Debug.LogWarning(
                "LepaCarverChapter2: NPC missing."
            );

            return;
        }


        if (brotherDialogue == null)
        {
            Debug.LogWarning(
                "LepaCarverChapter2: Brother dialogue missing."
            );

            return;
        }


        // ==========================================
        // CLOSE CHOICE PANEL
        //
        // FIX:
        // CloseChoices() takes NO argument.
        // ==========================================

        if (chapterManager != null)
        {
            chapterManager
                .CloseChoices();
        }


        brotherDialogueStarted =
            true;


        brotherDialogueHandled =
            false;


        npc.PlayScriptedDialogue(
            brotherDialogue
        );


        Debug.Log(
            "CHAPTER 2: Starting Brother dialogue."
        );
    }


    // =====================================================
    // LOAD SAVE STATE
    // =====================================================

    void RefreshSavedState()
    {
        GameData data =
            SaveSystem.LoadGame();


        if (data == null)
        {
            firstDialogueHandled =
                false;


            brotherDialogueHandled =
                false;


            return;
        }


        firstDialogueHandled =
            data.metLepaCarver;


        brotherDialogueHandled =
            data.lepaBrotherClueReceived;
    }
}