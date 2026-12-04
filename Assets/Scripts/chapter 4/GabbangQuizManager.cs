using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GabbangQuizManager : MonoBehaviour
{
    [Header("Quiz UI")]

    public Image gabbangImage;

    public Sprite normalSprite;

    public Sprite[] correctPressedSprites;


    public GameObject questionPanel;

    public TMP_Text questionNumberText;

    public TMP_Text questionText;

    public Button answerA;

    public Button answerB;

    public TMP_Text answerAText;

    public TMP_Text answerBText;

    public TMP_Text feedbackText;


    [Header("Timing")]

    public float pressedTime =
        0.8f;


    private int currentQuestion;

    private bool processing;


    // =====================================================
    // START
    // =====================================================

    void Start()
    {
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


        ShowNormal();


        ShowQuestion(
            1
        );
    }


    // =====================================================
    // QUESTION
    // =====================================================

    void ShowQuestion(
        int number)
    {
        currentQuestion =
            number;


        ShowNormal();


        if (questionPanel != null)
        {
            questionPanel.SetActive(
                true
            );
        }


        if (feedbackText != null)
        {
            feedbackText.text =
                "";
        }


        if (number == 1)
        {
            questionNumberText.text =
                "QUESTION 1";


            questionText.text =
                "What kind of instrument is the Gabbang?";


            answerAText.text =
                "A bamboo xylophone";


            answerBText.text =
                "A brass gong";
        }


        else if (number == 2)
        {
            questionNumberText.text =
                "QUESTION 2";


            questionText.text =
                "How has the Gabbang traditionally been used?";


            answerAText.text =
                "Only for religious ceremonies";


            answerBText.text =
                "For music, singing, and entertainment";
        }


        else if (number == 3)
        {
            questionNumberText.text =
                "QUESTION 3";


            questionText.text =
                "Who helps keep the Gabbang tradition alive?";


            answerAText.text =
                "Local musicians and master makers";


            answerBText.text =
                "Only modern factories";
        }
    }


    // =====================================================
    // ANSWERS
    // =====================================================

    void AnswerA()
    {
        if (processing)
            return;


        if (currentQuestion == 1 ||
            currentQuestion == 3)
        {
            StartCoroutine(
                Correct()
            );
        }
        else
        {
            StartCoroutine(
                Wrong()
            );
        }
    }


    void AnswerB()
    {
        if (processing)
            return;


        if (currentQuestion == 2)
        {
            StartCoroutine(
                Correct()
            );
        }
        else
        {
            StartCoroutine(
                Wrong()
            );
        }
    }


    // =====================================================
    // CORRECT
    // =====================================================

    IEnumerator Correct()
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


        if (gabbangImage != null &&
            correctPressedSprites != null &&
            index <
            correctPressedSprites.Length)
        {
            gabbangImage.sprite =
                correctPressedSprites[index];
        }


        yield return
            new WaitForSecondsRealtime(
                pressedTime
            );


        if (currentQuestion >= 3)
        {
            if (Chapter4GabbangManager.Instance != null)
            {
                Chapter4GabbangManager.Instance
                    .OnQuizPassed();
            }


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

    IEnumerator Wrong()
    {
        processing =
            true;


        if (feedbackText != null)
        {
            feedbackText.text =
                "TRY AGAIN";
        }


        yield return
            new WaitForSecondsRealtime(
                0.8f
            );


        if (feedbackText != null)
        {
            feedbackText.text =
                "";
        }


        processing =
            false;
    }


    void ShowNormal()
    {
        if (gabbangImage != null &&
            normalSprite != null)
        {
            gabbangImage.sprite =
                normalSprite;
        }
    }
}