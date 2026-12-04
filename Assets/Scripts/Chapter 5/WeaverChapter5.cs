using UnityEngine;

public class WeaverChapter5 : MonoBehaviour
{
    // =====================================================
    // REFERENCES
    // =====================================================

    [Header("References")]

    public NPC npc;

    public Chapter5WeavingManager chapterManager;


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
                Chapter5WeavingManager.Instance;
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
                "CHAPTER 5: First Weaver dialogue finished."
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
            brotherDialogueStarted =
                false;


            brotherDialogueHandled =
                true;


            if (chapterManager != null)
            {
                chapterManager
                    .OnBrotherDialogueFinished();
            }


            Debug.Log(
                "CHAPTER 5: Brother clue received."
            );
        }
    }


    // =====================================================
    // NPC INTERACTION BRIDGE
    // =====================================================

    public bool HandleInteraction()
    {
        GameData data =
            SaveSystem.LoadGame();


        bool alreadyMet =
            data != null &&
            data.metWeaver;


        // ==========================================
        // FIRST VISIT
        // ==========================================

        if (!alreadyMet)
        {
            if (chapterManager != null)
            {
                chapterManager
                    .MarkWeaverMet();
            }


            if (npc != null &&
                firstDialogue != null)
            {
                npc.dialogData =
                    firstDialogue;
            }


            return false;
        }


        // ==========================================
        // RETURN VISIT
        // ==========================================

        if (chapterManager != null)
        {
            chapterManager.OpenChoices();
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
            Debug.LogWarning(
                "CHAPTER 5: Brother dialogue missing."
            );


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
    // LOAD
    // =====================================================

    void RefreshSavedState()
    {
        GameData data =
            SaveSystem.LoadGame();


        if (data == null)
            return;


        firstDialogueHandled =
            data.metWeaver;


        brotherDialogueHandled =
            data.weavingBrotherClueReceived;
    }
}