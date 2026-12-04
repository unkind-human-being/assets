using TMPro;
using UnityEngine;

public class Chapter5HistoryUI : MonoBehaviour
{
    // =====================================================
    // PAGES
    // =====================================================

    [Header("Journal Pages")]

    public GameObject chapterOverview;

    public GameObject historyContainer;

    public GameObject historyPage;


    // =====================================================
    // TEXT
    // =====================================================

    [Header("History Text")]

    public TMP_Text heritageNameText;

    public TMP_Text historyText;


    // =====================================================
    // JOURNAL
    // =====================================================

    [Header("Chapter 5 Journal")]

    public Chapter5JournalUI chapter5JournalUI;


    // =====================================================
    // OPEN
    // =====================================================

    public void OpenHistory()
    {
        if (heritageNameText != null)
        {
            heritageNameText.text =
                "LADY MAT WEAVERS";
        }


        if (historyText != null)
        {
            historyText.text =
                "The Lady Mat Weavers of Pondohan Bangkow Layohan\n\n" +

                "In the coastal community of Pondohan Bangkow Layohan in Pagasinan, Bongao, Sama-Bajau women keep a beautiful tradition alive through Tepo weaving.\n\n" +

                "Using colorful pandan leaves and skillful hands, they create mats filled with intricate patterns that reflect their culture and creativity.\n\n" +

                "More than just a mat, every Tepo carries a story of patience, dedication, and heritage.\n\n" +

                "By passing their weaving skills to younger generations, these women help ensure that the traditions of their ancestors continue to live on.";
        }


        if (chapterOverview != null)
        {
            chapterOverview.SetActive(
                false
            );
        }


        if (historyContainer != null)
        {
            historyContainer.SetActive(
                true
            );


            historyContainer.transform
                .SetAsLastSibling();


            // Hide other history pages.
            for (int i = 0;
                 i <
                 historyContainer
                     .transform
                     .childCount;
                 i++)
            {
                historyContainer
                    .transform
                    .GetChild(i)
                    .gameObject
                    .SetActive(false);
            }
        }


        if (historyPage != null)
        {
            historyPage.SetActive(
                true
            );


            historyPage.transform
                .SetAsLastSibling();
        }


        GameData data =
            SaveSystem.LoadGame();


        if (data != null &&
            !data.viewedWeavingHistory)
        {
            data.viewedWeavingHistory =
                true;


            SaveSystem.SaveGame(
                data
            );


            Debug.Log(
                "CHAPTER 5 STAR 4: Weaving History viewed."
            );
        }


        if (chapter5JournalUI != null)
        {
            chapter5JournalUI
                .RefreshJournal();
        }


        Canvas.ForceUpdateCanvases();


        PauseController.SetPause(true);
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


        if (chapter5JournalUI != null)
        {
            chapter5JournalUI
                .RefreshJournal();
        }


        PauseController.SetPause(true);
    }
}