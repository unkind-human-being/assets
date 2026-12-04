using UnityEngine;
using UnityEngine.UI;

public class JournalRewardManager : MonoBehaviour
{
    // =====================================================
    // STUDENT
    // =====================================================

    [Header("Student")]

    [Tooltip("Actual moving Student/Nidz NPC component.")]
    public NPC studentNPC;

    [Tooltip(
        "The first Nidz dialogue where he gives the Journal."
    )]
    public NPCdialog studentIntroDialogue;


    // =====================================================
    // JOURNAL REWARD
    // =====================================================

    [Header("Journal Reward UI")]

    public GameObject journalRewardPopup;

    public Button journalRewardButton;


    // =====================================================
    // NORMAL JOURNAL BUTTON
    // =====================================================

    [Header("Existing Journal")]

    public GameObject journalButtonObject;

    public Button existingJournalButton;


    // =====================================================
    // STATE
    // =====================================================

    private bool journalUnlocked;

    private bool rewardShown;

    private bool initialized;


    public bool HasJournal
    {
        get
        {
            return journalUnlocked;
        }
    }


    // =====================================================
    // START
    // =====================================================

    void Start()
    {
        // ==========================================
        // HIDE REWARD POPUP INITIALLY
        // ==========================================

        if (journalRewardPopup != null)
        {
            journalRewardPopup.SetActive(false);
        }


        // ==========================================
        // HIDE NORMAL JOURNAL UNTIL SAVE IS LOADED
        // ==========================================

        if (journalButtonObject != null)
        {
            journalButtonObject.SetActive(false);
        }


        // ==========================================
        // REWARD BUTTON
        // ==========================================

        if (journalRewardButton != null)
        {
            journalRewardButton.onClick.RemoveListener(
                OpenRewardJournal
            );

            journalRewardButton.onClick.AddListener(
                OpenRewardJournal
            );
        }


        initialized = true;


        Debug.Log(
            "[JOURNAL] JournalRewardManager initialized."
        );
    }


    // =====================================================
    // UPDATE
    // =====================================================

    void Update()
    {
        if (!initialized)
            return;


        // ==========================================
        // SAVE SYSTEM SAYS PLAYER ALREADY OWNS IT
        // ==========================================

        if (!journalUnlocked &&
            AutoSaveManager.Instance != null &&
            AutoSaveManager.Instance.hasJournal)
        {
            RestoreOwnedJournal();

            return;
        }


        // Already owns it.
        if (journalUnlocked)
            return;


        // Reward currently being displayed.
        if (rewardShown)
            return;


        // ==========================================
        // CHECK 1:
        // EXACT INTRO DIALOGUE COMPLETED
        // ==========================================

        bool introDialogueCompleted = false;


        if (studentNPC != null &&
            studentIntroDialogue != null)
        {
            introDialogueCompleted =
                studentNPC.LastCompletedDialogue ==
                studentIntroDialogue;
        }


        // ==========================================
        // CHECK 2:
        // QUEST MANAGER CONFIRMS STUDENT WAS MET
        //
        // This is our reliable backup trigger.
        // ==========================================

        bool studentQuestCompleted = false;


        if (QuestManager.Instance != null)
        {
            studentQuestCompleted =
                QuestManager.Instance.metStudent;
        }


        // ==========================================
        // GIVE JOURNAL
        // ==========================================

        if (introDialogueCompleted ||
            studentQuestCompleted)
        {
            Debug.Log(
                "[JOURNAL] Student introduction completed. Giving Journal."
            );


            GiveJournal();
        }
    }


    // =====================================================
    // GIVE JOURNAL
    // =====================================================

    void GiveJournal()
    {
        if (journalUnlocked)
            return;


        if (rewardShown)
            return;


        // ==========================================
        // PLAYER OWNS JOURNAL IMMEDIATELY
        // ==========================================

        journalUnlocked = true;

        rewardShown = true;


        // ==========================================
        // SAVE IMMEDIATELY
        // ==========================================

        if (AutoSaveManager.Instance != null)
        {
            AutoSaveManager.Instance.hasJournal = true;


            AutoSaveManager.Instance.SaveGame();
        }
        else
        {
            Debug.LogWarning(
                "[JOURNAL] AutoSaveManager not found."
            );
        }


        // ==========================================
        // FREEZE NORMAL GAMEPLAY
        // ==========================================

        PauseController.SetPause(true);


        // ==========================================
        // SHOW JOURNAL ACQUIRED
        // ==========================================

        if (journalRewardPopup != null)
        {
            journalRewardPopup.SetActive(true);
        }
        else
        {
            Debug.LogWarning(
                "[JOURNAL] Journal Reward Popup is missing."
            );
        }


        // Normal journal button remains hidden
        // until player clicks reward.
        if (journalButtonObject != null)
        {
            journalButtonObject.SetActive(false);
        }


        Debug.Log(
            "JOURNAL ACQUIRED AND SAVED."
        );
    }


    // =====================================================
    // PLAYER CLICKS JOURNAL REWARD
    // =====================================================

    public void OpenRewardJournal()
    {
        journalUnlocked = true;

        rewardShown = true;


        // ==========================================
        // HIDE ACQUIRED POPUP
        // ==========================================

        if (journalRewardPopup != null)
        {
            journalRewardPopup.SetActive(false);
        }


        // ==========================================
        // ENABLE PERMANENT JOURNAL BUTTON
        // ==========================================

        if (journalButtonObject != null)
        {
            journalButtonObject.SetActive(true);
        }


        // ==========================================
        // RETURN PLAYER CONTROL
        // ==========================================

        PauseController.SetPause(false);


        // ==========================================
        // SAVE AGAIN
        // ==========================================

        if (AutoSaveManager.Instance != null)
        {
            AutoSaveManager.Instance.hasJournal = true;

            AutoSaveManager.Instance.SaveGame();
        }


        // ==========================================
        // OPEN EXISTING JOURNAL UI
        // ==========================================

        if (existingJournalButton != null)
        {
            existingJournalButton.onClick.Invoke();
        }
        else
        {
            Debug.LogWarning(
                "[JOURNAL] Existing Journal Button is missing."
            );
        }


        Debug.Log(
            "[JOURNAL] Journal opened."
        );
    }


    // =====================================================
    // RESTORE JOURNAL WITHOUT SHOWING REWARD AGAIN
    // =====================================================

    void RestoreOwnedJournal()
    {
        journalUnlocked = true;

        rewardShown = true;


        if (journalRewardPopup != null)
        {
            journalRewardPopup.SetActive(false);
        }


        if (journalButtonObject != null)
        {
            journalButtonObject.SetActive(true);
        }


        Debug.Log(
            "[JOURNAL] Existing Journal ownership restored."
        );
    }


    // =====================================================
    // CALLED BY AUTOSAVE MANAGER
    // =====================================================

    public void ApplyLoadedJournalState(
        bool savedHasJournal)
    {
        Debug.Log(
            "[JOURNAL LOAD] hasJournal = " +
            savedHasJournal
        );


        // ==========================================
        // PLAYER ALREADY OWNS JOURNAL
        // ==========================================

        if (savedHasJournal)
        {
            RestoreOwnedJournal();

            return;
        }


        // ==========================================
        // SAVE SAYS FALSE.
        //
        // Reset state, BUT Update() will check
        // QuestManager.metStudent.
        //
        // Therefore old saves where the Student
        // was already met will repair themselves.
        // ==========================================

        journalUnlocked = false;

        rewardShown = false;


        if (journalRewardPopup != null)
        {
            journalRewardPopup.SetActive(false);
        }


        if (journalButtonObject != null)
        {
            journalButtonObject.SetActive(false);
        }


        Debug.Log(
            "[JOURNAL LOAD] Journal not yet owned."
        );
    }
}