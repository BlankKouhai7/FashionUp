using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TTProgressTrackerChapter5 : MonoBehaviour
{
    public static int progress = 1;
    public static int currentIndex = 0;

    public TextMeshProUGUI progressStatus;
    public GameObject quizPage;
    public GameObject resultsPage;

    void Start()
    {
        Debug.Log("Level 5 Time Trial progress: " + progress);

        TTcheckAnswerChapter5.userAnswer = "";
        TTcheckAnswerChapter5.selectedButton = null;

        if (progressStatus != null)
            progressStatus.text = "Question: " + progress.ToString() + "/10";

        if (quizPage != null) quizPage.SetActive(true);
        if (resultsPage != null) resultsPage.SetActive(false);
    }

    public void nextQuestion()
    {
        Debug.Log("TT LEVEL 5 NEXT BUTTON CLICKED");

        if (progress > 10)
        {
            if (quizPage != null) quizPage.SetActive(false);
            if (resultsPage != null) resultsPage.SetActive(true);
            timerTT.isRunning = false;
            return;
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void redoQuiz()
    {
        progress = 1;
        currentIndex = 0;
        timerTT.currentTime = 0f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void quitQuiz()
    {
        progress = 1;
        currentIndex = 0;
    }

}