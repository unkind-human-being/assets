using TMPro;
using UnityEngine;

public class Chapter1HistoryUI : MonoBehaviour
{
    [Header("Journal Pages")]
    public GameObject chapterOverview;

    [Tooltip("Assign the parent object named History.")]
    public GameObject historyContainer;

    [Tooltip("Assign Parola Lighthouse History.")]
    public GameObject historyPage;


    [Header("History Text")]
    public TMP_Text heritageNameText;
    public TMP_Text historyText;


    [Header("Chapter 1 Journal")]
    public Chapter1JournalUI chapter1JournalUI;


    void Start()
    {
        if (historyPage != null)
            historyPage.SetActive(false);
    }


    public void OpenHistory()
    {
        Debug.Log(
            "[JOURNAL] Opening Parola Lighthouse History."
        );


        if (heritageNameText != null)
        {
            heritageNameText.text =
                "PAROLA LIGHTHOUSE";
        }


        if (historyText != null)
        {
            historyText.text =
                "Parola Lighthouse is a historical landmark in Bongao, Tawi-Tawi.\n\n" +

                "It was built during the American colonial period, when the Philippines was under American control from 1898 to 1946.\n\n" +

                "Infrastructure projects such as lighthouses helped support navigation, trade, and governance.\n\n" +

                "Today, Parola Lighthouse remains an important part of Bongao's heritage and a reminder of its history.";
        }


        // Hide Chapter 1 page.
        if (chapterOverview != null)
        {
            chapterOverview.SetActive(false);
        }


        // IMPORTANT:
        // Parent must be active first.
        if (historyContainer != null)
        {
            historyContainer.SetActive(true);

            historyContainer.transform
                .SetAsLastSibling();
        }


        // Show Parola page.
        if (historyPage != null)
        {
            historyPage.SetActive(true);

            historyPage.transform
                .SetAsLastSibling();
        }


        Canvas.ForceUpdateCanvases();


        // Award final Chapter 1 history star.
        if (QuestManager.Instance != null)
        {
            QuestManager.Instance
                .MarkParolaHistoryViewed();
        }


        if (chapter1JournalUI != null)
        {
            chapter1JournalUI
                .UpdateJournalUI();
        }


        PauseController.SetPause(true);


        Debug.Log(
            "[JOURNAL] Parola history opened."
        );
    }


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


        if (chapter1JournalUI != null)
        {
            chapter1JournalUI
                .UpdateJournalUI();
        }


        Canvas.ForceUpdateCanvases();

        PauseController.SetPause(true);
    }
}