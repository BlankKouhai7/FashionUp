using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TTProgressTrackerChapter6 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static int progress = 1;
    public static int currentScore = 0;
    public static int currentIndex= 0;
    public TextMeshProUGUI progressStatus; 
    public GameObject quizPage;
    public GameObject resultsPage;


    void Start()
    {
        Debug.Log(progress);

        TTcheckAnswerChapter6.userAnswer = "";

        // reset TT logic
        TTcheckAnswerChapter6.answeredCorrectly = false;

        progressStatus.text = "Question: " + progress.ToString() + "/10";  

        //quizPage.SetActive(true);
        if(progress <= 10)
        {
            quizPage.SetActive(true);
        }
    }

    // Update is called once per frame
    void Update()
    {
     
    }

    public void nextQuestion()
    {
        // If wrong answer reload same question
        if(TTcheckAnswerChapter6.answeredCorrectly == false)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            return;
        }

        // Original logic
        if(progress >= 10 )
        {
            quizPage.SetActive(false);
            resultsPage.SetActive(true);
            timerTT.isRunning = false;
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public void redoQuiz()
    {
        // save quiz
        currentScore = 0;
        progress = 1;
        currentIndex= 0;
        timerTT.currentTime = 0f;

        // reset TT logic
        TTcheckAnswerChapter6.answeredCorrectly = false;

        resultsPage.SetActive(false);
        quizPage.SetActive(true);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void quitQuiz()
    {
        // Reset time and progress
        timerTT.currentTime = 0f;
        progress = 1;
        currentIndex= 0;
    }
}