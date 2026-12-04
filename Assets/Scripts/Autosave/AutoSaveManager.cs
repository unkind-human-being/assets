using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoSaveManager : MonoBehaviour
{
    public static AutoSaveManager Instance;


    // =====================================================
    // PLAYER
    // =====================================================

    [Header("Player")]
    public Transform player;


    [Header("Player Data")]
    public int coins;
    public int currentQuestId;


    // =====================================================
    // STORY
    // =====================================================

    [Header("Story Progress")]
    public bool hasTalkedToFirstNpc;
    public bool foundBrother;


    // =====================================================
    // QUEST
    // =====================================================

    [Header("MVP Quest Progress")]

    public bool talkedToFishVendor;
    public bool talkedToElder;

    public bool completedBudBongaoLesson;
    public bool passedQuiz;

    public bool budBongaoBadgeUnlocked;
    public bool budBongaoJournalUnlocked;

    public int chapter1Step;

    public bool metStudent;


    // =====================================================
    // JOURNAL
    // =====================================================

    [Header("Journal")]
    public bool hasJournal;


    // =====================================================
    // AUTOSAVE
    // =====================================================

    [Header("Autosave Settings")]
    public float autosaveInterval = 10f;

    private float autosaveTimer;


    // =====================================================
    // AWAKE
    // =====================================================

    void Awake()
    {
        Instance = this;

        FindPlayerIfNeeded();
    }


    // =====================================================
    // START
    // =====================================================

    IEnumerator Start()
    {
        // Wait one frame so Player/NPC/Managers
        // are ready before restoring data.
        yield return null;

        LoadGame();
    }


    // =====================================================
    // UPDATE
    // =====================================================

    void Update()
    {
        autosaveTimer +=
            Time.deltaTime;


        if (autosaveTimer >=
            autosaveInterval)
        {
            SaveGame();

            autosaveTimer = 0f;
        }
    }


    // =====================================================
    // FIND PLAYER
    // =====================================================

    void FindPlayerIfNeeded()
    {
        if (player != null)
            return;


        GameObject foundPlayer =
            GameObject.FindGameObjectWithTag(
                "Player"
            );


        if (foundPlayer != null)
        {
            player =
                foundPlayer.transform;
        }
    }


    // =====================================================
    //
    // SAVE GAME
    //
    // =====================================================

    public void SaveGame()
    {
        FindPlayerIfNeeded();


        if (player == null)
        {
            Debug.LogWarning(
                "Player is not assigned in AutoSaveManager."
            );

            return;
        }


        // =================================================
        // LOAD PREVIOUS SAVE
        //
        // Used as backup for data that might not
        // currently have a manager in this scene.
        // =================================================

        GameData oldData =
            SaveSystem.LoadGame();


        // IMPORTANT:
        // Reuse the existing GameData object whenever a save exists.
        // This preserves Chapter 2 (and future chapter) fields that are
        // written directly by their own chapter managers.
        GameData data =
            oldData != null
                ? oldData
                : new GameData();


        // =================================================
        // PLAYER PROFILE
        //
        // THIS FIXES:
        //
        // Female becoming Male after Continue
        // Custom name becoming "Player"
        // =================================================

        if (PlayerProfile.Instance != null)
        {
            data.playerName =
                PlayerProfile.Instance
                    .GetPlayerName();


            data.playerGender =
                PlayerProfile.Instance
                    .playerGender;


            Debug.Log(
                "[SAVE PROFILE] Name = " +
                data.playerName +
                " | Gender = " +
                data.playerGender
            );
        }

        // ==========================================
        // PLAYER PROFILE IS TEMPORARILY MISSING
        //
        // Never erase previous profile information.
        // ==========================================

        else if (oldData != null)
        {
            data.playerName =
                oldData.playerName;


            data.playerGender =
                oldData.playerGender;


            Debug.Log(
                "[SAVE PROFILE] PlayerProfile unavailable. " +
                "Keeping previous profile: " +
                data.playerName +
                " | Gender = " +
                data.playerGender
            );
        }

        // ==========================================
        // FINAL FALLBACK
        // ==========================================

        else
        {
            data.playerName =
                "Player";


            data.playerGender =
                0;
        }


        // =================================================
        // PLAYER POSITION
        // =================================================

        if (!TransitionData.IsPortalTransition())
        {
            data.playerX =
                player.position.x;


            data.playerY =
                player.position.y;
        }
        else
        {
            // During portal movement,
            // don't save a temporary spawn position.

            if (oldData != null)
            {
                data.playerX =
                    oldData.playerX;


                data.playerY =
                    oldData.playerY;
            }
            else
            {
                data.playerX =
                    player.position.x;


                data.playerY =
                    player.position.y;
            }


            Debug.Log(
                "Portal transition: keeping previous player position."
            );
        }


        // =================================================
        // PLAYER DATA
        // =================================================

        data.coins =
            coins;


        data.currentQuestId =
            currentQuestId;


        // =================================================
        // STORY
        // =================================================

        data.hasTalkedToFirstNpc =
            hasTalkedToFirstNpc;


        data.foundBrother =
            foundBrother;


        // =================================================
        // JOURNAL
        // =================================================

        data.hasJournal =
            hasJournal;


        // =================================================
        // GET LATEST QUEST VALUES
        // =================================================

        if (QuestManager.Instance != null)
        {
            chapter1Step =
                QuestManager.Instance.chapter1Step;


            metStudent =
                QuestManager.Instance.metStudent;


            talkedToFishVendor =
                QuestManager.Instance
                    .talkedToFishVendor;


            talkedToElder =
                QuestManager.Instance
                    .talkedToElder;


            completedBudBongaoLesson =
                QuestManager.Instance
                    .completedBudBongaoLesson;


            passedQuiz =
                QuestManager.Instance
                    .passedQuiz;


            budBongaoBadgeUnlocked =
                QuestManager.Instance
                    .budBongaoBadgeUnlocked;


            budBongaoJournalUnlocked =
                QuestManager.Instance
                    .budBongaoJournalUnlocked;
        }


        // =================================================
        // QUEST DATA
        // =================================================

        data.chapter1Step =
            chapter1Step;


        data.metStudent =
            metStudent;


        data.talkedToFishVendor =
            talkedToFishVendor;


        data.talkedToElder =
            talkedToElder;


        data.completedBudBongaoLesson =
            completedBudBongaoLesson;


        data.passedQuiz =
            passedQuiz;


        data.budBongaoBadgeUnlocked =
            budBongaoBadgeUnlocked;


        data.budBongaoJournalUnlocked =
            budBongaoJournalUnlocked;


        // =================================================
        //
        // SAVE NPC POSITIONS
        //
        // =================================================

        SaveableNPC[] saveableNPCs =
            Object.FindObjectsByType<SaveableNPC>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );


        data.npcStates =
            new List<NPCSaveData>();


        foreach (SaveableNPC npc in saveableNPCs)
        {
            if (string.IsNullOrWhiteSpace(
                    npc.saveId))
            {
                Debug.LogWarning(
                    "SaveableNPC missing Save ID: " +
                    npc.gameObject.name
                );


                continue;
            }


            NPCSaveData npcData =
                npc.CreateSaveData();


            data.npcStates.Add(
                npcData
            );


            Debug.Log(
                "SAVING NPC: " +
                npc.saveId +
                " POSITION: " +
                npc.transform.position
            );
        }


        // =================================================
        // SAVE STUDENT STORY
        // =================================================

        StudentMarketSequence[] sequences =
            Object.FindObjectsByType<StudentMarketSequence>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );


        if (sequences.Length > 0)
        {
            data.studentStoryStage =
                sequences[0]
                    .GetSaveStage();
        }
        else if (oldData != null)
        {
            data.studentStoryStage =
                oldData.studentStoryStage;
        }


        // =================================================
        // SAVE NIDZ SCHOOL DEPARTURE
        // =================================================

        StudentLeaveForSchool[] schoolScripts =
            Object.FindObjectsByType<StudentLeaveForSchool>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );


        if (schoolScripts.Length > 0)
        {
            StudentLeaveForSchool school =
                schoolScripts[0];


            data.nidzDepartureStarted =
                school.DepartureStarted;


            data.nidzDepartureFinished =
                school.DepartureFinished;


            data.nidzSchoolPathIndex =
                school.CurrentPointIndex;
        }
        else if (oldData != null)
        {
            data.nidzDepartureStarted =
                oldData.nidzDepartureStarted;


            data.nidzDepartureFinished =
                oldData.nidzDepartureFinished;


            data.nidzSchoolPathIndex =
                oldData.nidzSchoolPathIndex;
        }


        // =================================================
        // SAVE OLD MAN LIGHTHOUSE GUIDE
        // =================================================

        OldManLeadToLighthouse[] oldManGuides =
            Object.FindObjectsByType<OldManLeadToLighthouse>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );


        if (oldManGuides.Length > 0)
        {
            OldManLeadToLighthouse guide =
                oldManGuides[0];


            data.oldManGuideStarted =
                guide.GuideStarted;


            data.oldManGuideArrived =
                guide.HasArrivedAtLighthouse;


            data.oldManGuidePointIndex =
                guide.CurrentPointIndex;
        }
        else if (oldData != null)
        {
            data.oldManGuideStarted =
                oldData.oldManGuideStarted;


            data.oldManGuideArrived =
                oldData.oldManGuideArrived;


            data.oldManGuidePointIndex =
                oldData.oldManGuidePointIndex;
        }


        // =================================================
        // SAVE INVENTORY
        // =================================================

        if (InventoryManager.Instance != null)
        {
            data.inventoryItems =
                InventoryManager.Instance
                    .GetOwnedItemIds();


            Debug.Log(
                "SAVING INVENTORY: " +
                data.inventoryItems.Count +
                " item(s)."
            );
        }
        else if (oldData != null)
        {
            data.inventoryItems =
                oldData.inventoryItems;
        }


        // =================================================
        // CHAPTER 2 DEBUG
        // =================================================

        Debug.Log(
            "[AUTOSAVE CHAPTER 2] " +
            "Met=" + data.metLepaCarver +
            " | Story=" + data.lepaStoryViewed +
            " | Quiz=" + data.lepaQuizPassed +
            " | History=" + data.viewedLepaHistory +
            " | Brother=" + data.lepaBrotherClueReceived +
            " | Complete=" + data.chapter2Completed
        );


        // =================================================
        // WRITE FILE
        // =================================================

        SaveSystem.SaveGame(
            data
        );
    }


    // =====================================================
    //
    // LOAD GAME
    //
    // =====================================================

    public void LoadGame()
    {
        GameData data =
            SaveSystem.LoadGame();


        // =================================================
        // CHECK NULL FIRST
        // =================================================

        if (data == null)
        {
            Debug.Log(
                "No game data to load."
            );


            return;
        }


        Debug.Log(
            "[LOAD CHAPTER 2] " +
            "Met=" + data.metLepaCarver +
            " | Story=" + data.lepaStoryViewed +
            " | Quiz=" + data.lepaQuizPassed +
            " | History=" + data.viewedLepaHistory +
            " | Brother=" + data.lepaBrotherClueReceived +
            " | Complete=" + data.chapter2Completed
        );


        // =================================================
        // RESTORE PLAYER PROFILE
        //
        // Keep PlayerProfile synchronized with savegame.
        // =================================================

        if (PlayerProfile.Instance != null)
        {
            string loadedName =
                data.playerName;


            int loadedGender =
                data.playerGender;


            // ======================================
            // OLD/BROKEN SAVE PROTECTION
            //
            // Older autosaves may have lost the
            // player's profile.
            //
            // If the persistent PlayerProfile still
            // knows it, preserve that instead.
            // ======================================

            if (string.IsNullOrWhiteSpace(
                    loadedName))
            {
                loadedName =
                    PlayerProfile.Instance
                        .GetPlayerName();


                loadedGender =
                    PlayerProfile.Instance
                        .playerGender;
            }


            loadedGender =
                Mathf.Clamp(
                    loadedGender,
                    0,
                    1
                );


            PlayerProfile.Instance.SetProfile(
                loadedName,
                loadedGender
            );


            Debug.Log(
                "[LOAD PROFILE] Name = " +
                loadedName +
                " | Gender = " +
                loadedGender
            );
        }


        // =================================================
        // JOURNAL
        // =================================================

        hasJournal =
            data.hasJournal;


        FindPlayerIfNeeded();


        // =================================================
        // PLAYER POSITION
        // =================================================

        if (!TransitionData.IsPortalTransition())
        {
            if (player != null)
            {
                player.position =
                    new Vector3(
                        data.playerX,
                        data.playerY,
                        player.position.z
                    );


                Debug.Log(
                    "Loaded saved player position: " +
                    player.position
                );
            }
        }
        else
        {
            Debug.Log(
                "Portal transition detected. " +
                "Skipping saved player position."
            );
        }


        // =================================================
        // PLAYER DATA
        // =================================================

        coins =
            data.coins;


        currentQuestId =
            data.currentQuestId;


        // =================================================
        // STORY
        // =================================================

        hasTalkedToFirstNpc =
            data.hasTalkedToFirstNpc;


        foundBrother =
            data.foundBrother;


        // =================================================
        // QUEST
        // =================================================

        talkedToFishVendor =
            data.talkedToFishVendor;


        talkedToElder =
            data.talkedToElder;


        completedBudBongaoLesson =
            data.completedBudBongaoLesson;


        passedQuiz =
            data.passedQuiz;


        budBongaoBadgeUnlocked =
            data.budBongaoBadgeUnlocked;


        budBongaoJournalUnlocked =
            data.budBongaoJournalUnlocked;


        chapter1Step =
            data.chapter1Step;


        metStudent =
            data.metStudent;


        // =================================================
        // QUEST MANAGER
        // =================================================

        if (QuestManager.Instance != null)
        {
            QuestManager.Instance.chapter1Step =
                chapter1Step;


            QuestManager.Instance.metStudent =
                metStudent;


            QuestManager.Instance.talkedToFishVendor =
                talkedToFishVendor;


            QuestManager.Instance.talkedToElder =
                talkedToElder;


            QuestManager.Instance.completedBudBongaoLesson =
                completedBudBongaoLesson;


            QuestManager.Instance.passedQuiz =
                passedQuiz;


            QuestManager.Instance.budBongaoBadgeUnlocked =
                budBongaoBadgeUnlocked;


            QuestManager.Instance.budBongaoJournalUnlocked =
                budBongaoJournalUnlocked;
        }


        // =================================================
        // RESTORE STUDENT STORY
        // =================================================

        StudentMarketSequence[] sequences =
            Object.FindObjectsByType<StudentMarketSequence>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );


        if (sequences.Length > 0)
        {
            sequences[0]
                .RestoreSaveStage(
                    data.studentStoryStage
                );
        }


        // =================================================
        // RESTORE NIDZ SCHOOL DEPARTURE
        // =================================================

        StudentLeaveForSchool[] schoolScripts =
            Object.FindObjectsByType<StudentLeaveForSchool>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );


        if (schoolScripts.Length > 0)
        {
            schoolScripts[0]
                .RestoreDeparture(
                    data.nidzDepartureStarted,
                    data.nidzDepartureFinished,
                    data.nidzSchoolPathIndex
                );
        }


        // =================================================
        // RESTORE OLD MAN GUIDE
        // =================================================

        OldManLeadToLighthouse[] oldManGuides =
            Object.FindObjectsByType<OldManLeadToLighthouse>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );


        if (oldManGuides.Length > 0)
        {
            oldManGuides[0]
                .RestoreGuideState(
                    data.oldManGuideStarted,
                    data.oldManGuideArrived,
                    data.oldManGuidePointIndex
                );
        }


        // =================================================
        // LOAD NPC POSITIONS LAST
        // =================================================

        SaveableNPC[] saveableNPCs =
            Object.FindObjectsByType<SaveableNPC>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );


        if (data.npcStates != null)
        {
            foreach (SaveableNPC npc in
                     saveableNPCs)
            {
                if (string.IsNullOrWhiteSpace(
                        npc.saveId))
                {
                    continue;
                }


                NPCSaveData savedNPC =
                    data.npcStates.Find(
                        saved =>
                            saved.id ==
                            npc.saveId
                    );


                if (savedNPC == null)
                    continue;


                npc.LoadSaveData(
                    savedNPC
                );


                Debug.Log(
                    "FINAL NPC POSITION LOADED: " +
                    npc.saveId +
                    " = " +
                    npc.transform.position
                );
            }
        }


        // =================================================
        // RESTORE INVENTORY
        // =================================================

        if (InventoryManager.Instance != null)
        {
            InventoryManager.Instance
                .ApplyLoadedItems(
                    data.inventoryItems
                );


            int count =
                data.inventoryItems != null
                    ? data.inventoryItems.Count
                    : 0;


            Debug.Log(
                "INVENTORY RESTORED: " +
                count +
                " item(s)."
            );
        }
        else
        {
            Debug.LogWarning(
                "InventoryManager was not found during LoadGame."
            );
        }


        // =================================================
        // RESTORE JOURNAL
        // =================================================

        JournalRewardManager[] journalManagers =
            Object.FindObjectsByType<JournalRewardManager>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );


        if (journalManagers.Length > 0)
        {
            journalManagers[0]
                .ApplyLoadedJournalState(
                    hasJournal
                );
        }


        Debug.Log(
            "Save data restoration finished."
        );
    }


    // =====================================================
    // SAVE QUEST IMMEDIATELY
    // =====================================================

    public void SaveQuestProgress()
    {
        if (QuestManager.Instance != null)
        {
            chapter1Step =
                QuestManager.Instance.chapter1Step;


            metStudent =
                QuestManager.Instance.metStudent;


            talkedToFishVendor =
                QuestManager.Instance.talkedToFishVendor;


            talkedToElder =
                QuestManager.Instance.talkedToElder;


            completedBudBongaoLesson =
                QuestManager.Instance
                    .completedBudBongaoLesson;


            passedQuiz =
                QuestManager.Instance
                    .passedQuiz;


            budBongaoBadgeUnlocked =
                QuestManager.Instance
                    .budBongaoBadgeUnlocked;


            budBongaoJournalUnlocked =
                QuestManager.Instance
                    .budBongaoJournalUnlocked;
        }


        SaveGame();
    }


    // =====================================================
    // APP PAUSE
    // =====================================================

    void OnApplicationPause(
        bool pause)
    {
        if (pause)
        {
            SaveGame();
        }
    }


    // =====================================================
    // GAME CLOSE
    // =====================================================

    void OnApplicationQuit()
    {
        SaveGame();
    }
}