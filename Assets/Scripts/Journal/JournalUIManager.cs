using TMPro;
using UnityEngine;

public class JournalUIManager : MonoBehaviour
{
    // =====================================================
    // JOURNAL ROOT
    // =====================================================

    [Header("Journal Root")]

    [Tooltip(
        "Optional. Assign UI > Journal > JournalButton. " +
        "If empty, the script will find JournalButton automatically."
    )]
    public Transform journalButtonRoot;


    // =====================================================
    // MAIN JOURNAL PAGES
    // =====================================================

    [Header("Journal Main Pages")]

    public GameObject journalOverview;

    public GameObject chapterOverviewContainer;

    public GameObject historyContainer;


    // =====================================================
    // CHAPTER OVERVIEW PAGES
    // =====================================================

    [Header("Chapter Overview Pages")]

    public GameObject chapter1Overview;

    public GameObject chapter2Overview;

    public GameObject chapter3Overview;

    public GameObject chapter4Overview;

    public GameObject chapter5Overview;


    // =====================================================
    // CHAPTER JOURNAL COMPONENTS
    // =====================================================

    [Header("Chapter Journal Components")]

    public Chapter1JournalUI chapter1JournalUI;

    public Chapter2JournalUI chapter2JournalUI;

    public Chapter3JournalUI chapter3JournalUI;

    public Chapter4JournalUI chapter4JournalUI;

    public Chapter5JournalUI chapter5JournalUI;


    // =====================================================
    // MAIN JOURNAL PROGRESS
    // =====================================================

    [Header("Main Journal Progress")]

    public TMP_Text chapter1ProgressText;

    public TMP_Text chapter2ProgressText;

    public TMP_Text chapter3ProgressText;

    public TMP_Text chapter4ProgressText;

    public TMP_Text chapter5ProgressText;


    // =====================================================
    // AWAKE
    // =====================================================

    void Awake()
    {
        ResolveLocalJournalReferences();
    }


    // =====================================================
    // START
    // =====================================================

    void Start()
    {
        ResolveLocalJournalReferences();


        // Journal starts completely closed.
        HideAllJournalPages();


        RefreshJournalOverview();


        PauseController.SetPause(false);


        Debug.Log(
            "[JOURNAL] Manager ready for scene: " +
            gameObject.scene.name
        );
    }


    // =====================================================
    // AUTO FIND LOCAL SCENE OBJECTS
    // =====================================================

    void ResolveLocalJournalReferences()
    {
        // ==========================================
        // FIND JOURNAL BUTTON ROOT
        // ==========================================

        if (journalButtonRoot == null)
        {
            GameObject root =
                GameObject.Find("JournalButton");


            if (root != null)
            {
                journalButtonRoot =
                    root.transform;
            }
        }


        if (journalButtonRoot == null)
        {
            Debug.LogWarning(
                "[JOURNAL] Could not find JournalButton."
            );

            return;
        }


        // ==========================================
        // MAIN OVERVIEW
        // ==========================================

        Transform foundJournalOverview =
            journalButtonRoot.Find(
                "JournalOverView"
            );


        // Also support alternate spelling.
        if (foundJournalOverview == null)
        {
            foundJournalOverview =
                journalButtonRoot.Find(
                    "JournalOverview"
                );
        }


        if (foundJournalOverview != null)
        {
            journalOverview =
                foundJournalOverview.gameObject;
        }


        // ==========================================
        // CHAPTER OVERVIEW CONTAINER
        // ==========================================

        Transform foundChapterOverview =
            journalButtonRoot.Find(
                "ChapterOverview"
            );


        if (foundChapterOverview != null)
        {
            chapterOverviewContainer =
                foundChapterOverview.gameObject;
        }


        // ==========================================
        // HISTORY CONTAINER
        // ==========================================

        Transform foundHistory =
            journalButtonRoot.Find(
                "History"
            );


        if (foundHistory != null)
        {
            historyContainer =
                foundHistory.gameObject;
        }


        // ==========================================
        // FIND CHAPTER PAGES
        // ==========================================

        if (foundChapterOverview != null)
        {
            Transform chapter;


            // CHAPTER 1
            chapter =
                foundChapterOverview.Find(
                    "Chapter1Overview"
                );

            if (chapter != null)
            {
                chapter1Overview =
                    chapter.gameObject;
            }


            // CHAPTER 2
            chapter =
                foundChapterOverview.Find(
                    "Chapter2Overview"
                );

            if (chapter != null)
            {
                chapter2Overview =
                    chapter.gameObject;
            }


            // CHAPTER 3
            chapter =
                foundChapterOverview.Find(
                    "Chapter3Overview"
                );

            if (chapter != null)
            {
                chapter3Overview =
                    chapter.gameObject;
            }


            // CHAPTER 4
            chapter =
                foundChapterOverview.Find(
                    "Chapter4Overview"
                );

            if (chapter != null)
            {
                chapter4Overview =
                    chapter.gameObject;
            }


            // CHAPTER 5
            chapter =
                foundChapterOverview.Find(
                    "Chapter5Overview"
                );

            if (chapter != null)
            {
                chapter5Overview =
                    chapter.gameObject;
            }
        }


        // ==========================================
        // FIND CHAPTER JOURNAL COMPONENTS
        // ==========================================

        if (chapter1Overview != null)
        {
            chapter1JournalUI =
                chapter1Overview
                    .GetComponent<Chapter1JournalUI>();
        }


        if (chapter2Overview != null)
        {
            chapter2JournalUI =
                chapter2Overview
                    .GetComponent<Chapter2JournalUI>();
        }


        if (chapter3Overview != null)
        {
            chapter3JournalUI =
                chapter3Overview
                    .GetComponent<Chapter3JournalUI>();
        }


        if (chapter4Overview != null)
        {
            chapter4JournalUI =
                chapter4Overview
                    .GetComponent<Chapter4JournalUI>();
        }


        if (chapter5Overview != null)
        {
            chapter5JournalUI =
                chapter5Overview
                    .GetComponent<Chapter5JournalUI>();
        }


        Debug.Log(
            "[JOURNAL REFERENCES] " +
            "Main=" +
            (journalOverview != null) +
            " | Chapters=" +
            (chapterOverviewContainer != null) +
            " | History=" +
            (historyContainer != null) +
            " | Chapter5=" +
            (chapter5JournalUI != null)
        );
    }


    // =====================================================
    // TOGGLE JOURNAL
    // =====================================================

    public void ToggleJournal()
    {
        ResolveLocalJournalReferences();


        Debug.Log(
            "[JOURNAL] Button clicked."
        );


        bool journalIsOpen =
            IsJournalOpen();


        // ==========================================
        // CLOSE JOURNAL
        // ==========================================

        if (journalIsOpen)
        {
            CloseJournal();

            return;
        }


        // ==========================================
        // OPEN MAIN JOURNAL
        // ==========================================

        OpenJournalOverview();
    }


    // =====================================================
    // OPEN MAIN JOURNAL
    // =====================================================

    public void OpenJournalOverview()
    {
        ResolveLocalJournalReferences();


        // Hide everything first.
        HideAllJournalPages();


        // Refresh all percentages.
        RefreshJournalOverview();


        // ==========================================
        // SHOW MAIN JOURNAL PAGE
        // ==========================================

        if (journalOverview != null)
        {
            ActivateParents(
                journalOverview.transform
            );


            journalOverview.SetActive(true);


            journalOverview.transform
                .SetAsLastSibling();


            journalOverview.transform.localScale =
                Vector3.one;
        }
        else
        {
            Debug.LogError(
                "[JOURNAL] JournalOverView could not be found!"
            );

            return;
        }


        // ==========================================
        // KEEP OTHER CONTAINERS CLOSED
        // ==========================================

        if (chapterOverviewContainer != null)
        {
            chapterOverviewContainer
                .SetActive(false);
        }


        if (historyContainer != null)
        {
            historyContainer
                .SetActive(false);
        }


        Canvas.ForceUpdateCanvases();


        PauseController.SetPause(true);


        Debug.Log(
            "[JOURNAL OPEN] " +
            "JournalOverview=" +
            journalOverview.activeSelf +
            " | ChapterOverview=" +
            (
                chapterOverviewContainer != null &&
                chapterOverviewContainer.activeSelf
            )
        );
    }


    // =====================================================
    // CHAPTER 1
    // =====================================================

    public void OpenChapter1()
    {
        OpenChapterPage(
            chapter1Overview
        );


        if (chapter1JournalUI != null)
        {
            chapter1JournalUI
                .UpdateJournalUI();
        }


        Debug.Log(
            "[JOURNAL] Chapter 1 opened."
        );
    }


    // =====================================================
    // CHAPTER 2
    // =====================================================

    public void OpenChapter2()
    {
        OpenChapterPage(
            chapter2Overview
        );


        if (chapter2JournalUI != null)
        {
            chapter2JournalUI
                .RefreshJournal();
        }


        Debug.Log(
            "[JOURNAL] Chapter 2 opened."
        );
    }


    // =====================================================
    // CHAPTER 3
    // =====================================================

    public void OpenChapter3()
    {
        OpenChapterPage(
            chapter3Overview
        );


        if (chapter3JournalUI != null)
        {
            chapter3JournalUI
                .RefreshJournal();
        }


        Debug.Log(
            "[JOURNAL] Chapter 3 opened."
        );
    }


    // =====================================================
    // CHAPTER 4
    // =====================================================

    public void OpenChapter4()
    {
        OpenChapterPage(
            chapter4Overview
        );


        if (chapter4JournalUI != null)
        {
            chapter4JournalUI
                .RefreshJournal();
        }


        Debug.Log(
            "[JOURNAL] Chapter 4 opened."
        );
    }


    // =====================================================
    // CHAPTER 5
    // =====================================================

    public void OpenChapter5()
    {
        OpenChapterPage(
            chapter5Overview
        );


        if (chapter5JournalUI != null)
        {
            chapter5JournalUI
                .RefreshJournal();
        }


        Debug.Log(
            "[JOURNAL] Chapter 5 opened."
        );
    }


    // =====================================================
    // GENERIC OPEN CHAPTER
    // =====================================================

    void OpenChapterPage(
        GameObject page)
    {
        ResolveLocalJournalReferences();


        // ==========================================
        // MAIN JOURNAL OFF
        // ==========================================

        if (journalOverview != null)
        {
            journalOverview.SetActive(false);
        }


        // ==========================================
        // HISTORY OFF
        // ==========================================

        if (historyContainer != null)
        {
            historyContainer.SetActive(false);
        }


        // ==========================================
        // CHAPTER CONTAINER ON
        // ==========================================

        if (chapterOverviewContainer != null)
        {
            ActivateParents(
                chapterOverviewContainer.transform
            );


            chapterOverviewContainer
                .SetActive(true);
        }


        // ==========================================
        // HIDE ALL CHAPTERS
        // ==========================================

        HideAllChapterPages();


        // ==========================================
        // SHOW SELECTED CHAPTER
        // ==========================================

        if (page != null)
        {
            page.SetActive(true);


            page.transform
                .SetAsLastSibling();


            page.transform.localScale =
                Vector3.one;
        }


        Canvas.ForceUpdateCanvases();


        PauseController.SetPause(true);
    }


    // =====================================================
    // BACK TO MAIN JOURNAL
    // =====================================================

    public void BackToJournalOverview()
    {
        OpenJournalOverview();


        Debug.Log(
            "[JOURNAL] Returned to main journal."
        );
    }


    // =====================================================
    // CLOSE JOURNAL
    // =====================================================

    public void CloseJournal()
    {
        HideAllJournalPages();


        PauseController.SetPause(false);


        Debug.Log(
            "[JOURNAL] Closed."
        );
    }


    // =====================================================
    // REFRESH MAIN JOURNAL
    // =====================================================

    public void RefreshJournalOverview()
    {
        // ==========================================
        // CHAPTER 1
        // ==========================================

        if (chapter1JournalUI != null)
        {
            chapter1JournalUI
                .UpdateJournalUI();


            if (chapter1ProgressText != null &&
                chapter1JournalUI.progressText != null)
            {
                chapter1ProgressText.text =
                    chapter1JournalUI
                        .progressText
                        .text;
            }
        }


        // ==========================================
        // CHAPTER 2
        // ==========================================

        if (chapter2JournalUI != null)
        {
            chapter2JournalUI
                .RefreshJournal();


            if (chapter2ProgressText != null &&
                chapter2JournalUI.progressText != null)
            {
                chapter2ProgressText.text =
                    chapter2JournalUI
                        .progressText
                        .text;
            }
        }


        // ==========================================
        // CHAPTER 3
        // ==========================================

        if (chapter3JournalUI != null)
        {
            chapter3JournalUI
                .RefreshJournal();


            if (chapter3ProgressText != null &&
                chapter3JournalUI.progressText != null)
            {
                chapter3ProgressText.text =
                    chapter3JournalUI
                        .progressText
                        .text;
            }
        }


        // ==========================================
        // CHAPTER 4
        // ==========================================

        if (chapter4JournalUI != null)
        {
            chapter4JournalUI
                .RefreshJournal();


            if (chapter4ProgressText != null &&
                chapter4JournalUI.progressText != null)
            {
                chapter4ProgressText.text =
                    chapter4JournalUI
                        .progressText
                        .text;
            }
        }


        // ==========================================
        // CHAPTER 5
        // ==========================================

        if (chapter5JournalUI != null)
        {
            chapter5JournalUI
                .RefreshJournal();


            if (chapter5ProgressText != null &&
                chapter5JournalUI.progressText != null)
            {
                chapter5ProgressText.text =
                    chapter5JournalUI
                        .progressText
                        .text;
            }
        }
        else
        {
            if (chapter5ProgressText != null)
            {
                chapter5ProgressText.text =
                    "0%";
            }
        }


        Debug.Log(
            "[JOURNAL] Main overview progress refreshed."
        );
    }


    // =====================================================
    // HIDE EVERYTHING
    // =====================================================

    void HideAllJournalPages()
    {
        if (journalOverview != null)
        {
            journalOverview.SetActive(false);
        }


        if (chapterOverviewContainer != null)
        {
            chapterOverviewContainer.SetActive(false);
        }


        if (historyContainer != null)
        {
            historyContainer.SetActive(false);
        }


        HideAllChapterPages();
    }


    // =====================================================
    // HIDE ALL CHAPTER CHILDREN
    // =====================================================

    void HideAllChapterPages()
    {
        if (chapter1Overview != null)
        {
            chapter1Overview.SetActive(false);
        }


        if (chapter2Overview != null)
        {
            chapter2Overview.SetActive(false);
        }


        if (chapter3Overview != null)
        {
            chapter3Overview.SetActive(false);
        }


        if (chapter4Overview != null)
        {
            chapter4Overview.SetActive(false);
        }


        if (chapter5Overview != null)
        {
            chapter5Overview.SetActive(false);
        }
    }


    // =====================================================
    // CHECK IF JOURNAL IS OPEN
    // =====================================================

    bool IsJournalOpen()
    {
        if (journalOverview != null &&
            journalOverview.activeInHierarchy)
        {
            return true;
        }


        if (chapterOverviewContainer != null &&
            chapterOverviewContainer.activeInHierarchy)
        {
            return true;
        }


        if (historyContainer != null &&
            historyContainer.activeInHierarchy)
        {
            return true;
        }


        return false;
    }


    // =====================================================
    // ACTIVATE PARENTS
    // =====================================================

    void ActivateParents(
        Transform target)
    {
        if (target == null)
        {
            return;
        }


        Transform current =
            target.parent;


        while (current != null)
        {
            current.gameObject
                .SetActive(true);


            Canvas canvas =
                current.GetComponent<Canvas>();


            if (canvas != null)
            {
                break;
            }


            current =
                current.parent;
        }
    }
}