using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class results : MonoBehaviour
{
    // initializing fields for displaying the results 
    public TextMeshProUGUI score;
    public TextMeshProUGUI feedback;
    public Image medalFromScore;
    public TextMeshProUGUI highScore;
    private String summaryText;


    public Button restartLevel; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // update score 
        updateScore(); 
        
        // Display final results 
        score.text = "You scored: " + progressTracker.currentScore.ToString();
        highScore.text = "Your best score is: "+  PlayerPrefs.GetInt("Level1BestScore"); 
        
        // render medal
        medalFromScore.sprite = ResultManager.getMedalStandardQuiz(progressTracker.currentScore);

        // render feedback text
        feedback.text = ResultManager.addFeedbackStandardQuiz(progressTracker.currentScore);

        // Add score to level 1 standard quiz history
        HistoryManager.SaveNewEntry("Level1ScoreHistory", progressTracker.currentScore);
    }

    public void updateScore()
    {
        if(progressTracker.currentScore >= PlayerPrefs.GetInt("Level1BestScore"))
        {
            PlayerPrefs.SetInt("Level1BestScore",progressTracker.currentScore);
        }
    }
}
