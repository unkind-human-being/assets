using TMPro;
using UnityEngine;

public class Chapter4HistoryUI : MonoBehaviour
{
    [Header("Journal Pages")]

    public GameObject chapterOverview;

    public GameObject historyContainer;

    public GameObject historyPage;


    [Header("History Text")]

    public TMP_Text heritageNameText;

    public TMP_Text historyText;


    [Header("Chapter 4")]

    public Chapter4JournalUI chapter4JournalUI;


    public void OpenHistory()
    {
        if (heritageNameText != null)
        {
            heritageNameText.text =
                "GABBANG";
        }


        if (historyText != null)
        {
            historyText.text =
                "The Gabbang is a traditional bamboo xylophone found in the Sulu Archipelago and Tawi-Tawi.\n\n" +

                "Its bamboo keys are arranged over a resonating frame and are struck to produce distinct musical tones. " +
                "Gabbang music may be played for relaxation and entertainment, and can accompany singing and dancing.\n\n" +

                "Historical recordings preserved performances of Gabbang music in Tawi-Tawi communities during the 1960s.\n\n" +

                "The tradition continues through cultural bearers, musicians, and makers. In 2023, researchers in Bongao interviewed Hadji Elingan Jama, described as a master Gabbang maker of Bongao, as part of efforts to document local music and cultural traditions.";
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


            for (int i = 0;
                 i <
                 historyContainer.transform.childCount;
                 i++)
            {
                historyContainer.transform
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
            !data.viewedGabbangHistory)
        {
            data.viewedGabbangHistory =
                true;


            SaveSystem.SaveGame(
                data
            );
        }


        if (chapter4JournalUI != null)
        {
            chapter4JournalUI
                .RefreshJournal();
        }


        Canvas.ForceUpdateCanvases();

        PauseController.SetPause(true);
    }


    public void BackToChapterOverview()
    {
        if (historyPage != null)
            historyPage.SetActive(false);


        if (historyContainer != null)
            historyContainer.SetActive(false);


        if (chapterOverview != null)
        {
            chapterOverview.SetActive(
                true
            );


            chapterOverview.transform
                .SetAsLastSibling();
        }


        if (chapter4JournalUI != null)
        {
            chapter4JournalUI
                .RefreshJournal();
        }


        PauseController.SetPause(true);
    }
}