using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class QuizManager : MonoBehaviour
{
    [System.Serializable]
    public class Question
    {
        public string question;
        public string[] answers;
        public int correctAnswerIndex;
    }

    public Question[] questions;
    private int currentQuestionIndex = 0;
    private int score = 0;

    public TextMeshProUGUI questionText;
    public Button[] answerButtons;
    public TextMeshProUGUI scoreText;

    void Start()
    {
        DisplayQuestion();
    }

    void DisplayQuestion()
    {
        Question question = questions[currentQuestionIndex];
        questionText.text = question.question;
        for (int i = 0; i < answerButtons.Length; i++)
        {
            answerButtons[i].GetComponentInChildren<TextMeshProUGUI>().text = question.answers[i];
            int index = i;  // Capture index for the listener
            answerButtons[i].onClick.RemoveAllListeners();
            answerButtons[i].onClick.AddListener(() => OnAnswerSelected(index));
        }
    }

    void OnAnswerSelected(int index)
    {
        if (index == questions[currentQuestionIndex].correctAnswerIndex)
        {
            score++;
        }

        currentQuestionIndex++;
        if (currentQuestionIndex < questions.Length)
        {
            DisplayQuestion();
        }
        else
        {
            DisplayScore();
        }
    }

    void DisplayScore()
    {
        questionText.text = "Quiz Selesai!";
        scoreText.text = "Score: " + score + "/" + questions.Length;
        foreach (Button button in answerButtons)
        {
            button.gameObject.SetActive(false);
        }
    }
    public void Kembali()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
