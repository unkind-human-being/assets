using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LighthouseRepairQuiz : MonoBehaviour
{
    // =====================================================
    // TRIGGER
    // =====================================================

    [Header("Trigger")]

    public OldManWrenchSequence oldManWrenchSequence;


    // =====================================================
    // POST REPAIR DIALOGUE
    // =====================================================

    [Header("Post Repair Dialogue")]

    public NPC oldManNPC;

    [Tooltip("Assign Parola_After_Repair here.")]
    public NPCdialog postRepairDialogue;

    public float postRepairDialogueDelay =
        0.3f;


    // =====================================================
    // REPAIR UI
    // =====================================================

    [Header("Repair UI")]

    public GameObject repairQuizRoot;

    public Image repairBackground;

    public GameObject questionPanel;


    // =====================================================
    // QUESTION UI
    // =====================================================

    [Header("Question UI")]

    public TMP_Text questionNumberText;

    public TMP_Text questionText;

    public Button answerAButton;

    public Button answerBButton;

    public TMP_Text answerAText;

    public TMP_Text answerBText;


    // =====================================================
    // REPAIR IMAGES
    // =====================================================

    [Header("Repair Scene Images")]

    public Sprite scene1BoltOnly;

    public Sprite scene2PutNut;

    public Sprite scene2PutNutSlipped;

    public Sprite scene2Success;

    public Sprite scene3Wrenching0;

    public Sprite scene3Wrenching0Slipped;

    public Sprite scene4Wrenching40;

    public Sprite scene4Wrenching40Slipped;

    public Sprite scene5Complete;


    // =====================================================
    // TIMING
    // =====================================================

    [Header("Timing")]

    public float actionImageTime =
        0.8f;

    public float successImageTime =
        0.8f;

    public float wrongImageTime =
        0.8f;

    public float completeImageTime =
        2f;


    // =====================================================
    // STATE
    // =====================================================

    private int currentQuestion = 1;

    private bool quizStarted;

    private bool processingAnswer;

    private bool repairCompleted;

    private bool postRepairDialogueStarted;

    private bool postRepairDialogueCompleted;


    // =====================================================
    // PUBLIC
    // =====================================================

    public bool RepairCompleted
    {
        get
        {
            return repairCompleted;
        }
    }


    public bool PostRepairDialogueCompleted
    {
        get
        {
            return postRepairDialogueCompleted;
        }
    }


    // =====================================================
    // START
    // =====================================================

    void Start()
    {
        if (repairQuizRoot != null)
        {
            repairQuizRoot.SetActive(
                false
            );
        }


        if (answerAButton != null)
        {
            answerAButton.onClick.AddListener(
                AnswerA
            );
        }


        if (answerBButton != null)
        {
            answerBButton.onClick.AddListener(
                AnswerB
            );
        }
    }


    // =====================================================
    // UPDATE
    // =====================================================

    void Update()
    {
        // ==========================================
        // START LIGHTHOUSE REPAIR QUIZ
        // ==========================================

        if (!quizStarted &&
            oldManWrenchSequence != null &&
            oldManWrenchSequence.RepairQuizReady)
        {
            StartRepairQuiz();
        }


        // ==========================================
        // WAIT FOR PAROLA_AFTER_REPAIR
        // TO COMPLETELY FINISH
        // ==========================================

        if (postRepairDialogueStarted &&
            !postRepairDialogueCompleted &&
            oldManNPC != null &&
            postRepairDialogue != null)
        {
            bool dialogueFinished =
                !oldManNPC.IsDialogActive &&
                oldManNPC.LastCompletedDialogue ==
                postRepairDialogue;


            if (dialogueFinished)
            {
                postRepairDialogueCompleted = true;


                Debug.Log(
                    "PAROLA AFTER-REPAIR DIALOGUE COMPLETE."
                );


                Debug.Log(
                    "CLUE FOUND: Brother went to the Main Docks."
                );


                Debug.Log(
                    "NEW OBJECTIVE: Go to the Main Docks."
                );


                // ======================================
                // NOW SHOW CONGRATULATIONS
                // ======================================

                if (LighthouseQuizPassPopup.Instance != null)
                {
                    LighthouseQuizPassPopup.Instance
                        .ShowPassPopup();


                    Debug.Log(
                        "Showing Lighthouse History congratulations popup."
                    );
                }
                else
                {
                    Debug.LogWarning(
                        "LighthouseQuizPassPopup.Instance is NULL."
                    );
                }
            }
        }
    }


    // =====================================================
    // START QUIZ
    // =====================================================

    public void StartRepairQuiz()
    {
        if (quizStarted)
            return;


        quizStarted = true;

        currentQuestion = 1;

        processingAnswer = false;


        PauseController.SetPause(
            true
        );


        if (repairQuizRoot != null)
        {
            repairQuizRoot.SetActive(
                true
            );
        }


        SetBackground(
            scene1BoltOnly
        );


        ShowQuestion(
            1
        );


        Debug.Log(
            "LIGHTHOUSE REPAIR QUIZ STARTED."
        );
    }


    // =====================================================
    // SHOW QUESTION
    // =====================================================

    void ShowQuestion(
        int questionNumber)
    {
        currentQuestion =
            questionNumber;


        if (questionPanel != null)
        {
            questionPanel.SetActive(
                true
            );
        }


        if (answerAButton != null)
        {
            answerAButton.interactable =
                true;
        }


        if (answerBButton != null)
        {
            answerBButton.interactable =
                true;
        }


        // ==========================================
        // QUESTION 1
        // ==========================================

        if (questionNumber == 1)
        {
            questionNumberText.text =
                "QUESTION 1";


            questionText.text =
                "When did the Philippines come under American control?";


            answerAText.text =
                "1898–1946";


            answerBText.text =
                "1890–1950";
        }


        // ==========================================
        // QUESTION 2
        // ==========================================

        else if (questionNumber == 2)
        {
            questionNumberText.text =
                "QUESTION 2";


            questionText.text =
                "Why were infrastructure projects like lighthouses developed?";


            answerAText.text =
                "To support navigation, trade, and governance";


            answerBText.text =
                "To support farming and mining";
        }


        // ==========================================
        // QUESTION 3
        // ==========================================

        else if (questionNumber == 3)
        {
            questionNumberText.text =
                "QUESTION 3";


            questionText.text =
                "Why is Parola Lighthouse important today?";


            answerAText.text =
                "It is part of Bongao's historical heritage";


            answerBText.text =
                "It is only a decoration";
        }
    }


    // =====================================================
    // ANSWERS
    // =====================================================

    void AnswerA()
    {
        if (processingAnswer)
            return;


        // A is correct for all three.
        StartCoroutine(
            ProcessCorrectAnswer()
        );
    }


    void AnswerB()
    {
        if (processingAnswer)
            return;


        StartCoroutine(
            ProcessWrongAnswer()
        );
    }


    // =====================================================
    // CORRECT
    // =====================================================

    IEnumerator ProcessCorrectAnswer()
    {
        processingAnswer = true;


        if (questionPanel != null)
        {
            questionPanel.SetActive(
                false
            );
        }


        // ==========================================
        // QUESTION 1
        // ==========================================

        if (currentQuestion == 1)
        {
            SetBackground(
                scene2PutNut
            );


            yield return
                new WaitForSecondsRealtime(
                    actionImageTime
                );


            SetBackground(
                scene2Success
            );


            yield return
                new WaitForSecondsRealtime(
                    successImageTime
                );


            processingAnswer = false;


            ShowQuestion(
                2
            );


            yield break;
        }


        // ==========================================
        // QUESTION 2
        // ==========================================

        if (currentQuestion == 2)
        {
            SetBackground(
                scene3Wrenching0
            );


            yield return
                new WaitForSecondsRealtime(
                    actionImageTime
                );


            processingAnswer = false;


            ShowQuestion(
                3
            );


            yield break;
        }


        // ==========================================
        // QUESTION 3
        // ==========================================

        if (currentQuestion == 3)
        {
            SetBackground(
                scene4Wrenching40
            );


            yield return
                new WaitForSecondsRealtime(
                    actionImageTime
                );


            SetBackground(
                scene5Complete
            );


            Debug.Log(
                "REPAIR: 3 / 3"
            );


            yield return
                new WaitForSecondsRealtime(
                    completeImageTime
                );


            yield return
                StartCoroutine(
                    CompleteRepairSequence()
                );
        }
    }


    // =====================================================
    // WRONG
    // =====================================================

    IEnumerator ProcessWrongAnswer()
    {
        processingAnswer = true;


        if (questionPanel != null)
        {
            questionPanel.SetActive(
                false
            );
        }


        // ==========================================
        // QUESTION 1 WRONG
        // ==========================================

        if (currentQuestion == 1)
        {
            SetBackground(
                scene2PutNutSlipped
            );


            yield return
                new WaitForSecondsRealtime(
                    wrongImageTime
                );


            SetBackground(
                scene1BoltOnly
            );


            processingAnswer = false;


            ShowQuestion(
                1
            );


            yield break;
        }


        // ==========================================
        // QUESTION 2 WRONG
        // ==========================================

        if (currentQuestion == 2)
        {
            SetBackground(
                scene3Wrenching0Slipped
            );


            yield return
                new WaitForSecondsRealtime(
                    wrongImageTime
                );


            SetBackground(
                scene2Success
            );


            processingAnswer = false;


            ShowQuestion(
                2
            );


            yield break;
        }


        // ==========================================
        // QUESTION 3 WRONG
        // ==========================================

        if (currentQuestion == 3)
        {
            SetBackground(
                scene4Wrenching40Slipped
            );


            yield return
                new WaitForSecondsRealtime(
                    wrongImageTime
                );


            SetBackground(
                scene3Wrenching0
            );


            processingAnswer = false;


            ShowQuestion(
                3
            );
        }
    }


    // =====================================================
    // BACKGROUND
    // =====================================================

    void SetBackground(
        Sprite newSprite)
    {
        if (repairBackground == null)
            return;


        repairBackground.sprite =
            newSprite;
    }


    // =====================================================
    // COMPLETE REPAIR
    // =====================================================

    IEnumerator CompleteRepairSequence()
    {
        if (repairCompleted)
            yield break;


        repairCompleted = true;

        processingAnswer = false;


        // ==========================================
        // JOURNAL:
        // LIGHTHOUSE QUIZ STAR
        // ==========================================

        if (QuestManager.Instance != null)
        {
            QuestManager.Instance
                .CompleteLighthouseHistoryQuiz();


            Debug.Log(
                "[JOURNAL] Lighthouse Quiz star awarded."
            );
        }
        else
        {
            Debug.LogWarning(
                "[JOURNAL] QuestManager.Instance is NULL."
            );
        }


        Debug.Log(
            "PAROLA LIGHTHOUSE REPAIR COMPLETE."
        );


        // ==========================================
        // CLOSE REPAIR UI
        // ==========================================

        if (repairQuizRoot != null)
        {
            repairQuizRoot.SetActive(
                false
            );
        }


        // ==========================================
        // RETURN GAMEPLAY
        // ==========================================

        PauseController.SetPause(
            false
        );


        yield return
            new WaitForSecondsRealtime(
                postRepairDialogueDelay
            );


        // ==========================================
        // AFTER-REPAIR DIALOGUE
        // ==========================================

        if (oldManNPC != null &&
            postRepairDialogue != null)
        {
            oldManNPC.PlayScriptedDialogue(
                postRepairDialogue
            );


            postRepairDialogueStarted =
                true;


            Debug.Log(
                "Starting Parola_After_Repair dialogue."
            );
        }
        else
        {
            Debug.LogError(
                "POST REPAIR DIALOGUE FAILED: " +
                "Old Man NPC or Parola_After_Repair is missing."
            );
        }


        // ==========================================
        // SAVE
        // ==========================================

        if (AutoSaveManager.Instance != null)
        {
            AutoSaveManager.Instance
                .SaveGame();
        }
    }
}