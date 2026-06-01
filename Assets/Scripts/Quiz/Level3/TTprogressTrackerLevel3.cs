using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TTprogressTrackerLevel3 : MonoBehaviour
{
    // Initialize the variables for detecting the progress of the current user in the quiz. 
    public static int progress = 1;
    public static int currentIndex= 0;
    public TextMeshProUGUI progressStatus; 
    public TextMeshProUGUI scoreText;
    public GameObject quizPage;
    public GameObject resultsPage;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // The quiz page shall refresh everytime the user submits their answer and presses the "next" button.
        // However, the progress will change depending on the user's progress.
        progressStatus.text = "Question: " + progress.ToString() + "/10"; 
        // If the user is not finished, with the quiz, the quiz UI is always displayed.  
        if(progress <= 10)
        {
            quizPage.SetActive(true);
        }
    }   

    // A function that is used to proceed to the next question
    public void nextQuestion()
    {
        // If the user is done with answering all of the questions, the UI changes. 
        // For time trials, the timer will immediately deactivate and display the final result.
        if(progress > 10 )
        {
            timerTT.isRunning = false;
            quizPage.SetActive(false);
            resultsPage.SetActive(true);
        }
        // Otherwise, the user will continue to answer the questions until they finish 10 questions. 
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    // Function to restart the quiz
    public void redoQuiz()
    {
        // Reset variables and UI states
        timerTT.currentTime = 0f;
        progress = 1;
        currentIndex= 0;
        resultsPage.SetActive(false);
        quizPage.SetActive(true);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void quitQuiz()
    {
        // Reset variables (time and progress)
        timerTT.currentTime = 0f;
        progress = 1;
        currentIndex= 0;
    }
}
