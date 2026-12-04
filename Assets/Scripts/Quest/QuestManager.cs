using UnityEngine;

public class QuestManager : MonoBehaviour
{
    public static QuestManager Instance;


    // =====================================================
    // CHAPTER 1 MAIN PROGRESS
    // =====================================================

    [Header("Chapter 1 Progress")]

    public int chapter1Step = 0;


    // =====================================================
    // CURRENT CHAPTER 1 JOURNAL MILESTONES
    // =====================================================

    [Header("Chapter 1 - Parola Progress")]

    public bool metStudent;

    public bool talkedToFishVendor;

    public bool visitedParolaOldMan;

    public bool passedLighthouseHistoryQuiz;

    public bool viewedParolaHistory;


    // =====================================================
    // LEGACY VALUES
    //
    // KEEP THESE FOR NOW because AutoSaveManager
    // and older scripts may still reference them.
    //
    // We can remove them later after everything
    // has been migrated to the Parola system.
    // =====================================================

    [Header("Legacy Progress - Keep For Compatibility")]

    public bool talkedToElder;

    public bool completedBudBongaoLesson;

    public bool passedQuiz;

    public bool budBongaoBadgeUnlocked;

    public bool budBongaoJournalUnlocked;


    // =====================================================
    // AWAKE
    // =====================================================

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }


    // =====================================================
    //
    // NPC INTERACTION RULES
    //
    // =====================================================

    public bool CanTalkToNPC(string npcId)
    {
        // ==========================================
        // STUDENT
        // ==========================================

        if (npcId == "Student")
        {
            return !metStudent;
        }


        // ==========================================
        // FISH VENDOR
        // ==========================================

        if (npcId == "FishVendor")
        {
            return metStudent &&
                   !talkedToFishVendor;
        }


        // ==========================================
        // PAROLA OLD MAN
        //
        // Support different IDs in case your asset
        // currently uses ParolaOldMan.
        // ==========================================

        if (npcId == "ParolaOldMan" ||
            npcId == "OldMan" ||
            npcId == "LocalElder")
        {
            return talkedToFishVendor &&
                   !visitedParolaOldMan;
        }


        // Other NPCs are not controlled
        // by this simple Chapter 1 gate.
        return true;
    }


    // =====================================================
    // BLOCKED MESSAGE
    // =====================================================

    public string GetBlockedMessage(string npcId)
    {
        // ==========================================
        // STUDENT
        // ==========================================

        if (npcId == "Student")
        {
            if (metStudent)
            {
                return
                    "You already talked to Nidz.";
            }

            return
                "Follow the quest first.";
        }


        // ==========================================
        // FISH VENDOR
        // ==========================================

        if (npcId == "FishVendor")
        {
            if (!metStudent)
            {
                return
                    "You should talk to the Student first.";
            }


            if (talkedToFishVendor)
            {
                return
                    "You already got the Fish Vendor's clue.";
            }


            return
                "Follow the quest first.";
        }


        // ==========================================
        // OLD MAN
        // ==========================================

        if (npcId == "ParolaOldMan" ||
            npcId == "OldMan" ||
            npcId == "LocalElder")
        {
            if (!talkedToFishVendor)
            {
                return
                    "You need to follow the clues first.";
            }


            if (visitedParolaOldMan)
            {
                return
                    "You already met the Old Man at Parola.";
            }


            return
                "Follow the quest first.";
        }


        return
            "Follow the quest first.";
    }


    // =====================================================
    //
    // COMPLETE NPC STEP
    //
    // =====================================================

    public void CompleteNPCStep(string npcId)
    {
        bool progressed = false;


        // ==========================================
        // STUDENT
        // ==========================================

        if (npcId == "Student" &&
            !metStudent)
        {
            metStudent = true;


            if (chapter1Step < 1)
            {
                chapter1Step = 1;
            }


            progressed = true;


            Debug.Log(
                "JOURNAL COMPLETE: Meet the Student"
            );
        }


        // ==========================================
        // FISH VENDOR
        // ==========================================

        else if (npcId == "FishVendor" &&
                 !talkedToFishVendor)
        {
            talkedToFishVendor = true;


            if (chapter1Step < 2)
            {
                chapter1Step = 2;
            }


            progressed = true;


            Debug.Log(
                "JOURNAL COMPLETE: Talk to the Fish Vendor"
            );
        }


        // ==========================================
        // PAROLA OLD MAN
        // ==========================================

        else if (
            (npcId == "ParolaOldMan" ||
             npcId == "OldMan" ||
             npcId == "LocalElder") &&
            !visitedParolaOldMan)
        {
            MarkParolaOldManVisited();

            return;
        }


        // ==========================================
        // SAVE
        // ==========================================

        if (progressed &&
            AutoSaveManager.Instance != null)
        {
            AutoSaveManager.Instance
                .SaveQuestProgress();
        }
    }


    // =====================================================
    //
    // OLD MAN VISITED
    //
    // =====================================================

    public void MarkParolaOldManVisited()
    {
        if (visitedParolaOldMan)
            return;


        visitedParolaOldMan = true;


        if (chapter1Step < 3)
        {
            chapter1Step = 3;
        }


        // ==========================================
        // LEGACY MIRROR
        //
        // Keeps older save code working while
        // we migrate away from talkedToElder.
        // ==========================================

        talkedToElder = true;


        Debug.Log(
            "JOURNAL COMPLETE: Visit the Old Man"
        );


        SaveProgress();
    }


    // =====================================================
    //
    // LIGHTHOUSE QUIZ COMPLETE
    //
    // =====================================================

    public void CompleteLighthouseHistoryQuiz()
    {
        if (passedLighthouseHistoryQuiz)
            return;


        passedLighthouseHistoryQuiz = true;


        if (chapter1Step < 4)
        {
            chapter1Step = 4;
        }


        // ==========================================
        // LEGACY MIRROR
        // ==========================================

        passedQuiz = true;


        Debug.Log(
            "JOURNAL COMPLETE: Pass the Lighthouse History Quiz"
        );


        SaveProgress();
    }


    // =====================================================
    //
    // VIEW PAROLA HISTORY
    //
    // =====================================================

    public void MarkParolaHistoryViewed()
    {
        if (viewedParolaHistory)
            return;


        viewedParolaHistory = true;


        Debug.Log(
            "JOURNAL COMPLETE: View Parola History"
        );


        Debug.Log(
            "CHAPTER 1 JOURNAL: 100%"
        );


        SaveProgress();
    }


    // =====================================================
    //
    // LEGACY COMPLETE QUIZ
    //
    // Keep this because an older script may still call
    // QuestManager.CompleteQuiz().
    //
    // =====================================================

    public void CompleteQuiz()
    {
        CompleteLighthouseHistoryQuiz();
    }


    // =====================================================
    //
    // CHAPTER 1 PROGRESS
    //
    // =====================================================

    public float GetChapter1Progress()
    {
        int completed = 0;


        if (metStudent)
            completed++;


        if (talkedToFishVendor)
            completed++;


        if (visitedParolaOldMan)
            completed++;


        if (passedLighthouseHistoryQuiz)
            completed++;


        if (viewedParolaHistory)
            completed++;


        return completed / 5f;
    }


    // =====================================================
    // PERCENTAGE
    // =====================================================

    public int GetChapter1ProgressPercent()
    {
        return Mathf.RoundToInt(
            GetChapter1Progress() *
            100f
        );
    }


    // =====================================================
    // SAVE
    // =====================================================

    void SaveProgress()
    {
        if (AutoSaveManager.Instance != null)
        {
            AutoSaveManager.Instance
                .SaveQuestProgress();
        }
    }
}