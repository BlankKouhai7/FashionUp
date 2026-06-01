using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class progressTrackerChapter2 : MonoBehaviour
{
    // Initialize the variables for detecting the progress of the current user in the quiz. 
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
        // The quiz page shall refresh everytime the user proceeds to the next question.
        // However, the progress will change depending on the user's progress.
        checkAnswerChapter2.userAnswer2 = "";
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
        if(progress >= 10 )
        {
            quizPage.SetActive(false);
            resultsPage.SetActive(true);
        }
        // Otherwise, the user will continue to answer the questions until they finish 10 questions. 
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            progress += 1;
            currentIndex +=1;
            progress2 +=1;
            currentIndex2 +=1;
        }
    }

    // Function to restart the quiz
    public void redoQuiz()
    {
        // Reset variables and UI states
        currentScore = 0;
        progress = 1;
        currentIndex= 0;
        resultsPage.SetActive(false);
        quizPage.SetActive(true);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void quitQuiz()
    {
        // Reset variables
        currentScore = 0;
        progress = 1;
        currentIndex= 0;
    }
}