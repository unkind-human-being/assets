using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LepaQuizManager : MonoBehaviour
{
    // =====================================================
    // QUIZ UI
    // =====================================================

    [Header("Quiz UI")]

    public Image questionImage;

    public GameObject questionPanel;

    public TMP_Text questionNumberText;

    public TMP_Text questionText;

    public Button answerA;

    public Button answerB;

    public TMP_Text answerAText;

    public TMP_Text answerBText;


    // =====================================================
    // CARVING IMAGES
    // =====================================================

    [Header("Question Backgrounds")]

    [Tooltip(
        "0 = Question 1 carving image\n" +
        "1 = Question 2 carving image\n" +
        "2 = Question 3 carving image\n" +
        "3 = Question 4 carving image"
    )]
    public Sprite[] questionSprites;


    [Header("Wrong Answer Background")]

    public Sprite wrongAnswerSprite;


    // =====================================================
    // TIMING
    // =====================================================

    [Header("Timing")]

    public float correctImageTime = 0.8f;

    public float wrongImageTime = 1f;

    public float finalImageTime = 1.5f;


    // =====================================================
    // STATE
    // =====================================================

    private int currentQuestion = 1;

    private bool processingAnswer;

    private bool quizCompleted;


    // =====================================================
    // START
    // =====================================================

    void Start()
    {
        // Automatically find answer text if not assigned.
        if (answerAText == null &&
            answerA != null)
        {
            answerAText =
                answerA.GetComponentInChildren<TMP_Text>();
        }


        if (answerBText == null &&
            answerB != null)
        {
            answerBText =
                answerB.GetComponentInChildren<TMP_Text>();
        }


        // Use only the script listeners.
        if (answerA != null)
        {
            answerA.onClick.RemoveAllListeners();

            answerA.onClick.AddListener(
                AnswerA
            );
        }


        if (answerB != null)
        {
            answerB.onClick.RemoveAllListeners();

            answerB.onClick.AddListener(
                AnswerB
            );
        }
    }


    // =====================================================
    // BEGIN QUIZ
    // =====================================================

    public void BeginQuiz()
    {
        currentQuestion = 1;

        processingAnswer = false;

        quizCompleted = false;


        if (questionSprites == null ||
            questionSprites.Length < 4)
        {
            Debug.LogError(
                "Lepa Quiz needs 4 question background sprites."
            );

            return;
        }


        SetBackground(
            questionSprites[0]
        );


        ShowQuestion(
            1
        );


        Debug.Log(
            "LEPA CARVING QUIZ STARTED."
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


        if (answerA != null)
        {
            answerA.interactable =
                true;
        }


        if (answerB != null)
        {
            answerB.interactable =
                true;
        }


        // =================================================
        // QUESTION 1
        // =================================================

        if (questionNumber == 1)
        {
            if (questionNumberText != null)
            {
                questionNumberText.text =
                    "QUESTION 1";
            }


            if (questionText != null)
            {
                questionText.text =
                    "What is a Lepa?";
            }


            if (answerAText != null)
            {
                answerAText.text =
                    "A traditional boat used by the Sama Bajau";
            }


            if (answerBText != null)
            {
                answerBText.text =
                    "A farming tool";
            }
        }


        // =================================================
        // QUESTION 2
        // =================================================

        else if (questionNumber == 2)
        {
            if (questionNumberText != null)
            {
                questionNumberText.text =
                    "QUESTION 2";
            }


            if (questionText != null)
            {
                questionText.text =
                    "What did the Lepa represent to the Sama Bajau?";
            }


            if (answerAText != null)
            {
                answerAText.text =
                    "Only a boat used for decoration";
            }


            if (answerBText != null)
            {
                answerBText.text =
                    "Their home, heritage, and connection to the sea";
            }
        }


        // =================================================
        // QUESTION 3
        // =================================================

        else if (questionNumber == 3)
        {
            if (questionNumberText != null)
            {
                questionNumberText.text =
                    "QUESTION 3";
            }


            if (questionText != null)
            {
                questionText.text =
                    "How were traditional Lepa boats made?";
            }


            if (answerAText != null)
            {
                answerAText.text =
                    "Carefully built and carved by hand";
            }


            if (answerBText != null)
            {
                answerBText.text =
                    "Made entirely by machines";
            }
        }


        // =================================================
        // QUESTION 4
        // =================================================

        else if (questionNumber == 4)
        {
            if (questionNumberText != null)
            {
                questionNumberText.text =
                    "QUESTION 4";
            }


            if (questionText != null)
            {
                questionText.text =
                    "Why are Lepa carvings important?";
            }


            if (answerAText != null)
            {
                answerAText.text =
                    "They are only used to make the boat heavier";
            }


            if (answerBText != null)
            {
                answerBText.text =
                    "They show culture, tradition, and identity";
            }
        }
    }


    // =====================================================
    // ANSWER A
    // =====================================================

    void AnswerA()
    {
        if (processingAnswer ||
            quizCompleted)
        {
            return;
        }


        // Correct answers:
        //
        // Q1 = A
        // Q2 = B
        // Q3 = A
        // Q4 = B

        if (currentQuestion == 1 ||
            currentQuestion == 3)
        {
            StartCoroutine(
                ProcessCorrectAnswer()
            );
        }
        else
        {
            StartCoroutine(
                ProcessWrongAnswer()
            );
        }
    }


    // =====================================================
    // ANSWER B
    // =====================================================

    void AnswerB()
    {
        if (processingAnswer ||
            quizCompleted)
        {
            return;
        }


        // Correct answers:
        //
        // Q2 = B
        // Q4 = B

        if (currentQuestion == 2 ||
            currentQuestion == 4)
        {
            StartCoroutine(
                ProcessCorrectAnswer()
            );
        }
        else
        {
            StartCoroutine(
                ProcessWrongAnswer()
            );
        }
    }


    // =====================================================
    // CORRECT ANSWER
    // =====================================================

    IEnumerator ProcessCorrectAnswer()
    {
        processingAnswer =
            true;


        if (questionPanel != null)
        {
            questionPanel.SetActive(
                false
            );
        }


        // =================================================
        // QUESTION 1 CORRECT
        // =================================================

        if (currentQuestion == 1)
        {
            SetBackground(
                questionSprites[1]
            );


            yield return
                new WaitForSecondsRealtime(
                    correctImageTime
                );


            processingAnswer =
                false;


            ShowQuestion(
                2
            );


            yield break;
        }


        // =================================================
        // QUESTION 2 CORRECT
        // =================================================

        if (currentQuestion == 2)
        {
            SetBackground(
                questionSprites[2]
            );


            yield return
                new WaitForSecondsRealtime(
                    correctImageTime
                );


            processingAnswer =
                false;


            ShowQuestion(
                3
            );


            yield break;
        }


        // =================================================
        // QUESTION 3 CORRECT
        // =================================================

        if (currentQuestion == 3)
        {
            SetBackground(
                questionSprites[3]
            );


            yield return
                new WaitForSecondsRealtime(
                    correctImageTime
                );


            processingAnswer =
                false;


            ShowQuestion(
                4
            );


            yield break;
        }


        // =================================================
        // QUESTION 4 CORRECT
        // =================================================

        if (currentQuestion == 4)
        {
            // Keep the final carving image visible.
            SetBackground(
                questionSprites[3]
            );


            yield return
                new WaitForSecondsRealtime(
                    finalImageTime
                );


            CompleteQuiz();
        }
    }


    // =====================================================
    // WRONG ANSWER
    // =====================================================

    IEnumerator ProcessWrongAnswer()
    {
        processingAnswer =
            true;


        if (questionPanel != null)
        {
            questionPanel.SetActive(
                false
            );
        }


        // ==========================================
        // SHOW CARVING MISTAKE
        // ==========================================

        SetBackground(
            wrongAnswerSprite
        );


        Debug.Log(
            "LEPA CARVING: Wrong answer."
        );


        yield return
            new WaitForSecondsRealtime(
                wrongImageTime
            );


        // ==========================================
        // RETURN TO CURRENT QUESTION BACKGROUND
        // ==========================================

        int spriteIndex =
            currentQuestion - 1;


        if (spriteIndex >= 0 &&
            spriteIndex <
            questionSprites.Length)
        {
            SetBackground(
                questionSprites[
                    spriteIndex
                ]
            );
        }


        processingAnswer =
            false;


        // Same question again.
        ShowQuestion(
            currentQuestion
        );
    }


    // =====================================================
    // BACKGROUND
    // =====================================================

    void SetBackground(
        Sprite sprite)
    {
        if (questionImage == null)
            return;


        if (sprite == null)
            return;


        questionImage.sprite =
            sprite;
    }


    // =====================================================
    // QUIZ COMPLETE
    // =====================================================

    void CompleteQuiz()
    {
        if (quizCompleted)
            return;


        quizCompleted =
            true;


        processingAnswer =
            false;


        if (questionPanel != null)
        {
            questionPanel.SetActive(
                false
            );
        }


        Debug.Log(
            "LEPA CARVING QUIZ COMPLETE."
        );


        // ==========================================
        // CHAPTER 2 MANAGER
        //
        // Awards Quiz star,
        // saves progress,
        // closes quiz,
        // unlocks Brother button.
        // ==========================================

        if (Chapter2LepaManager.Instance != null)
        {
            Chapter2LepaManager.Instance
                .OnQuizPassed();
        }
        else
        {
            Debug.LogError(
                "Chapter2LepaManager.Instance is NULL."
            );
        }
    }
}