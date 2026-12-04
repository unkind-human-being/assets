using TMPro;
using UnityEngine;

public class Chapter2HistoryUI : MonoBehaviour
{
    // =====================================================
    // JOURNAL REFERENCES
    // =====================================================

    [Header("Journal Pages")]

    [Tooltip("Assign Chapter2Overview.")]
    public GameObject chapterOverview;

    [Tooltip("Assign the History parent.")]
    public GameObject historyContainer;

    [Tooltip("Assign Lepa Carving History.")]
    public GameObject historyPage;


    // =====================================================
    // CHAPTER 2 JOURNAL
    // =====================================================

    [Header("Chapter 2 Journal")]

    public Chapter2JournalUI chapter2JournalUI;


    // =====================================================
    // RUNTIME TEXT
    // =====================================================

    private TMP_Text heritageNameText;

    private TMP_Text historyText;


    // =====================================================
    // OPEN HISTORY
    // =====================================================

    public void OpenHistory()
    {
        Debug.Log(
            "[JOURNAL] Opening Lepa Carving History."
        );


        // ==========================================
        // VALIDATE REFERENCES
        // ==========================================

        if (chapterOverview == null)
        {
            Debug.LogError(
                "Chapter2HistoryUI: Chapter2Overview is missing."
            );

            return;
        }


        if (historyContainer == null)
        {
            Debug.LogError(
                "Chapter2HistoryUI: History container is missing."
            );

            return;
        }


        if (historyPage == null)
        {
            Debug.LogError(
                "Chapter2HistoryUI: Lepa Carving History page is missing."
            );

            return;
        }


        // ==========================================
        // FIND THE TEXT INSIDE THE ACTUAL
        // LEPA HISTORY PAGE
        // ==========================================

        FindHistoryText();


        // ==========================================
        // SET CONTENT
        // ==========================================

        if (heritageNameText != null)
        {
            heritageNameText.text =
                "LEPA CARVING";
        }


        if (historyText != null)
        {
            historyText.text =
                "Hailing from the waters between Tawi-Tawi, Philippines and Semporna, Malaysia, " +
                "the Sama Dilaut, or \"Sea People,\" traditionally viewed the ocean as their true home.\n\n" +

                "They navigated by stars and currents aboard the Lepa, a hand-carved houseboat built without blueprints. " +
                "The Lepa served as a home, vessel, and important part of Sama Dilaut cultural life.\n\n" +

                "Although conflict and social changes during the twentieth century greatly reduced the traditional boat-dwelling way of life, " +
                "Lepa traditions continued and remain an important symbol of maritime heritage, craftsmanship, and identity.";
        }


        // ==========================================
        // ENABLE HISTORY CONTAINER
        // ==========================================

        historyContainer.SetActive(
            true
        );


        // ==========================================
        // HIDE ALL OTHER HISTORY PAGES
        // ==========================================

        for (int i = 0;
             i < historyContainer.transform.childCount;
             i++)
        {
            GameObject page =
                historyContainer
                    .transform
                    .GetChild(i)
                    .gameObject;


            page.SetActive(
                false
            );
        }


        // ==========================================
        // HIDE CHAPTER 2
        // ==========================================

        chapterOverview.SetActive(
            false
        );


        // ==========================================
        // SHOW LEPA HISTORY
        // ==========================================

        historyPage.SetActive(
            true
        );


        historyPage.transform
            .SetAsLastSibling();


        historyContainer.transform
            .SetAsLastSibling();


        Canvas.ForceUpdateCanvases();


        Debug.Log(
            "[LEPA HISTORY] Active = " +
            historyPage.activeInHierarchy
        );


        // ==========================================
        // FINAL HISTORY STAR
        // ==========================================

        GameData data =
            SaveSystem.LoadGame();


        if (data != null)
        {
            if (!data.viewedLepaHistory)
            {
                data.viewedLepaHistory =
                    true;


                SaveSystem.SaveGame(
                    data
                );


                Debug.Log(
                    "CHAPTER 2 STAR 4: Lepa History viewed."
                );
            }
        }


        // ==========================================
        // REFRESH CHAPTER 2
        // ==========================================

        if (chapter2JournalUI != null)
        {
            chapter2JournalUI
                .RefreshJournal();
        }


        PauseController.SetPause(
            true
        );


        Debug.Log(
            "[JOURNAL] Lepa Carving History OPENED."
        );
    }


    // =====================================================
    // FIND CORRECT TEXT OBJECTS
    // =====================================================

    void FindHistoryText()
    {
        heritageNameText =
            null;


        historyText =
            null;


        TMP_Text[] texts =
            historyPage
                .GetComponentsInChildren<TMP_Text>(
                    true
                );


        foreach (TMP_Text text in texts)
        {
            if (text == null)
                continue;


            if (text.gameObject.name ==
                "Heritage Name")
            {
                heritageNameText =
                    text;
            }


            if (text.gameObject.name ==
                "History Text")
            {
                historyText =
                    text;
            }
        }


        if (heritageNameText == null)
        {
            Debug.LogError(
                "Could not find 'Heritage Name' inside Lepa Carving History."
            );
        }


        if (historyText == null)
        {
            Debug.LogError(
                "Could not find 'History Text' inside Lepa Carving History."
            );
        }
    }


    // =====================================================
    // BACK
    // =====================================================

    public void BackToChapterOverview()
    {
        if (historyPage != null)
        {
            historyPage.SetActive(
                false
            );
        }


        if (historyContainer != null)
        {
            historyContainer.SetActive(
                false
            );
        }


        if (chapterOverview != null)
        {
            chapterOverview.SetActive(
                true
            );


            chapterOverview.transform
                .SetAsLastSibling();
        }


        if (chapter2JournalUI != null)
        {
            chapter2JournalUI
                .RefreshJournal();
        }


        Canvas.ForceUpdateCanvases();


        PauseController.SetPause(
            true
        );


        Debug.Log(
            "[JOURNAL] Returned to Chapter 2 Overview."
        );
    }
}