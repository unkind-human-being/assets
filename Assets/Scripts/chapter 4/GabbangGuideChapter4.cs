using UnityEngine;

public class GabbangGuideChapter4 : MonoBehaviour
{
    [Header("References")]

    public NPC npc;

    public Chapter4GabbangManager
        chapterManager;


    [Header("Dialogue Assets")]

    public NPCdialog firstDialogue;

    public NPCdialog brotherDialogue;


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
                Chapter4GabbangManager.Instance;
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
        }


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
        }
    }


    // =====================================================
    // INTERACTION
    // =====================================================

    public bool HandleInteraction()
    {
        GameData data =
            SaveSystem.LoadGame();


        bool alreadyMet =
            data != null &&
            data.metGabbangGuide;


        // First interaction.
        if (!alreadyMet)
        {
            if (chapterManager != null)
            {
                chapterManager
                    .MarkGabbangGuideMet();
            }


            if (npc != null &&
                firstDialogue != null)
            {
                npc.dialogData =
                    firstDialogue;
            }


            return false;
        }


        // Return visit.
        if (chapterManager != null)
        {
            chapterManager.OpenChoices();
        }


        return true;
    }


    // =====================================================
    // BROTHER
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


    void RefreshSavedState()
    {
        GameData data =
            SaveSystem.LoadGame();


        if (data == null)
            return;


        firstDialogueHandled =
            data.metGabbangGuide;


        brotherDialogueHandled =
            data.gabbangBrotherClueReceived;
    }
}