using System;
using System.Collections.Generic;

[Serializable]
public class NPCSaveData
{
    public string id;

    public float x;
    public float y;
    public float z;

    public bool active;
}


[Serializable]
public class GameData
{
    // =====================================================
    // PLAYER
    // =====================================================

    public float playerX;
    public float playerY;

    public string currentScene;

    public int coins;
    public int currentQuestId;


    // =====================================================
    // PLAYER PROFILE
    //
    // playerGender:
    // 0 = Male
    // 1 = Female
    // =====================================================

    public string playerName = "";

    public int playerGender = 0;


    // =====================================================
    // QUEST / STORY
    // =====================================================

    public int chapter1Step;

    public bool hasTalkedToFirstNpc;
    public bool foundBrother;

    public bool metStudent;
    public bool talkedToFishVendor;
    public bool talkedToElder;

    public bool completedBudBongaoLesson;
    public bool passedQuiz;

    public bool budBongaoBadgeUnlocked;
    public bool budBongaoJournalUnlocked;


    // =====================================================
    // INVENTORY
    // =====================================================

    public List<string> inventoryItems =
        new List<string>();


    // =====================================================
    // NPC POSITIONS
    // =====================================================

    public List<NPCSaveData> npcStates =
        new List<NPCSaveData>();


    // =====================================================
    // NIDZ STORY
    // =====================================================

    public int studentStoryStage;


    // =====================================================
    // NIDZ SCHOOL DEPARTURE
    // =====================================================

    public bool nidzDepartureStarted;
    public bool nidzDepartureFinished;

    public int nidzSchoolPathIndex;


    // =====================================================
    // OLD MAN LIGHTHOUSE GUIDE
    // =====================================================

    public bool oldManGuideStarted;
    public bool oldManGuideArrived;

    public int oldManGuidePointIndex;


    // =====================================================
    // STORY CHECKPOINT
    // =====================================================

    public int storyCheckpoint;


    // =====================================================
    // GUIDE PATH PROGRESS
    // =====================================================

    public int masjidGuidePoint;
    public int parolaGuidePoint;
    public int schoolGuidePoint;


    // =====================================================
    // JOURNAL
    // =====================================================

    public bool hasJournal;

    // ==========================================
    // CHAPTER 2 - LEPA CARVING
    // ==========================================

    public bool metLepaCarver;
    public bool lepaStoryViewed;
    public bool lepaQuizPassed;
    public bool lepaBrotherClueReceived;
    public bool chapter2Completed;
    public bool viewedLepaHistory;

    // ==========================================
    // CHAPTER 3 - KUTA KASTILA
    // ==========================================

    public bool metFilemon;
    public bool kutaStoryViewed;
    public bool kutaQuizPassed;
    public bool viewedKutaHistory;
    public bool kutaBrotherClueReceived;
    public bool chapter3Completed;

    // ==========================================
    // CHAPTER 4 - GABBANG
    // ==========================================

    public bool metGabbangGuide;
    public bool gabbangStoryViewed;
    public bool gabbangQuizPassed;
    public bool gabbangFreePlayDone;
    public bool viewedGabbangHistory;
    public bool gabbangBrotherClueReceived;
    public bool chapter4Completed;


    // ==========================================
    // CHAPTER 5 - WEAVING
    // ==========================================
    public bool metWeaver;
    public bool weavingStoryViewed;
    public bool weavingQuizPassed;
    public bool viewedWeavingHistory;
    public bool weavingBrotherClueReceived;
    public bool chapter5Completed;


}


