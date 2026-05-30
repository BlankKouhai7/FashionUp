using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class progressTrackerChapter6 : MonoBehaviour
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
        checkAnswerChapter6.userAnswer = "";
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
        if(progress >= 10 )
        {
            quizPage.SetActive(false);
            resultsPage.SetActive(true);
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            progress += 1;
            currentIndex +=1;
        }
    }

    public void redoQuiz()
    {
        // save quiz
        currentScore = 0;
        progress = 1;
        currentIndex= 0;
        resultsPage.SetActive(false);
        quizPage.SetActive(true);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

     public void quitQuiz()
    {
        // Reset score and progress
        currentScore = 0;
        progress = 1;
        currentIndex= 0;
    }
}