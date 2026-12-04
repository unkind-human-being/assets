using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Chapter4GabbangManager : MonoBehaviour
{
    public static Chapter4GabbangManager Instance;


    // =====================================================
    // CHAPTER 4 UI ROOT
    // =====================================================

    [Header("Chapter 4 UI Root")]

    [Tooltip(
        "Assign UI > Heritages > Gabbang. " +
        "Do NOT assign the NPC Gabbang parent."
    )]
    public GameObject chapter4UIRoot;


    // =====================================================
    // CHOICES
    // =====================================================

    [Header("Choices")]

    public GameObject choicesPanel;

    public Button tellAboutGabbangButton;

    public Button knowGabbangButton;

    public Button playGabbangButton;

    public Button brotherButton;

    public Button closeButton;


    // =====================================================
    // STORY
    // =====================================================

    [Header("Tell About Gabbang")]

    public GameObject storyPanel;

    public GabbangInstrumentPlayer storyInstrument;

    public TMP_Text storyText;

    public TMP_Text pressAnyText;

    [Tooltip(
        "Close button inside Gabbang Story. " +
        "It stays hidden until Story Part 3 is reached."
    )]
    public GameObject storyCloseButton;


    // =====================================================
    // QUIZ
    // =====================================================

    [Header("Know Gabbang Quiz")]

    public GameObject quizPanel;

    public GabbangQuizManager quizManager;


    // =====================================================
    // FREE PLAY
    // =====================================================

    [Header("Play Gabbang")]

    public GameObject freePlayPanel;

    public GabbangInstrumentPlayer freePlayInstrument;

    public TMP_Text freePlayStatusText;

    public int requiredFreePlayPresses = 8;


    // =====================================================
    // JOURNAL
    // =====================================================

    [Header("Journal")]

    public Chapter4JournalUI journalUI;


    // =====================================================
    // STATE
    // =====================================================

    private int storyPressCount;

    private int freePlayPressCount;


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


        if (storyPanel != null)
        {
            storyPanel.SetActive(false);
        }


        if (quizPanel != null)
        {
            quizPanel.SetActive(false);
        }


        if (freePlayPanel != null)
        {
            freePlayPanel.SetActive(false);
        }


        // Story Close begins hidden.
        if (storyCloseButton != null)
        {
            storyCloseButton.SetActive(false);
        }


        RefreshChoices();


        if (journalUI != null)
        {
            journalUI.RefreshJournal();
        }


        Debug.Log(
            "CHAPTER 4 GABBANG MANAGER READY."
        );
    }


    // =====================================================
    // FIRST NPC MEETING
    // =====================================================

    public void MarkGabbangGuideMet()
    {
        GameData data =
            GetData();


        if (!data.metGabbangGuide)
        {
            data.metGabbangGuide =
                true;


            SaveData(
                data
            );


            Debug.Log(
                "CHAPTER 4 STAR 1: Gabbang guide met."
            );
        }


        RefreshEverything();
    }


    public void OnFirstDialogueFinished()
    {
        MarkGabbangGuideMet();


        OpenChoices();


        Debug.Log(
            "CHAPTER 4: First Gabbang dialogue finished."
        );
    }


    // =====================================================
    // OPEN CHOICES
    // =====================================================

    public void OpenChoices()
    {
        UnsubscribeStory();

        UnsubscribeFreePlay();


        // ==========================================
        // HIDE OTHER CHAPTER 4 PANELS
        // ==========================================

        if (storyPanel != null)
        {
            storyPanel.SetActive(false);
        }


        if (quizPanel != null)
        {
            quizPanel.SetActive(false);
        }


        if (freePlayPanel != null)
        {
            freePlayPanel.SetActive(false);
        }


        // ==========================================
        // ACTIVATE CHAPTER 4 ROOT
        // ==========================================

        if (chapter4UIRoot != null)
        {
            chapter4UIRoot.SetActive(true);
        }
        else
        {
            Debug.LogWarning(
                "CHAPTER 4: Chapter 4 UI Root is not assigned."
            );
        }


        // ==========================================
        // SHOW CHOICES
        // ==========================================

        if (choicesPanel != null)
        {
            ActivateParents(
                choicesPanel.transform
            );


            choicesPanel.SetActive(true);


            choicesPanel.transform.localScale =
                Vector3.one;


            choicesPanel.transform
                .SetAsLastSibling();


            CanvasGroup group =
                choicesPanel.GetComponent<CanvasGroup>();


            if (group != null)
            {
                group.alpha = 1f;

                group.interactable = true;

                group.blocksRaycasts = true;
            }


            Canvas.ForceUpdateCanvases();


            Debug.Log(
                "[CHAPTER 4 CHOICES] activeSelf = " +
                choicesPanel.activeSelf +
                " | activeInHierarchy = " +
                choicesPanel.activeInHierarchy
            );
        }
        else
        {
            Debug.LogError(
                "CHAPTER 4: Choices Panel is NOT assigned!"
            );
        }


        RefreshChoices();


        PauseController.SetPause(true);


        Debug.Log(
            "CHAPTER 4: Choices opened."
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
            "CHAPTER 4: Choices closed."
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
        // TELL ABOUT GABBANG
        // ==========================================

        if (tellAboutGabbangButton != null)
        {
            tellAboutGabbangButton
                .gameObject
                .SetActive(
                    data.metGabbangGuide
                );
        }


        // ==========================================
        // KNOW GABBANG
        // ==========================================

        if (knowGabbangButton != null)
        {
            knowGabbangButton
                .gameObject
                .SetActive(
                    data.gabbangStoryViewed
                );
        }


        // ==========================================
        // PLAY GABBANG
        // ==========================================

        if (playGabbangButton != null)
        {
            playGabbangButton
                .gameObject
                .SetActive(
                    data.gabbangQuizPassed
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
                    data.gabbangFreePlayDone
                );
        }


        Debug.Log(
            "[CHAPTER 4 BUTTONS] " +
            "Meet=" +
            data.metGabbangGuide +
            " | Story=" +
            data.gabbangStoryViewed +
            " | Quiz=" +
            data.gabbangQuizPassed +
            " | Play=" +
            data.gabbangFreePlayDone
        );
    }


    // =====================================================
    // OPEN GABBANG STORY
    // =====================================================

    public void OpenGabbangStory()
    {
        if (choicesPanel != null)
        {
            choicesPanel.SetActive(false);
        }


        // ==========================================
        // SHOW STORY PANEL
        // ==========================================

        if (storyPanel != null)
        {
            ActivateParents(
                storyPanel.transform
            );


            storyPanel.SetActive(true);


            storyPanel.transform
                .SetAsLastSibling();
        }


        // ==========================================
        // RESET STORY
        // ==========================================

        storyPressCount = 0;


        if (storyText != null)
        {
            storyText.text = "";
        }


        if (pressAnyText != null)
        {
            pressAnyText.text =
                "PRESS ANY GABBANG KEY";
        }


        // ==========================================
        // CLOSE HIDDEN UNTIL THIRD PRESS
        // ==========================================

        if (storyCloseButton != null)
        {
            storyCloseButton.SetActive(false);
        }


        // ==========================================
        // ENABLE STORY INSTRUMENT
        // ==========================================

        if (storyInstrument != null)
        {
            storyInstrument.ShowNormal();


            // Prevent duplicate subscriptions.
            storyInstrument.KeyPressed -=
                OnStoryKeyPressed;


            storyInstrument.KeyPressed +=
                OnStoryKeyPressed;
        }
        else
        {
            Debug.LogError(
                "CHAPTER 4: Story Instrument is missing."
            );
        }


        PauseController.SetPause(true);


        Debug.Log(
            "CHAPTER 4: Gabbang story opened."
        );
    }


    // =====================================================
    // STORY KEY PRESSED
    // =====================================================

    void OnStoryKeyPressed(
        int key)
    {
        // Story already completed.
        if (storyPressCount >= 3)
        {
            return;
        }


        storyPressCount++;


        // ==========================================
        // FIRST PRESS
        // ==========================================

        if (storyPressCount == 1)
        {
            if (storyText != null)
            {
                storyText.text =
                    "The Gabbang is a traditional bamboo xylophone from the Sulu Archipelago. " +
                    "Its bamboo keys are struck to create bright and rhythmic sounds.";
            }


            if (pressAnyText != null)
            {
                pressAnyText.text =
                    "PRESS ANY KEY AGAIN";
            }


            Debug.Log(
                "GABBANG STORY: Part 1"
            );
        }


        // ==========================================
        // SECOND PRESS
        // ==========================================

        else if (storyPressCount == 2)
        {
            if (storyText != null)
            {
                storyText.text =
                    "The Gabbang has long been used for music and entertainment. " +
                    "Its sound can accompany songs, dances, and gatherings in the community.";
            }


            if (pressAnyText != null)
            {
                pressAnyText.text =
                    "PRESS ONE MORE KEY";
            }


            Debug.Log(
                "GABBANG STORY: Part 2"
            );
        }


        // ==========================================
        // THIRD PRESS
        // ==========================================

        else if (storyPressCount == 3)
        {
            if (storyText != null)
            {
                storyText.text =
                    "The tradition continues through local musicians and craftsmen. " +
                    "In Bongao, master makers such as Hadji Elingan Jama helped preserve the knowledge of making and playing the Gabbang.";
            }


            if (pressAnyText != null)
            {
                pressAnyText.text =
                    "STORY COMPLETE";
            }


            // ==========================================
            // SAVE STORY
            // ==========================================

            MarkStoryComplete();


            // ==========================================
            // STOP STORY KEYS FROM ADVANCING
            // ==========================================

            UnsubscribeStory();


            // ==========================================
            // SHOW CLOSE BUTTON
            // ==========================================

            if (storyCloseButton != null)
            {
                storyCloseButton.SetActive(true);


                storyCloseButton.transform
                    .SetAsLastSibling();
            }
            else
            {
                Debug.LogWarning(
                    "CHAPTER 4: Story Close Button is not assigned."
                );
            }


            Canvas.ForceUpdateCanvases();


            Debug.Log(
                "GABBANG STORY: COMPLETE - Close button unlocked."
            );
        }
    }


    // =====================================================
    // STORY COMPLETE
    // =====================================================

    void MarkStoryComplete()
    {
        GameData data =
            GetData();


        if (!data.gabbangStoryViewed)
        {
            data.gabbangStoryViewed =
                true;


            SaveData(
                data
            );


            Debug.Log(
                "CHAPTER 4 STAR 2: Gabbang Story completed."
            );
        }


        RefreshEverything();
    }


    // =====================================================
    // CLOSE STORY
    // =====================================================

    public void CloseGabbangStory()
    {
        UnsubscribeStory();


        if (storyPanel != null)
        {
            storyPanel.SetActive(false);
        }


        // Hide close again ready for next replay.
        if (storyCloseButton != null)
        {
            storyCloseButton.SetActive(false);
        }


        OpenChoices();


        Debug.Log(
            "CHAPTER 4: Gabbang story closed."
        );
    }


    // =====================================================
    // UNSUBSCRIBE STORY
    // =====================================================

    void UnsubscribeStory()
    {
        if (storyInstrument != null)
        {
            storyInstrument.KeyPressed -=
                OnStoryKeyPressed;
        }
    }


    // =====================================================
    // OPEN GABBANG QUIZ
    // =====================================================

    public void OpenGabbangQuiz()
    {
        GameData data =
            GetData();


        // Story must be completed first.
        if (!data.gabbangStoryViewed)
        {
            Debug.LogWarning(
                "CHAPTER 4: Finish Gabbang Story first."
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
                "CHAPTER 4: Gabbang Quiz Manager is missing."
            );
        }


        PauseController.SetPause(true);


        Debug.Log(
            "CHAPTER 4: Gabbang Quiz opened."
        );
    }


    // =====================================================
    // QUIZ PASSED
    // =====================================================

    public void OnQuizPassed()
    {
        GameData data =
            GetData();


        data.gabbangQuizPassed =
            true;


        SaveData(
            data
        );


        if (quizPanel != null)
        {
            quizPanel.SetActive(false);
        }


        Debug.Log(
            "CHAPTER 4 STAR 3: Gabbang Quiz passed."
        );


        RefreshEverything();


        OpenChoices();
    }


    // =====================================================
    // OPEN FREE PLAY
    // =====================================================

    public void OpenFreePlay()
    {
        GameData data =
            GetData();


        if (!data.gabbangQuizPassed)
        {
            Debug.LogWarning(
                "CHAPTER 4: Pass the Gabbang Quiz first."
            );


            return;
        }


        if (choicesPanel != null)
        {
            choicesPanel.SetActive(false);
        }


        if (freePlayPanel != null)
        {
            ActivateParents(
                freePlayPanel.transform
            );


            freePlayPanel.SetActive(true);


            freePlayPanel.transform
                .SetAsLastSibling();
        }


        freePlayPressCount = 0;


        if (freePlayStatusText != null)
        {
            freePlayStatusText.text =
                "PLAY THE GABBANG";
        }


        if (freePlayInstrument != null)
        {
            freePlayInstrument.ShowNormal();


            freePlayInstrument.KeyPressed -=
                OnFreePlayKeyPressed;


            freePlayInstrument.KeyPressed +=
                OnFreePlayKeyPressed;
        }
        else
        {
            Debug.LogError(
                "CHAPTER 4: Free Play Instrument is missing."
            );
        }


        PauseController.SetPause(true);


        Debug.Log(
            "CHAPTER 4: Free Play opened."
        );
    }


    // =====================================================
    // FREE PLAY KEY
    // =====================================================

    void OnFreePlayKeyPressed(
        int key)
    {
        GameData data =
            GetData();


        if (data.gabbangFreePlayDone)
        {
            if (freePlayStatusText != null)
            {
                freePlayStatusText.text =
                    "GABBANG PLAY COMPLETE";
            }


            return;
        }


        freePlayPressCount++;


        if (freePlayStatusText != null)
        {
            freePlayStatusText.text =
                "NOTES PLAYED: " +
                freePlayPressCount +
                " / " +
                requiredFreePlayPresses;
        }


        if (freePlayPressCount >=
            requiredFreePlayPresses)
        {
            data.gabbangFreePlayDone =
                true;


            SaveData(
                data
            );


            if (freePlayStatusText != null)
            {
                freePlayStatusText.text =
                    "GREAT! YOU PLAYED THE GABBANG.";
            }


            Debug.Log(
                "CHAPTER 4 STAR 4: Gabbang played."
            );


            RefreshEverything();
        }
    }


    // =====================================================
    // CLOSE FREE PLAY
    // =====================================================

    public void CloseFreePlay()
    {
        UnsubscribeFreePlay();


        if (freePlayPanel != null)
        {
            freePlayPanel.SetActive(false);
        }


        OpenChoices();
    }


    // =====================================================
    // UNSUBSCRIBE FREE PLAY
    // =====================================================

    void UnsubscribeFreePlay()
    {
        if (freePlayInstrument != null)
        {
            freePlayInstrument.KeyPressed -=
                OnFreePlayKeyPressed;
        }
    }


    // =====================================================
    // BROTHER
    // =====================================================

    public void OnBrotherDialogueFinished()
    {
        GameData data =
            GetData();


        data.gabbangBrotherClueReceived =
            true;


        data.chapter4Completed =
            true;


        SaveData(
            data
        );


        RefreshEverything();


        PauseController.SetPause(false);


        Debug.Log(
            "CHAPTER 4 COMPLETE."
        );


        Debug.Log(
            "NEXT OBJECTIVE: Find the weaving area."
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
            journalUI.RefreshJournal();
        }
    }


    // =====================================================
    // LOAD DATA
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
        SaveSystem.SaveGame(
            data
        );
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
            Canvas canvas =
                current.GetComponent<Canvas>();


            current.gameObject.SetActive(
                true
            );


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
        UnsubscribeStory();


        UnsubscribeFreePlay();


        if (Instance == this)
        {
            Instance = null;
        }
    }
}