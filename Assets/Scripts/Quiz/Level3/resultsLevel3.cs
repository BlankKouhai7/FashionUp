using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class resultsLevel3 : MonoBehaviour
{
   // initializing fields for displaying the results 
    public TextMeshProUGUI score;
    public TextMeshProUGUI feedback;
    public Image medalFromScore;
    public TextMeshProUGUI highScore;

    public Button restartLevel; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        updateScore(); 
        
        // Display final results 
        score.text = "You scored: " + progressTrackerLevel3.currentScore.ToString();
        highScore.text = "Your best score is: " + PlayerPrefs.GetInt("Level3BestScore"); 

       // render medal
        medalFromScore.sprite = ResultManager.getMedalStandardQuiz(progressTrackerLevel3.currentScore);
        
        // render feedback text
        feedback.text = ResultManager.addFeedbackStandardQuiz(progressTrackerLevel3.currentScore);

        // Add score to level 3 standard quiz history
        HistoryManager.SaveNewEntry("Level3ScoreHistory", progressTrackerLevel3.currentScore);
    }
    
    public void updateScore()
    {
        if(progressTrackerLevel3.currentScore >= PlayerPrefs.GetInt("Level3BestScore"))
        {
            PlayerPrefs.SetInt("Level3BestScore",progressTrackerLevel3.currentScore);
        }
    }
}
