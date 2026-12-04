using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Chapter3JournalUI : MonoBehaviour
{
    // =====================================================
    // STARS
    // =====================================================

    [Header("Chapter 3 Stars")]

    public Image meetFilemonStar;

    public Image kutaStoryStar;

    public Image kutaQuizStar;

    public Image historyStar;


    // =====================================================
    // HISTORY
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

    [Header("Colors")]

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
            data.metFilemon;


        bool story =
            data.kutaStoryViewed;


        bool quiz =
            data.kutaQuizPassed;


        bool history =
            data.viewedKutaHistory;


        SetStar(
            meetFilemonStar,
            met
        );


        SetStar(
            kutaStoryStar,
            story
        );


        SetStar(
            kutaQuizStar,
            quiz
        );


        // ==========================================
        // HISTORY APPEARS AFTER QUIZ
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


        if (progressText != null)
        {
            progressText.text =
                (completed * 25) +
                "%";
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