using UnityEngine;
using UnityEngine.UI;

public class Chapter3KutaManager : MonoBehaviour
{
    public static Chapter3KutaManager Instance;


    // =====================================================
    // CHOICES
    // =====================================================

    [Header("Choice Panel")]

    public GameObject choicesPanel;

    public Button kutaStoryButton;

    public Button fillBricksButton;

    public Button brotherButton;

    public Button closeChoicesButton;


    // =====================================================
    // KUTA STORY CUTSCENES
    // =====================================================

    [Header("Kuta Kastila Story Cutscenes")]

    public GameObject cutscenePanel;

    [Tooltip(
        "0 = 1st scene\n" +
        "1 = 2nd scene\n" +
        "2 = 3rd scene"
    )]
    public GameObject[] kutaStorySceneObjects;


    // =====================================================
    // QUIZ
    // =====================================================

    [Header("Kuta Kastila Quiz")]

    public GameObject quizPanel;

    public KutaQuizManager kutaQuizManager;


    // =====================================================
    // JOURNAL
    // =====================================================

    [Header("Chapter 3 Journal")]

    public Chapter3JournalUI journalUI;


    // =====================================================
    // STATE
    // =====================================================

    private int currentSceneIndex = -1;


    // =====================================================
    // AWAKE
    // =====================================================

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);

            return;
        }
    }


    // =====================================================
    // START
    // =====================================================

    void Start()
    {
        if (choicesPanel != null)
        {
            choicesPanel.SetActive(false);
        }


        if (cutscenePanel != null)
        {
            cutscenePanel.SetActive(false);
        }


        if (quizPanel != null)
        {
            quizPanel.SetActive(false);
        }


        HideAllStoryScenes();

        RefreshChoices();


        if (journalUI != null)
        {
            journalUI.RefreshJournal();
        }
    }


    // =====================================================
    // FILEMON MET
    // =====================================================

    public void MarkFilemonMet()
    {
        GameData data =
            GetData();


        if (!data.metFilemon)
        {
            data.metFilemon =
                true;


            SaveData(
                data
            );


            Debug.Log(
                "CHAPTER 3 STAR 1: Met Filemon."
            );
        }


        RefreshEverything();
    }


    // =====================================================
    // FIRST DIALOGUE COMPLETE
    // =====================================================

    public void OnFirstDialogueFinished()
    {
        GameData data =
            GetData();


        if (!data.metFilemon)
        {
            data.metFilemon =
                true;


            SaveData(
                data
            );
        }


        RefreshEverything();


        // Automatically show choices after first talk.
        OpenChoices();


        Debug.Log(
            "CHAPTER 3: First Filemon dialogue completed."
        );
    }


    // =====================================================
    // OPEN CHOICES
    // =====================================================

    public void OpenChoices()
    {
        RefreshChoices();

        HideAllStoryScenes();


        if (cutscenePanel != null)
        {
            cutscenePanel.SetActive(false);
        }


        if (quizPanel != null)
        {
            quizPanel.SetActive(false);
        }


        if (choicesPanel != null)
        {
            Transform parent =
                choicesPanel.transform.parent;


            if (parent != null &&
                !parent.gameObject.activeSelf)
            {
                parent.gameObject.SetActive(true);
            }


            choicesPanel.SetActive(true);


            // Force it above other UI.
            choicesPanel.transform
                .SetAsLastSibling();


            Canvas.ForceUpdateCanvases();
        }


        PauseController.SetPause(true);


        Debug.Log(
            "CHAPTER 3: Choices opened."
        );
    }


    // =====================================================
    // CLOSE CHOICES
    // =====================================================

    public void CloseChoices()
    {
        if (choicesPanel != null)
        {
            choicesPanel.SetActive(false);
        }


        PauseController.SetPause(false);


        Debug.Log(
            "CHAPTER 3: Choices closed."
        );
    }


    // =====================================================
    // REFRESH CHOICES
    // =====================================================

    public void RefreshChoices()
    {
        GameData data =
            GetData();


        // ==========================================
        // KUTA STORY
        // ==========================================

        if (kutaStoryButton != null)
        {
            kutaStoryButton
                .gameObject
                .SetActive(
                    data.metFilemon
                );
        }


        // ==========================================
        // FILL BRICKS
        // ==========================================

        if (fillBricksButton != null)
        {
            fillBricksButton
                .gameObject
                .SetActive(
                    data.kutaStoryViewed
                );
        }


        // ==========================================
        // BROTHER
        // ==========================================

        if (brotherButton != null)
        {
            brotherButton
                .gameObject
                .SetActive(
                    data.kutaQuizPassed
                );
        }


        Debug.Log(
            "[CHAPTER 3 BUTTONS] " +
            "Story=" +
            data.metFilemon +
            " | Bricks=" +
            data.kutaStoryViewed +
            " | Brother=" +
            data.kutaQuizPassed
        );
    }


    // =====================================================
    // OPEN KUTA STORY
    // =====================================================

    public void OpenKutaStory()
    {
        if (!HasThreeStoryScenes())
        {
            Debug.LogWarning(
                "Assign all 3 Kuta Kastila story scenes."
            );

            return;
        }


        if (choicesPanel != null)
        {
            choicesPanel.SetActive(false);
        }


        if (quizPanel != null)
        {
            quizPanel.SetActive(false);
        }


        if (cutscenePanel != null)
        {
            cutscenePanel.SetActive(true);
        }


        PauseController.SetPause(true);


        ShowScene1();


        Debug.Log(
            "KUTA KASTILA STORY STARTED."
        );
    }


    // =====================================================
    // SCENES
    // =====================================================

    public void ShowScene1()
    {
        ShowSpecificScene(0);
    }


    public void ShowScene2()
    {
        ShowSpecificScene(1);
    }


    public void ShowScene3()
    {
        ShowSpecificScene(2);
    }


    void ShowSpecificScene(
        int index)
    {
        if (!HasThreeStoryScenes())
            return;


        HideAllStoryScenes();


        currentSceneIndex =
            index;


        if (cutscenePanel != null)
        {
            cutscenePanel.SetActive(true);
        }


        if (choicesPanel != null)
        {
            choicesPanel.SetActive(false);
        }


        GameObject scene =
            kutaStorySceneObjects[index];


        if (scene != null)
        {
            scene.SetActive(true);
        }


        PauseController.SetPause(true);


        Debug.Log(
            "SHOWING KUTA SCENE " +
            (index + 1) +
            " / 3"
        );
    }


    // =====================================================
    // FINISH STORY
    // =====================================================

    public void FinishStoryFromButton()
    {
        GameData data =
            GetData();


        data.kutaStoryViewed =
            true;


        SaveData(
            data
        );


        currentSceneIndex =
            -1;


        HideAllStoryScenes();


        if (cutscenePanel != null)
        {
            cutscenePanel.SetActive(false);
        }


        Debug.Log(
            "CHAPTER 3 STAR 2: Kuta Story completed."
        );


        RefreshEverything();


        OpenChoices();
    }


    // =====================================================
    // CLOSE STORY EARLY
    // =====================================================

    public void CloseKutaStory()
    {
        currentSceneIndex =
            -1;


        HideAllStoryScenes();


        if (cutscenePanel != null)
        {
            cutscenePanel.SetActive(false);
        }


        OpenChoices();
    }


    // =====================================================
    // HIDE ALL STORY SCENES
    // =====================================================

    void HideAllStoryScenes()
    {
        if (kutaStorySceneObjects == null)
            return;


        foreach (GameObject scene in
                 kutaStorySceneObjects)
        {
            if (scene != null)
            {
                scene.SetActive(false);
            }
        }
    }


    bool HasThreeStoryScenes()
    {
        if (kutaStorySceneObjects == null ||
            kutaStorySceneObjects.Length < 3)
        {
            return false;
        }


        for (int i = 0;
             i < 3;
             i++)
        {
            if (kutaStorySceneObjects[i] == null)
            {
                return false;
            }
        }


        return true;
    }


    // =====================================================
    // FILL BRICKS QUIZ
    // =====================================================

    public void OpenKutaQuiz()
    {
        GameData data =
            GetData();


        if (!data.kutaStoryViewed)
        {
            Debug.LogWarning(
                "Finish the Kuta Kastila Story first."
            );

            return;
        }


        if (choicesPanel != null)
        {
            choicesPanel.SetActive(false);
        }


        if (cutscenePanel != null)
        {
            cutscenePanel.SetActive(false);
        }


        if (quizPanel != null)
        {
            quizPanel.SetActive(true);

            quizPanel.transform
                .SetAsLastSibling();
        }


        PauseController.SetPause(true);


        if (kutaQuizManager != null)
        {
            kutaQuizManager.BeginQuiz();
        }


        Debug.Log(
            "CHAPTER 3: FILL BRICKS STARTED."
        );
    }


    // =====================================================
    // QUIZ PASSED
    // =====================================================

    public void OnQuizPassed()
    {
        GameData data =
            GetData();


        data.kutaQuizPassed =
            true;


        SaveData(
            data
        );


        if (quizPanel != null)
        {
            quizPanel.SetActive(false);
        }


        Debug.Log(
            "CHAPTER 3 STAR 3: Kuta Quiz passed."
        );


        RefreshEverything();


        OpenChoices();
    }


    // =====================================================
    // BROTHER CLUE COMPLETE
    // =====================================================

    public void OnBrotherDialogueFinished()
    {
        GameData data =
            GetData();


        data.kutaBrotherClueReceived =
            true;


        data.chapter3Completed =
            true;


        SaveData(
            data
        );


        RefreshEverything();


        PauseController.SetPause(false);


        Debug.Log(
            "CHAPTER 3 COMPLETE."
        );


        Debug.Log(
            "NEXT OBJECTIVE: Continue searching for your brother."
        );
    }


    // =====================================================
    // REFRESH
    // =====================================================

    void RefreshEverything()
    {
        RefreshChoices();


        if (journalUI != null)
        {
            journalUI.RefreshJournal();
        }
    }


    // =====================================================
    // DATA
    // =====================================================

    GameData GetData()
    {
        GameData data =
            SaveSystem.LoadGame();


        if (data == null)
        {
            data =
                new GameData();
        }


        return data;
    }


    void SaveData(
        GameData data)
    {
        SaveSystem.SaveGame(
            data
        );
    }
}