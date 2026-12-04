using UnityEngine;
using UnityEngine.UI;

public class Chapter2LepaManager : MonoBehaviour
{
    public static Chapter2LepaManager Instance;


    // =====================================================
    // CHOICES
    // =====================================================

    [Header("Choice Panel")]

    public GameObject choicesPanel;

    public Button lepaStoryButton;

    public Button letsCarveButton;

    public Button brotherButton;

    public Button closeChoicesButton;


    // =====================================================
    // LEPA STORY CUTSCENES
    // =====================================================

    [Header("Lepa Story Cutscenes")]

    public GameObject cutscenePanel;


    [Tooltip(
        "0 = 1st scene\n" +
        "1 = 2nd scene\n" +
        "2 = 3rd scene\n" +
        "3 = 4th scene"
    )]
    public GameObject[] lepaStorySceneObjects;


    // =====================================================
    // LEPA CARVING QUIZ
    // =====================================================

    [Header("Lepa Carving Quiz")]

    public GameObject quizPanel;

    public LepaQuizManager lepaQuizManager;


    // =====================================================
    // JOURNAL
    // =====================================================

    [Header("Journal")]

    public Chapter2JournalUI journalUI;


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


        Debug.Log(
            "CHAPTER 2 MANAGER READY."
        );
    }


    // =====================================================
    // FIRST LEPA CARVER DIALOGUE COMPLETE
    // =====================================================

    public void OnFirstDialogueFinished()
    {
        GameData data =
            GetData();


        if (!data.metLepaCarver)
        {
            data.metLepaCarver =
                true;


            SaveData(
                data
            );
        }


        RefreshEverything();


        OpenChoices();


        Debug.Log(
            "CHAPTER 2: Met the Lepa Carver."
        );
    }


    // =====================================================
    // OPEN CHOICES
    // =====================================================

    public void OpenChoices()
    {
        // ==========================================
        // REFRESH BUTTON UNLOCKS
        // ==========================================

        RefreshChoices();


        // ==========================================
        // CLOSE OTHER CHAPTER 2 UI
        // ==========================================

        HideAllStoryScenes();


        if (cutscenePanel != null)
        {
            cutscenePanel.SetActive(false);
        }


        if (quizPanel != null)
        {
            quizPanel.SetActive(false);
        }


        // ==========================================
        // MAKE SURE CHOICES PARENT IS ACTIVE
        // ==========================================

        if (choicesPanel != null)
        {
            Transform parent =
                choicesPanel.transform.parent;


            if (parent != null &&
                !parent.gameObject.activeSelf)
            {
                parent.gameObject.SetActive(true);
            }


            // Turn choices ON.
            choicesPanel.SetActive(true);


            // VERY IMPORTANT:
            // Put choices above other UI elements.
            choicesPanel.transform
                .SetAsLastSibling();


            // Make sure scale wasn't accidentally changed.
            if (choicesPanel.transform.localScale ==
                Vector3.zero)
            {
                choicesPanel.transform.localScale =
                    Vector3.one;
            }


            Canvas.ForceUpdateCanvases();


            Debug.Log(
                "[CHAPTER 2 CHOICES] " +
                "activeSelf=" +
                choicesPanel.activeSelf +
                " | activeInHierarchy=" +
                choicesPanel.activeInHierarchy
            );
        }
        else
        {
            Debug.LogError(
                "Chapter2LepaManager: Choices Panel is NULL!"
            );
        }


        PauseController.SetPause(true);


        Debug.Log(
            "CHAPTER 2: Choices opened."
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


        PauseController.SetPause(
            false
        );


        Debug.Log(
            "CHAPTER 2: Choices closed."
        );
    }


    // =====================================================
    // REFRESH UNLOCKED BUTTONS
    // =====================================================

    public void RefreshChoices()
    {
        GameData data =
            GetData();


        // ==========================================
        // STORY BUTTON
        //
        // Available after first meeting forever.
        // ==========================================

        if (lepaStoryButton != null)
        {
            lepaStoryButton
                .gameObject
                .SetActive(
                    data.metLepaCarver
                );
        }


        // ==========================================
        // LET'S CARVE
        //
        // Available after Story forever.
        // ==========================================

        if (letsCarveButton != null)
        {
            letsCarveButton
                .gameObject
                .SetActive(
                    data.lepaStoryViewed
                );
        }


        // ==========================================
        // BROTHER
        //
        // Available after Quiz forever.
        // ==========================================

        if (brotherButton != null)
        {
            brotherButton
                .gameObject
                .SetActive(
                    data.lepaQuizPassed
                );
        }


        Debug.Log(
            "[CHAPTER 2 BUTTONS] " +
            "Story=" +
            data.metLepaCarver +
            " | Carve=" +
            data.lepaStoryViewed +
            " | Brother=" +
            data.lepaQuizPassed
        );
    }


    // =====================================================
    // OPEN LEPA STORY
    //
    // ALWAYS STARTS WITH SCENE 1
    // =====================================================

    public void OpenLepaStory()
    {
        if (!HasFourStoryScenes())
        {
            Debug.LogWarning(
                "CHAPTER 2: Assign all 4 Lepa Story scene GameObjects."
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


        PauseController.SetPause(
            true
        );


        ShowScene1();


        Debug.Log(
            "LEPA STORY STARTED."
        );
    }


    // =====================================================
    // SCENE 1
    // =====================================================

    public void ShowScene1()
    {
        ShowSpecificScene(
            0
        );
    }


    // =====================================================
    // SCENE 2
    // =====================================================

    public void ShowScene2()
    {
        ShowSpecificScene(
            1
        );
    }


    // =====================================================
    // SCENE 3
    // =====================================================

    public void ShowScene3()
    {
        ShowSpecificScene(
            2
        );
    }


    // =====================================================
    // SCENE 4
    // =====================================================

    public void ShowScene4()
    {
        ShowSpecificScene(
            3
        );
    }


    // =====================================================
    // SHOW SPECIFIC CUTSCENE
    // =====================================================

    void ShowSpecificScene(
        int index)
    {
        if (!HasFourStoryScenes())
        {
            Debug.LogWarning(
                "CHAPTER 2: Four Lepa Story scenes are required."
            );

            return;
        }


        if (index < 0 ||
            index >=
            lepaStorySceneObjects.Length)
        {
            Debug.LogWarning(
                "CHAPTER 2: Invalid cutscene index: " +
                index
            );

            return;
        }


        HideAllStoryScenes();


        currentSceneIndex =
            index;


        if (cutscenePanel != null)
        {
            cutscenePanel.SetActive(
                true
            );
        }


        GameObject targetScene =
            lepaStorySceneObjects[
                index
            ];


        if (targetScene != null)
        {
            targetScene.SetActive(
                true
            );
        }


        if (choicesPanel != null)
        {
            choicesPanel.SetActive(
                false
            );
        }


        PauseController.SetPause(
            true
        );


        Debug.Log(
            "SHOWING LEPA SCENE " +
            (index + 1) +
            " / 4"
        );
    }


    // =====================================================
    // OPTIONAL LEGACY NEXT
    //
    // You do NOT need this for the buttons anymore.
    // Keeping it only in case something still references it.
    // =====================================================

    public void NextScene()
    {
        if (currentSceneIndex == 0)
        {
            ShowScene2();
            return;
        }


        if (currentSceneIndex == 1)
        {
            ShowScene3();
            return;
        }


        if (currentSceneIndex == 2)
        {
            ShowScene4();
            return;
        }


        if (currentSceneIndex == 3)
        {
            FinishStoryFromButton();
            return;
        }


        ShowScene1();
    }


    // =====================================================
    // FINISH STORY
    //
    // CALLED BY 4TH SCENE FINISH BUTTON
    // =====================================================

    public void FinishStoryFromButton()
    {
        GameData data =
            GetData();


        data.lepaStoryViewed =
            true;


        SaveData(
            data
        );


        currentSceneIndex =
            -1;


        HideAllStoryScenes();


        if (cutscenePanel != null)
        {
            cutscenePanel.SetActive(
                false
            );
        }


        Debug.Log(
            "CHAPTER 2: LEPA STORY COMPLETE."
        );


        RefreshEverything();


        // ==========================================
        // RETURN TO CHOICES
        //
        // LET'S CARVE WILL NOW BE UNLOCKED
        // ==========================================

        OpenChoices();
    }


    // =====================================================
    // CLOSE LEPA STORY EARLY
    //
    // DOES NOT COMPLETE THE STORY
    // =====================================================

    public void CloseLepaStory()
    {
        currentSceneIndex =
            -1;


        HideAllStoryScenes();


        if (cutscenePanel != null)
        {
            cutscenePanel.SetActive(
                false
            );
        }


        Debug.Log(
            "LEPA STORY CLOSED BEFORE COMPLETION."
        );


        OpenChoices();
    }


    // =====================================================
    // HIDE ALL STORY SCENES
    // =====================================================

    void HideAllStoryScenes()
    {
        if (lepaStorySceneObjects == null)
            return;


        foreach (
            GameObject scene
            in lepaStorySceneObjects)
        {
            if (scene != null)
            {
                scene.SetActive(
                    false
                );
            }
        }
    }


    // =====================================================
    // CHECK CUTSCENE REFERENCES
    // =====================================================

    bool HasFourStoryScenes()
    {
        if (lepaStorySceneObjects == null)
        {
            return false;
        }


        if (lepaStorySceneObjects.Length < 4)
        {
            return false;
        }


        for (int i = 0;
             i < 4;
             i++)
        {
            if (lepaStorySceneObjects[i] == null)
            {
                return false;
            }
        }


        return true;
    }


    // =====================================================
    // OPEN LEPA QUIZ
    // =====================================================

    public void OpenLepaQuiz()
    {
        GameData data =
            GetData();


        if (!data.lepaStoryViewed)
        {
            Debug.LogWarning(
                "CHAPTER 2: Finish the Lepa Story first."
            );

            return;
        }


        if (choicesPanel != null)
        {
            choicesPanel.SetActive(
                false
            );
        }


        HideAllStoryScenes();


        if (cutscenePanel != null)
        {
            cutscenePanel.SetActive(
                false
            );
        }


        if (quizPanel != null)
        {
            quizPanel.SetActive(
                true
            );
        }


        PauseController.SetPause(
            true
        );


        if (lepaQuizManager != null)
        {
            lepaQuizManager
                .BeginQuiz();
        }


        Debug.Log(
            "CHAPTER 2: LET'S CARVE STARTED."
        );
    }


    // =====================================================
    // QUIZ PASSED
    // =====================================================

    public void OnQuizPassed()
    {
        GameData data =
            GetData();


        data.lepaQuizPassed =
            true;


        SaveData(
            data
        );


        if (quizPanel != null)
        {
            quizPanel.SetActive(
                false
            );
        }


        Debug.Log(
            "CHAPTER 2: LEPA CARVING QUIZ PASSED."
        );


        RefreshEverything();


        // ==========================================
        // BROTHER BUTTON WILL NOW APPEAR
        // ==========================================

        OpenChoices();
    }


    // =====================================================
    // BROTHER DIALOGUE COMPLETE
    // =====================================================

    public void OnBrotherDialogueFinished()
    {
        GameData data =
            GetData();


        data.lepaBrotherClueReceived =
            true;


        data.chapter2Completed =
            true;


        SaveData(
            data
        );


        RefreshEverything();


        PauseController.SetPause(
            false
        );


        Debug.Log(
            "CHAPTER 2 COMPLETE."
        );


        Debug.Log(
            "NEXT OBJECTIVE: Find the Gabbang player."
        );
    }


    // =====================================================
    // REFRESH EVERYTHING
    // =====================================================

    void RefreshEverything()
    {
        RefreshChoices();


        if (journalUI != null)
        {
            journalUI
                .RefreshJournal();
        }
    }


    // =====================================================
    // GET DATA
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


    // =====================================================
    // SAVE DATA
    // =====================================================

    void SaveData(
        GameData data)
    {
        if (data == null)
            return;


        SaveSystem.SaveGame(
            data
        );
    }

    // =====================================================
    // LEPA CARVER MET
    // =====================================================

    public void MarkLepaCarverMet()
    {
        GameData data =
            GetData();


        if (!data.metLepaCarver)
        {
            data.metLepaCarver =
                true;


            SaveData(
                data
            );


            Debug.Log(
                "CHAPTER 2 STAR 1: Met Lepa Carver."
            );
        }


        RefreshEverything();
    }
}