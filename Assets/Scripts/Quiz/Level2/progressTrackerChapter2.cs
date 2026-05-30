using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class progressTrackerChapter2 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static int progress = 1;
    public static int currentScore = 0;
    public static int currentIndex= 0;

    public int progress2 = 1;
    public int currentIndex2 = 0;

    public TextMeshProUGUI progressStatus; 
    public GameObject quizPage;
    public GameObject resultsPage;


    void Start()
    {
        Debug.Log("Current Progress: " + progress2);
        Debug.Log("Current Index" + currentIndex2);
        Debug.Log(SceneManager.GetActiveScene().name);
        Debug.Log(progress);
        checkAnswerChapter2.userAnswer2 = "";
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
        Debug.Log("Next Button Pressed");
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
            progress2 +=1;
            currentIndex2 +=1;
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