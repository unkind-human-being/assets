using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WeavingQuizManager : MonoBehaviour
{
    // =====================================================
    // UI
    // =====================================================

    [Header("Quiz UI")]

    public Image motionBackground;

    public GameObject questionPanel;

    public TMP_Text questionNumberText;

    public TMP_Text questionText;


    public Button answerA;

    public Button answerB;


    public TMP_Text answerAText;

    public TMP_Text answerBText;


    // =====================================================
    // WEAVING IMAGES
    // =====================================================

    [Header("Starting Image")]

    public Sprite normalWeavingSprite;


    [Header("Correct Weaving Motion")]

    [Tooltip(
        "1st weaving, 2nd weaving, 3rd weaving"
    )]
    public Sprite[] weavingSprites;


    [Header("Completed Weaving Motion")]

    [Tooltip(
        "1st done weaving, 2nd done weaving, 3rd done weaving"
    )]
    public Sprite[] doneWeavingSprites;


    [Header("Wrong Answer")]

    public Sprite failedWeavingSprite;


    // =====================================================
    // TIMING
    // =====================================================

    [Header("Timing")]

    public float weavingMotionTime =
        0.7f;


    public float completedMotionTime =
        0.7f;


    public float wrongMotionTime =
        0.8f;


    // =====================================================
    // STATE
    // =====================================================

    private int currentQuestion;

    private bool processing;

    private Sprite currentBackground;


    // =====================================================
    // START
    // =====================================================

    void Start()
    {
        if (answerAText == null &&
            answerA != null)
        {
            answerAText =
                answerA
                    .GetComponentInChildren<TMP_Text>();
        }


        if (answerBText == null &&
            answerB != null)
        {
            answerBText =
                answerB
                    .GetComponentInChildren<TMP_Text>();
        }


        if (answerA != null)
        {
            answerA.onClick
                .RemoveAllListeners();


            answerA.onClick
                .AddListener(
                    AnswerA
                );
        }


        if (answerB != null)
        {
            answerB.onClick
                .RemoveAllListeners();


            answerB.onClick
                .AddListener(
                    AnswerB
                );
        }
    }


    // =====================================================
    // BEGIN
    // =====================================================

    public void BeginQuiz()
    {
        currentQuestion =
            1;


        processing =
            false;


        currentBackground =
            normalWeavingSprite;


        SetBackground(
            currentBackground
        );


        ShowQuestion(
            1
        );


        Debug.Log(
            "WEAVING QUIZ STARTED."
        );
    }


    // =====================================================
    // QUESTIONS
    // =====================================================

    void ShowQuestion(
        int number)
    {
        currentQuestion =
            number;


        SetBackground(
            currentBackground
        );


        if (questionPanel != null)
        {
            questionPanel.SetActive(
                true
            );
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
                    "What material is traditionally used in Tepo weaving?";
            }


            if (answerAText != null)
            {
                answerAText.text =
                    "Pandan leaves";
            }


            if (answerBText != null)
            {
                answerBText.text =
                    "Plastic strips";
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
                    "What do the patterns of Tepo reflect?";
            }


            if (answerAText != null)
            {
                answerAText.text =
                    "Only decoration";
            }


            if (answerBText != null)
            {
                answerBText.text =
                    "Culture and creativity";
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
                    "Why do the weavers teach younger generations?";
            }


            if (answerAText != null)
            {
                answerAText.text =
                    "To keep their heritage alive";
            }


            if (answerBText != null)
            {
                answerBText.text =
                    "To stop making traditional mats";
            }
        }
    }


    // =====================================================
    // ANSWER A
    //
    // Q1 = A
    // Q3 = A
    // =====================================================

    void AnswerA()
    {
        if (processing)
            return;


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
    // Q2 = B
    // =====================================================

    void AnswerB()
    {
        if (processing)
            return;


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


        // ==========================================
        // SHOW WEAVING ACTION
        // ==========================================

        if (weavingSprites != null &&
            index >= 0 &&
            index < weavingSprites.Length)
        {
            SetBackground(
                weavingSprites[index]
            );
        }


        yield return
            new WaitForSecondsRealtime(
                weavingMotionTime
            );


        // ==========================================
        // SHOW COMPLETED STEP
        // ==========================================

        if (doneWeavingSprites != null &&
            index >= 0 &&
            index <
            doneWeavingSprites.Length)
        {
            currentBackground =
                doneWeavingSprites[index];


            SetBackground(
                currentBackground
            );
        }


        yield return
            new WaitForSecondsRealtime(
                completedMotionTime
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


        // Show failed weaving.
        if (failedWeavingSprite != null)
        {
            SetBackground(
                failedWeavingSprite
            );
        }


        yield return
            new WaitForSecondsRealtime(
                wrongMotionTime
            );


        // Return to last correct stage.
        SetBackground(
            currentBackground
        );


        processing =
            false;


        // Same question again.
        ShowQuestion(
            currentQuestion
        );
    }


    // =====================================================
    // COMPLETE
    // =====================================================

    void CompleteQuiz()
    {
        processing =
            false;


        if (questionPanel != null)
        {
            questionPanel.SetActive(
                false
            );
        }


        // Keep final finished weaving visible.
        SetBackground(
            currentBackground
        );


        Debug.Log(
            "WEAVING QUIZ COMPLETE."
        );


        if (Chapter5WeavingManager.Instance != null)
        {
            Chapter5WeavingManager.Instance
                .OnQuizPassed();
        }
    }


    // =====================================================
    // BACKGROUND
    // =====================================================

    void SetBackground(
        Sprite sprite)
    {
        if (motionBackground == null ||
            sprite == null)
        {
            return;
        }


        motionBackground.enabled =
            true;


        motionBackground.sprite =
            sprite;
    }
}