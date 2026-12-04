using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Chapter4JournalUI : MonoBehaviour
{
    [Header("Chapter 4 Stars")]

    public Image meetStar;

    public Image storyStar;

    public Image quizStar;

    public Image playStar;

    public Image historyStar;


    [Header("History")]

    public GameObject viewHistoryButton;


    [Header("Progress")]

    public TMP_Text progressText;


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


    void Start()
    {
        RefreshJournal();
    }


    void OnEnable()
    {
        RefreshJournal();
    }


    public void RefreshJournal()
    {
        GameData data =
            SaveSystem.LoadGame();


        if (data == null)
            return;


        bool met =
            data.metGabbangGuide;


        bool story =
            data.gabbangStoryViewed;


        bool quiz =
            data.gabbangQuizPassed;


        bool play =
            data.gabbangFreePlayDone;


        bool history =
            data.viewedGabbangHistory;


        SetStar(
            meetStar,
            met
        );


        SetStar(
            storyStar,
            story
        );


        SetStar(
            quizStar,
            quiz
        );


        SetStar(
            playStar,
            play
        );


        // History appears after playing Gabbang.
        if (viewHistoryButton != null)
        {
            viewHistoryButton.SetActive(
                play
            );
        }


        if (historyStar != null)
        {
            historyStar.gameObject
                .SetActive(
                    play
                );


            if (play)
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


        if (play)
            completed++;


        if (history)
            completed++;


        if (progressText != null)
        {
            progressText.text =
                (completed * 20) +
                "%";
        }
    }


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