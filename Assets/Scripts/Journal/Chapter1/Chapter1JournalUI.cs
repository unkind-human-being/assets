using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Serialization;

public class Chapter1JournalUI : MonoBehaviour
{
    // =====================================================
    // STAR IMAGES
    // =====================================================

    [Header("Star Images")]

    public Image studentStar;

    public Image fishVendorStar;


    [FormerlySerializedAs("elderStar")]
    public Image oldManStar;


    [FormerlySerializedAs("quizStar")]
    public Image lighthouseQuizStar;


    [FormerlySerializedAs("badgeStar")]
    public Image historyStar;


    // =====================================================
    // VIEW HISTORY UNLOCK
    // =====================================================

    [Header("View History Unlock")]

    [Tooltip(
        "Assign the ViewHistoryButton GameObject."
    )]
    public GameObject viewHistoryButtonObject;


    [Tooltip(
        "Optional: assign the HistoryStar GameObject. " +
        "If empty, historyStar.gameObject will be used."
    )]
    public GameObject historyStarObject;


    // =====================================================
    // PROGRESS
    // =====================================================

    [Header("Progress Text")]
    public TMP_Text progressText;


    // =====================================================
    // COLORS
    // =====================================================

    private readonly Color notAchievedColor =
        new Color32(
            167,
            162,
            162,
            255
        );


    private readonly Color achievedColor =
        new Color32(
            255,
            215,
            0,
            255
        );


    // =====================================================
    // ENABLE
    // =====================================================

    void OnEnable()
    {
        UpdateJournalUI();
    }


    // =====================================================
    // UPDATE
    // =====================================================

    void Update()
    {
        UpdateJournalUI();
    }


    // =====================================================
    // UPDATE JOURNAL
    // =====================================================

    public void UpdateJournalUI()
    {
        if (QuestManager.Instance == null)
            return;


        // ==========================================
        // CURRENT PROGRESS
        // ==========================================

        bool studentDone =
            QuestManager.Instance.metStudent;


        bool fishVendorDone =
            QuestManager.Instance.talkedToFishVendor;


        bool oldManDone =
            QuestManager.Instance.visitedParolaOldMan;


        bool quizDone =
            QuestManager.Instance
                .passedLighthouseHistoryQuiz;


        bool historyDone =
            QuestManager.Instance
                .viewedParolaHistory;


        // ==========================================
        // NORMAL STARS
        // ==========================================

        SetStar(
            studentStar,
            studentDone
        );


        SetStar(
            fishVendorStar,
            fishVendorDone
        );


        SetStar(
            oldManStar,
            oldManDone
        );


        SetStar(
            lighthouseQuizStar,
            quizDone
        );


        // ==========================================
        // VIEW HISTORY LOCK
        //
        // Completely hidden until the quiz
        // has been completed.
        // ==========================================

        if (viewHistoryButtonObject != null)
        {
            viewHistoryButtonObject.SetActive(
                quizDone
            );
        }


        GameObject starObject =
            historyStarObject;


        if (starObject == null &&
            historyStar != null)
        {
            starObject =
                historyStar.gameObject;
        }


        if (starObject != null)
        {
            starObject.SetActive(
                quizDone
            );
        }


        // Only update History star color
        // after it has been unlocked.
        if (quizDone)
        {
            SetStar(
                historyStar,
                historyDone
            );
        }


        // ==========================================
        // PROGRESS
        // ==========================================

        int completed = 0;


        if (studentDone)
            completed++;


        if (fishVendorDone)
            completed++;


        if (oldManDone)
            completed++;


        if (quizDone)
            completed++;


        if (historyDone)
            completed++;


        int percent =
            Mathf.RoundToInt(
                (completed / 5f) *
                100f
            );


        if (progressText != null)
        {
            progressText.text =
                percent + "%";
        }
    }


    // =====================================================
    // SET STAR COLOR
    // =====================================================

    void SetStar(
        Image star,
        bool achieved)
    {
        if (star == null)
            return;


        star.enabled = true;


        star.color =
            achieved
                ? achievedColor
                : notAchievedColor;
    }
}