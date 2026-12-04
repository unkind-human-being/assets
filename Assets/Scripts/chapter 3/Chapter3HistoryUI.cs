using TMPro;
using UnityEngine;

public class Chapter3HistoryUI : MonoBehaviour
{
    // =====================================================
    // JOURNAL PAGES
    // =====================================================

    [Header("Journal Pages")]

    public GameObject chapterOverview;

    public GameObject historyContainer;

    public GameObject historyPage;


    // =====================================================
    // HISTORY CONTENT
    // =====================================================

    [Header("History Text")]

    public TMP_Text heritageNameText;

    public TMP_Text historyText;


    // =====================================================
    // CHAPTER 3 JOURNAL
    // =====================================================

    [Header("Chapter 3 Journal")]

    public Chapter3JournalUI chapter3JournalUI;


    // =====================================================
    // START
    // =====================================================

    void Start()
    {
        if (historyPage != null)
        {
            historyPage.SetActive(false);
        }
    }


    // =====================================================
    // OPEN HISTORY
    // =====================================================

    public void OpenHistory()
    {
        Debug.Log(
            "[JOURNAL] Opening Kuta Kastila History."
        );


        // ==========================================
        // TITLE
        // ==========================================

        if (heritageNameText != null)
        {
            heritageNameText.text =
                "KUTA KASTILA";
        }


        // ==========================================
        // HISTORY CONTENT
        // ==========================================

        if (historyText != null)
        {
            historyText.text =
                "Kuta Kastila is a Spanish-era fort or garrison located in Poblacion, Bongao, Tawi-Tawi.\n\n" +

                "In a 1969 article in the Sulu Studies Journal, anthropologist Alexander Spoehr reported that part of the fort was still standing during his visit to Bongao.\n\n" +

                "His account referred to 1899 sketches by American Army officer H. M. Reeve, which described walls about twelve feet high, peepholes intended for firearms, and no roof.\n\n" +

                "Professor Emeritus Filemon Romero of MSU-TCTO identified the structure as a Spanish-era garrison and emphasized its historical and symbolic importance.\n\n" +

                "Today, Kuta Kastila remains an important reminder of Bongao's history, cultural identity, and heritage.";
        }


        // ==========================================
        // HIDE CHAPTER 3
        // ==========================================

        if (chapterOverview != null)
        {
            chapterOverview.SetActive(false);
        }


        // ==========================================
        // ENABLE HISTORY PARENT
        // ==========================================

        if (historyContainer != null)
        {
            historyContainer.SetActive(true);


            historyContainer.transform
                .SetAsLastSibling();


            // Hide every other history page.
            for (int i = 0;
                 i <
                 historyContainer.transform.childCount;
                 i++)
            {
                GameObject page =
                    historyContainer
                        .transform
                        .GetChild(i)
                        .gameObject;


                page.SetActive(false);
            }
        }


        // ==========================================
        // SHOW KUTA HISTORY
        // ==========================================

        if (historyPage != null)
        {
            historyPage.SetActive(true);


            historyPage.transform
                .SetAsLastSibling();
        }
        else
        {
            Debug.LogError(
                "Chapter3HistoryUI: Kuta Kastila History page missing."
            );
        }


        Canvas.ForceUpdateCanvases();


        // ==========================================
        // FINAL CHAPTER 3 STAR
        // ==========================================

        GameData data =
            SaveSystem.LoadGame();


        if (data != null &&
            !data.viewedKutaHistory)
        {
            data.viewedKutaHistory =
                true;


            SaveSystem.SaveGame(
                data
            );


            Debug.Log(
                "CHAPTER 3 STAR 4: Kuta History viewed."
            );
        }


        // ==========================================
        // REFRESH JOURNAL
        // ==========================================

        if (chapter3JournalUI != null)
        {
            chapter3JournalUI
                .RefreshJournal();
        }


        PauseController.SetPause(true);


        Debug.Log(
            "[JOURNAL] Kuta Kastila History OPENED."
        );
    }


    // =====================================================
    // BACK
    // =====================================================

    public void BackToChapterOverview()
    {
        if (historyPage != null)
        {
            historyPage.SetActive(false);
        }


        if (historyContainer != null)
        {
            historyContainer.SetActive(false);
        }


        if (chapterOverview != null)
        {
            chapterOverview.SetActive(true);


            chapterOverview.transform
                .SetAsLastSibling();
        }


        if (chapter3JournalUI != null)
        {
            chapter3JournalUI
                .RefreshJournal();
        }


        Canvas.ForceUpdateCanvases();


        PauseController.SetPause(true);


        Debug.Log(
            "[JOURNAL] Returned to Chapter 3 Overview."
        );
    }
}