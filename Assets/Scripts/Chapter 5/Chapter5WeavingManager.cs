using UnityEngine;
using UnityEngine.UI;

public class Chapter5WeavingManager : MonoBehaviour
{
    public static Chapter5WeavingManager Instance;


    // =====================================================
    // CHAPTER 5 UI ROOT
    // =====================================================

    [Header("Chapter 5 UI Root")]

    [Tooltip(
        "Assign UI > Heritages > Weaving"
    )]
    public GameObject chapter5UIRoot;


    // =====================================================
    // CHOICES
    // =====================================================

    [Header("Choices")]

    public GameObject choicesPanel;

    public Button weaverStoryButton;

    public Button letsWeaveButton;

    public Button brotherButton;

    public Button closeChoicesButton;


    // =====================================================
    // WEAVER STORY
    // =====================================================

    [Header("Weaver Story Cutscenes")]

    [Tooltip(
        "Assign the parent object: weaving cutscenes"
    )]
    public GameObject storyPanel;


    [Tooltip(
        "0 = 1st scene, 1 = 2nd scene, 2 = 3rd scene"
    )]
    public GameObject[] storyScenes;


    private int currentStoryScene;


    // =====================================================
    // WEAVING QUIZ
    // =====================================================

    [Header("Let's Weave")]

    public GameObject quizPanel;

    public WeavingQuizManager quizManager;


    // =====================================================
    // JOURNAL
    // =====================================================

    [Header("Journal")]

    public Chapter5JournalUI journalUI;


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
            choicesPanel.SetActive(false);


        if (storyPanel != null)
            storyPanel.SetActive(false);


        if (quizPanel != null)
            quizPanel.SetActive(false);


        HideAllStoryScenes();


        RefreshChoices();


        if (journalUI != null)
        {
            journalUI.RefreshJournal();
        }


        Debug.Log(
            "CHAPTER 5 WEAVING MANAGER READY."
        );
    }


    // =====================================================
    // FIRST MEETING
    // =====================================================

    public void MarkWeaverMet()
    {
        GameData data =
            GetData();


        if (!data.metWeaver)
        {
            data.metWeaver =
                true;


            SaveData(
                data
            );


            Debug.Log(
                "CHAPTER 5 STAR 1: Weaver met."
            );
        }


        RefreshEverything();
    }


    public void OnFirstDialogueFinished()
    {
        MarkWeaverMet();


        OpenChoices();


        Debug.Log(
            "CHAPTER 5: First Weaver dialogue finished."
        );
    }


    // =====================================================
    // OPEN CHOICES
    // =====================================================

    public void OpenChoices()
    {
        if (storyPanel != null)
            storyPanel.SetActive(false);


        if (quizPanel != null)
            quizPanel.SetActive(false);


        HideAllStoryScenes();


        if (chapter5UIRoot != null)
        {
            chapter5UIRoot.SetActive(true);
        }


        if (choicesPanel != null)
        {
            ActivateParents(
                choicesPanel.transform
            );


            choicesPanel.SetActive(true);


            choicesPanel.transform
                .SetAsLastSibling();


            choicesPanel.transform.localScale =
                Vector3.one;
        }
        else
        {
            Debug.LogError(
                "CHAPTER 5: Choices panel missing."
            );
        }


        RefreshChoices();


        Canvas.ForceUpdateCanvases();


        PauseController.SetPause(true);


        Debug.Log(
            "CHAPTER 5: Choices opened."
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
            "CHAPTER 5: Choices closed."
        );
    }


    // =====================================================
    // REFRESH BUTTONS
    // =====================================================

    public void RefreshChoices()
    {
        GameData data =
            GetData();


        // Story available after meeting Weaver.
        if (weaverStoryButton != null)
        {
            weaverStoryButton
                .gameObject
                .SetActive(
                    data.metWeaver
                );
        }


        // Let's Weave unlocked after story.
        if (letsWeaveButton != null)
        {
            letsWeaveButton
                .gameObject
                .SetActive(
                    data.weavingStoryViewed
                );
        }


        // Brother unlocked after quiz.
        if (brotherButton != null)
        {
            brotherButton
                .gameObject
                .SetActive(
                    data.weavingQuizPassed
                );
        }


        Debug.Log(
            "[CHAPTER 5 BUTTONS] " +
            "Meet=" +
            data.metWeaver +
            " | Story=" +
            data.weavingStoryViewed +
            " | Quiz=" +
            data.weavingQuizPassed +
            " | Brother=" +
            data.weavingBrotherClueReceived
        );
    }


    // =====================================================
    // OPEN WEAVER STORY
    // =====================================================

    public void OpenWeaverStory()
    {
        if (choicesPanel != null)
        {
            choicesPanel.SetActive(false);
        }


        if (storyPanel != null)
        {
            ActivateParents(
                storyPanel.transform
            );


            storyPanel.SetActive(true);


            storyPanel.transform
                .SetAsLastSibling();
        }


        currentStoryScene =
            0;


        ShowStoryScene(
            currentStoryScene
        );


        PauseController.SetPause(true);


        Debug.Log(
            "CHAPTER 5: Weaver Story started."
        );
    }


    // =====================================================
    // NEXT STORY SCENE
    // =====================================================

    public void NextStoryScene()
    {
        if (storyScenes == null ||
            storyScenes.Length == 0)
        {
            return;
        }


        currentStoryScene++;


        if (currentStoryScene >=
            storyScenes.Length)
        {
            FinishWeaverStory();

            return;
        }


        ShowStoryScene(
            currentStoryScene
        );
    }


    // =====================================================
    // FINISH STORY
    // =====================================================

    public void FinishWeaverStory()
    {
        GameData data =
            GetData();


        if (!data.weavingStoryViewed)
        {
            data.weavingStoryViewed =
                true;


            SaveData(
                data
            );


            Debug.Log(
                "CHAPTER 5 STAR 2: Weaving Story completed."
            );
        }


        HideAllStoryScenes();


        if (storyPanel != null)
        {
            storyPanel.SetActive(false);
        }


        RefreshEverything();


        OpenChoices();
    }


    // =====================================================
    // SHOW STORY SCENE
    // =====================================================

    void ShowStoryScene(
        int index)
    {
        HideAllStoryScenes();


        if (storyScenes == null)
            return;


        if (index < 0 ||
            index >= storyScenes.Length)
        {
            return;
        }


        if (storyScenes[index] != null)
        {
            storyScenes[index]
                .SetActive(true);


            storyScenes[index]
                .transform
                .SetAsLastSibling();
        }


        Canvas.ForceUpdateCanvases();


        Debug.Log(
            "WEAVING STORY SCENE: " +
            (index + 1)
        );
    }


    // =====================================================
    // HIDE STORY SCENES
    // =====================================================

    void HideAllStoryScenes()
    {
        if (storyScenes == null)
            return;


        for (int i = 0;
             i < storyScenes.Length;
             i++)
        {
            if (storyScenes[i] != null)
            {
                storyScenes[i]
                    .SetActive(false);
            }
        }
    }


    // =====================================================
    // OPEN WEAVING QUIZ
    // =====================================================

    public void OpenWeavingQuiz()
    {
        GameData data =
            GetData();


        if (!data.weavingStoryViewed)
        {
            Debug.LogWarning(
                "CHAPTER 5: Finish Weaver Story first."
            );


            return;
        }


        if (choicesPanel != null)
        {
            choicesPanel.SetActive(false);
        }


        if (quizPanel != null)
        {
            ActivateParents(
                quizPanel.transform
            );


            quizPanel.SetActive(true);


            quizPanel.transform
                .SetAsLastSibling();
        }


        if (quizManager != null)
        {
            quizManager.BeginQuiz();
        }
        else
        {
            Debug.LogError(
                "CHAPTER 5: WeavingQuizManager missing."
            );
        }


        PauseController.SetPause(true);
    }


    // =====================================================
    // QUIZ PASSED
    // =====================================================

    public void OnQuizPassed()
    {
        GameData data =
            GetData();


        data.weavingQuizPassed =
            true;


        SaveData(
            data
        );


        if (quizPanel != null)
        {
            quizPanel.SetActive(false);
        }


        Debug.Log(
            "CHAPTER 5 STAR 3: Weaving Quiz passed."
        );


        RefreshEverything();


        OpenChoices();
    }


    // =====================================================
    // BROTHER DIALOGUE FINISHED
    // =====================================================

    public void OnBrotherDialogueFinished()
    {
        GameData data =
            GetData();


        data.weavingBrotherClueReceived =
            true;


        data.chapter5Completed =
            true;


        SaveData(
            data
        );


        RefreshEverything();


        PauseController.SetPause(false);


        Debug.Log(
            "CHAPTER 5 COMPLETE."
        );


        Debug.Log(
            "FINAL OBJECTIVE: Go to the Chinese Pier in Poblacion."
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
    // SAVE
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


    // =====================================================
    // ACTIVATE UI PARENTS
    // =====================================================

    void ActivateParents(
        Transform target)
    {
        if (target == null)
            return;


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


    // =====================================================
    // CLEANUP
    // =====================================================

    void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}