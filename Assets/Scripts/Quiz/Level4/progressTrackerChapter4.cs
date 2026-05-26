using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class progressTrackerChapter4 : MonoBehaviour
{
    public static int progress = 1;
    public static int currentScore = 0;
    public static int currentIndex = 0;

    public TextMeshProUGUI progressStatus;
    public GameObject quizPage;
    public GameObject resultsPage;

    void Start()
    {
        Debug.Log("Level 4 progress: " + progress);

        checkAnswerChapter4.userAnswer = "";
        checkAnswerChapter4.selectedButton = null;

        if (progressStatus != null)
        {
            progressStatus.text = "Question: " + progress.ToString() + "/10";
        }

        if (quizPage != null) quizPage.SetActive(true);
        if (resultsPage != null) resultsPage.SetActive(false);
    }

    public void nextQuestion()
    {
        Debug.Log("LEVEL 4 NEXT BUTTON CLICKED");

        if (progress >= 10)
        {
            if (quizPage != null) quizPage.SetActive(false);
            if (resultsPage != null) resultsPage.SetActive(true);
            return;
        }

        progress += 1;
        currentIndex += 1;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void redoQuiz()
    {
        currentScore = 0;
        progress = 1;
        currentIndex = 0;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void quitQuiz()
    {
        currentScore = 0;
        progress = 1;
        currentIndex = 0;
    }
}
