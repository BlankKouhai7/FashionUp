using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TTProgressTrackerChapter4 : MonoBehaviour
{
    public static int progress = 1;
    public static int currentIndex = 0;

    public TextMeshProUGUI progressStatus;
    public GameObject quizPage;
    public GameObject resultsPage;

    void Start()
    {
        Debug.Log("Level 4 Time Trial progress: " + progress);

        TTcheckAnswerChapter4.userAnswer = "";
        TTcheckAnswerChapter4.selectedButton = null;

        if (progressStatus != null)
            progressStatus.text = "Question: " + progress.ToString() + "/10";

        if (quizPage != null) quizPage.SetActive(true);
        if (resultsPage != null) resultsPage.SetActive(false);
    }

    public void nextQuestion()
    {
        Debug.Log("TT LEVEL 4 NEXT BUTTON CLICKED");

        if (progress > 10)
        {
            if (quizPage != null) quizPage.SetActive(false);
            if (resultsPage != null) resultsPage.SetActive(true);
            return;
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void redoQuiz()
    {   
        timerTT.currentTime = 0f;
        progress = 1;
        currentIndex = 0;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void quitQuiz()
    {
        // reset time and progress
        timerTT.currentTime = 0f;
        progress = 1;
        currentIndex= 0;
    }

}