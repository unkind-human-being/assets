using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Chapter2JournalUI : MonoBehaviour
{
    // =====================================================
    // STARS
    // =====================================================

    [Header("Chapter 2 Stars")]

    public Image meetLepaCarverStar;

    public Image lepaStoryStar;

    public Image lepaQuizStar;

    public Image historyStar;


    // =====================================================
    // VIEW HISTORY
    // =====================================================

    [Header("View History")]

    public GameObject viewHistoryButton;

    public GameObject historyPanel;


    // =====================================================
    // PROGRESS
    // =====================================================

    [Header("Progress")]

    public TMP_Text progressText;


    // =====================================================
    // COLORS
    // =====================================================

    [Header("Star Colors")]

    public Color notAchievedColor =
        new Color32(
            167,
            162,
            162,
            255
        );


    public Color achievedColor =
        new Color32(
            255,
            215,
            0,
            255
        );


    // =====================================================
    // START
    // =====================================================

    void Start()
    {
        RefreshJournal();
    }


    // =====================================================
    // ENABLE
    // =====================================================

    void OnEnable()
    {
        RefreshJournal();
    }


    // =====================================================
    // REFRESH
    // =====================================================

    public void RefreshJournal()
    {
        GameData data =
            SaveSystem.LoadGame();


        if (data == null)
            return;


        bool met =
            data.metLepaCarver;


        bool story =
            data.lepaStoryViewed;


        bool quiz =
            data.lepaQuizPassed;


        bool history =
            data.viewedLepaHistory;


        // ==========================================
        // FIRST 3 STARS
        // ==========================================

        SetStar(
            meetLepaCarverStar,
            met
        );


        SetStar(
            lepaStoryStar,
            story
        );


        SetStar(
            lepaQuizStar,
            quiz
        );


        // ==========================================
        // HISTORY UNLOCK
        //
        // Hidden completely until quiz passed.
        // ==========================================

        if (viewHistoryButton != null)
        {
            viewHistoryButton
                .SetActive(
                    quiz
                );
        }


        if (historyStar != null)
        {
            historyStar
                .gameObject
                .SetActive(
                    quiz
                );


            if (quiz)
            {
                SetStar(
                    historyStar,
                    history
                );
            }
        }


        // ==========================================
        // PROGRESS
        //
        // 0 / 25 / 50 / 75 / 100
        // ==========================================

        int completed =
            0;


        if (met)
            completed++;


        if (story)
            completed++;


        if (quiz)
            completed++;


        if (history)
            completed++;


        int percentage =
            completed * 25;


        if (progressText != null)
        {
            progressText.text =
                percentage +
                "%";
        }
    }


    // =====================================================
    // OPEN HISTORY
    // =====================================================

    public void OpenHistory()
    {
        GameData data =
            SaveSystem.LoadGame();


        if (data == null)
            return;


        // History only unlocks after quiz.
        if (!data.lepaQuizPassed)
            return;


        if (historyPanel != null)
        {
            historyPanel.SetActive(
                true
            );
        }


        // ==========================================
        // FIRST VIEW = FINAL STAR
        // ==========================================

        if (!data.viewedLepaHistory)
        {
            data.viewedLepaHistory =
                true;


            SaveSystem.SaveGame(
                data
            );


            Debug.Log(
                "CHAPTER 2: Lepa History viewed."
            );
        }


        RefreshJournal();
    }


    // =====================================================
    // CLOSE HISTORY
    // =====================================================

    public void CloseHistory()
    {
        if (historyPanel != null)
        {
            historyPanel.SetActive(
                false
            );
        }
    }


    // =====================================================
    // STAR
    // =====================================================

    void SetStar(
        Image star,
        bool achieved)
    {
        if (star == null)
            return;


        star.enabled =
            true;


        star.color =
            achieved
                ? achievedColor
                : notAchievedColor;
    }
}