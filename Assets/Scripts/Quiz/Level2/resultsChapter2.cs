using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class resultsChapter2 : MonoBehaviour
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
        score.text = "You scored: " + progressTrackerChapter2.currentScore.ToString();
        highScore.text = "Your best score is: " + PlayerPrefs.GetInt("Level2BestScore"); 
        
        // render medal
        medalFromScore.sprite = ResultManager.getMedalStandardQuiz(progressTrackerChapter2.currentScore);
        
        // render feedback text
        feedback.text = ResultManager.addFeedbackStandardQuiz(progressTrackerChapter2.currentScore);

        // Add score to level 2 standard quiz history
        HistoryManager.SaveNewEntry("Level2ScoreHistory", progressTrackerChapter2.currentScore);
    }

    public void updateScore()
    {
        if(progressTrackerChapter2.currentScore >= PlayerPrefs.GetInt("Level2BestScore"))
        {
            PlayerPrefs.SetInt("Level2BestScore",progressTrackerChapter2.currentScore);
        }
    }
}
