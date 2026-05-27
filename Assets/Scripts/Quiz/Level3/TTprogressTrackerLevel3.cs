using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TTprogressTrackerLevel3 : MonoBehaviour
{
  
    public static int progress = 1;
    //public static int currentScore = 0;
    public static int currentIndex= 0;
    public TextMeshProUGUI progressStatus; 
    public TextMeshProUGUI scoreText;
    public GameObject quizPage;
    public GameObject resultsPage;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        progressStatus.text = "Question: " + progress.ToString() + "/10"; 
        //scoreText.text = "Score: " + currentScore.ToString();
        if(progress <= 10)
        {
            quizPage.SetActive(true);
        }
    }

    // Update is called once per frame
    void Update()
    {   
    }

    void FixedUpdate()
    {
        //scoreText.text = "Score: " + currentScore.ToString();

    }

    public void nextQuestion()
    {
        if(progress > 10 )
        {
            timerTT.isRunning = false;
            quizPage.SetActive(false);
            resultsPage.SetActive(true);
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            //progress += 1;
            //currentIndex +=1;
        }
    }

    public void redoQuiz()
    {
        // save quiz
        //currentScore = 0;
        timerTT.currentTime = 0f;
        progress = 1;
        currentIndex= 0;
        resultsPage.SetActive(false);
        quizPage.SetActive(true);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void quitQuiz()
    {
        // save quiz
        timerTT.currentTime = 0f;
        progress = 1;
        currentIndex= 0;
    }
}
