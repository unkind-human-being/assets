using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KutaQuizManager : MonoBehaviour
{
    // =====================================================
    // UI
    // =====================================================

    [Header("Quiz UI")]

    public Image motionImage;

    public GameObject questionPanel;

    public TMP_Text questionNumberText;

    public TMP_Text questionText;

    public Button answerA;

    public Button answerB;

    public TMP_Text answerAText;

    public TMP_Text answerBText;


    // =====================================================
    // MOTIONS
    // =====================================================

    [Header("Correct Fill Motions")]

    public Sprite[] correctSprites;


    [Header("Wrong Fill Motions")]

    public Sprite[] wrongSprites;


    // =====================================================
    // STARTING BACKGROUND
    // =====================================================

    [Header("Starting Wall")]

    [Tooltip(
        "Optional. If empty, the current MotionImage sprite is used."
    )]
    public Sprite startingWallSprite;


    // =====================================================
    // TIMING
    // =====================================================

    [Header("Timing")]

    public float correctDisplayTime = 1f;

    public float wrongDisplayTime = 1f;


    // =====================================================
    // STATE
    // =====================================================

    private int currentQuestion = 1;

    private bool processing;

    private bool completed;

    private Sprite currentWallSprite;


    // =====================================================
    // START
    // =====================================================

    void Start()
    {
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
        currentQuestion =
            1;


        processing =
            false;


        completed =
            false;


        // ==========================================
        // GET STARTING WALL
        // ==========================================

        if (startingWallSprite != null)
        {
            currentWallSprite =
                startingWallSprite;
        }
        else if (motionImage != null)
        {
            currentWallSprite =
                motionImage.sprite;
        }


        if (motionImage != null)
        {
            motionImage.enabled =
                true;


            if (currentWallSprite != null)
            {
                motionImage.sprite =
                    currentWallSprite;
            }
        }


        ShowQuestion(
            1
        );


        Debug.Log(
            "KUTA KASTILA QUIZ STARTED."
        );
    }


    // =====================================================
    // SHOW QUESTION
    // =====================================================

    void ShowQuestion(
        int number)
    {
        currentQuestion =
            number;


        // ==========================================
        // KEEP WALL VISIBLE
        // ==========================================

        if (motionImage != null)
        {
            motionImage.enabled =
                true;


            if (currentWallSprite != null)
            {
                motionImage.sprite =
                    currentWallSprite;
            }
        }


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


        // ==========================================
        // QUESTION 1
        // ==========================================

        if (number == 1)
        {
            if (questionNumberText != null)
            {
                questionNumberText.text =
                    "QUESTION 1";
            }


            if (questionText != null)
            {
                questionText.text =
                    "What is Kuta Kastila?";
            }


            if (answerAText != null)
            {
                answerAText.text =
                    "A Spanish-era fort or garrison in Bongao";
            }


            if (answerBText != null)
            {
                answerBText.text =
                    "A modern shopping market";
            }
        }


        // ==========================================
        // QUESTION 2
        // ==========================================

        else if (number == 2)
        {
            if (questionNumberText != null)
            {
                questionNumberText.text =
                    "QUESTION 2";
            }


            if (questionText != null)
            {
                questionText.text =
                    "What was described in old sketches of the fort?";
            }


            if (answerAText != null)
            {
                answerAText.text =
                    "Glass towers and elevators";
            }


            if (answerBText != null)
            {
                answerBText.text =
                    "High walls with peepholes for firearms";
            }
        }


        // ==========================================
        // QUESTION 3
        // ==========================================

        else if (number == 3)
        {
            if (questionNumberText != null)
            {
                questionNumberText.text =
                    "QUESTION 3";
            }


            if (questionText != null)
            {
                questionText.text =
                    "Why is Kuta Kastila important today?";
            }


            if (answerAText != null)
            {
                answerAText.text =
                    "It is part of Bongao's history and heritage";
            }


            if (answerBText != null)
            {
                answerBText.text =
                    "It was built as a modern warehouse";
            }
        }
    }


    // =====================================================
    // ANSWER A
    //
    // Correct:
    // Q1
    // Q3
    // =====================================================

    void AnswerA()
    {
        if (processing ||
            completed)
        {
            return;
        }


        if (currentQuestion == 1 ||
            currentQuestion == 3)
        {
            StartCoroutine(
                CorrectAnswer()
            );
        }
        else
        {
            StartCoroutine(
                WrongAnswer()
            );
        }
    }


    // =====================================================
    // ANSWER B
    //
    // Correct:
    // Q2
    // =====================================================

    void AnswerB()
    {
        if (processing ||
            completed)
        {
            return;
        }


        if (currentQuestion == 2)
        {
            StartCoroutine(
                CorrectAnswer()
            );
        }
        else
        {
            StartCoroutine(
                WrongAnswer()
            );
        }
    }


    // =====================================================
    // CORRECT
    // =====================================================

    IEnumerator CorrectAnswer()
    {
        processing =
            true;


        if (questionPanel != null)
        {
            questionPanel.SetActive(
                false
            );
        }


        int index =
            currentQuestion - 1;


        if (motionImage != null &&
            correctSprites != null &&
            index >= 0 &&
            index < correctSprites.Length &&
            correctSprites[index] != null)
        {
            motionImage.enabled =
                true;


            motionImage.sprite =
                correctSprites[index];


            // IMPORTANT:
            // Correct repair becomes the new
            // permanent background.
            currentWallSprite =
                correctSprites[index];
        }


        yield return
            new WaitForSecondsRealtime(
                correctDisplayTime
            );


        // ==========================================
        // FINAL QUESTION
        // ==========================================

        if (currentQuestion >= 3)
        {
            CompleteQuiz();

            yield break;
        }


        currentQuestion++;


        processing =
            false;


        ShowQuestion(
            currentQuestion
        );
    }


    // =====================================================
    // WRONG
    // =====================================================

    IEnumerator WrongAnswer()
    {
        processing =
            true;


        if (questionPanel != null)
        {
            questionPanel.SetActive(
                false
            );
        }


        int index =
            currentQuestion - 1;


        // ==========================================
        // TEMPORARILY SHOW WRONG FILL
        // ==========================================

        if (motionImage != null &&
            wrongSprites != null &&
            index >= 0 &&
            index < wrongSprites.Length &&
            wrongSprites[index] != null)
        {
            motionImage.enabled =
                true;


            motionImage.sprite =
                wrongSprites[index];
        }


        yield return
            new WaitForSecondsRealtime(
                wrongDisplayTime
            );


        // ==========================================
        // RETURN TO LAST CORRECT WALL
        // ==========================================

        if (motionImage != null)
        {
            motionImage.enabled =
                true;


            if (currentWallSprite != null)
            {
                motionImage.sprite =
                    currentWallSprite;
            }
        }


        processing =
            false;


        // Same question.
        ShowQuestion(
            currentQuestion
        );
    }


    // =====================================================
    // COMPLETE QUIZ
    // =====================================================

    void CompleteQuiz()
    {
        if (completed)
            return;


        completed =
            true;


        processing =
            false;


        if (questionPanel != null)
        {
            questionPanel.SetActive(
                false
            );
        }


        // Keep final repaired wall visible.
        if (motionImage != null)
        {
            motionImage.enabled =
                true;
        }


        Debug.Log(
            "KUTA KASTILA QUIZ COMPLETE."
        );


        if (Chapter3KutaManager.Instance != null)
        {
            Chapter3KutaManager.Instance
                .OnQuizPassed();
        }
    }
}