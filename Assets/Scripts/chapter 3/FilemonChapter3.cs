using UnityEngine;

public class FilemonChapter3 : MonoBehaviour
{
    // =====================================================
    // REFERENCES
    // =====================================================

    [Header("References")]

    public NPC npc;

    public Chapter3KutaManager chapterManager;


    // =====================================================
    // DIALOGUES
    // =====================================================

    [Header("Dialogue Assets")]

    public NPCdialog firstDialogue;

    public NPCdialog brotherDialogue;


    // =====================================================
    // STATE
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
                Chapter3KutaManager.Instance;
        }


        RefreshSavedState();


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


        // ==========================================
        // FIRST DIALOGUE FINISHED
        // ==========================================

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
                "CHAPTER 3: Filemon dialogue finished."
            );
        }


        // ==========================================
        // BROTHER DIALOGUE FINISHED
        // ==========================================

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
        }
    }


    // =====================================================
    // NPC INTERACTION
    // =====================================================

    public bool HandleInteraction()
    {
        if (npc == null)
            return false;


        GameData data =
            SaveSystem.LoadGame();


        bool alreadyMet =
            data != null &&
            data.metFilemon;


        // ==========================================
        // FIRST INTERACTION
        // ==========================================

        if (!alreadyMet)
        {
            if (chapterManager != null)
            {
                chapterManager
                    .MarkFilemonMet();
            }


            if (firstDialogue != null)
            {
                npc.dialogData =
                    firstDialogue;
            }


            // Let NPC.cs play normal dialogue.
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
        if (npc == null ||
            brotherDialogue == null)
        {
            return;
        }


        if (chapterManager != null)
        {
            chapterManager.CloseChoices();
        }


        brotherDialogueStarted =
            true;


        brotherDialogueHandled =
            false;


        npc.PlayScriptedDialogue(
            brotherDialogue
        );
    }


    // =====================================================
    // LOAD STATE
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
            data.metFilemon;


        brotherDialogueHandled =
            data.kutaBrotherClueReceived;
    }
}