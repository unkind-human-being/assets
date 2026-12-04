using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class QuizManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject quizPanel;
    public TMP_Text questionText;
    public Button[] choiceButtons;

    private int currentQuestionIndex = 0;
    private int score = 0;

    private string[] questions =
    {
        "What is Bud Bongao known for?",
        "Why is Bud Bongao important?",
        "What should the player unlock after learning about Bud Bongao?"
    };

    private string[,] choices =
    {
        { "Shopping mall", "Cultural and natural landmark", "Hospital", "Airport" },
        { "It represents local identity and heritage", "It is a train station", "It is a private resort", "It is a cinema" },
        { "Weapon", "Racing car", "Heritage Journal entry", "Online account" }
    };

    private int[] correctAnswers = { 1, 0, 2 };

    private void Start()
    {
        quizPanel.SetActive(false);
    }

    public void StartQuiz()
    {
        quizPanel.SetActive(true);
        currentQuestionIndex = 0;
        score = 0;
        ShowQuestion();
    }

    void ShowQuestion()
    {
        questionText.text = questions[currentQuestionIndex];

        for (int i = 0; i < choiceButtons.Length; i++)
        {
            int index = i;
            choiceButtons[i].GetComponentInChildren<TMP_Text>().text = choices[currentQuestionIndex, i];
            choiceButtons[i].onClick.RemoveAllListeners();
            choiceButtons[i].onClick.AddListener(() => Answer(index));
        }
    }

    void Answer(int selectedAnswer)
    {
        if (selectedAnswer == correctAnswers[currentQuestionIndex])
        {
            score++;
        }

        currentQuestionIndex++;

        if (currentQuestionIndex < questions.Length)
        {
            ShowQuestion();
        }
        else
        {
            FinishQuiz();
        }
    }

    void FinishQuiz()
    {
        quizPanel.SetActive(false);

        if (score >= 2)
        {
            QuestManager.Instance.CompleteQuiz();
        }
        else
        {
            Debug.Log("Quiz failed. Try again.");
            StartQuiz();
        }
    }

    public void CloseQuiz()
    {
        quizPanel.SetActive(false);
        PauseController.SetPause(false);
    }
}