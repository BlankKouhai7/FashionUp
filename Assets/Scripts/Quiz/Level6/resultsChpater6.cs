using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class resultsChapter6 : MonoBehaviour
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
        score.text = "You scored: " + progressTrackerChapter6.currentScore.ToString();
        highScore.text = "Your best score is: " + PlayerPrefs.GetInt("Level6BestScore"); 

        // render medal
        medalFromScore.sprite = ResultManager.getMedalStandardQuiz(progressTrackerChapter6.currentScore);
        
        // render feedback text
        feedback.text = ResultManager.addFeedbackStandardQuiz(progressTrackerChapter6.currentScore);

        // Add score to level 6 standard quiz history
        HistoryManager.SaveNewEntry("Level6ScoreHistory", progressTrackerChapter6.currentScore);
    }

    public void updateScore()
    {
        if (progressTrackerChapter6.currentScore >= PlayerPrefs.GetInt("Level6BestScore"))
        {
            PlayerPrefs.SetInt("Level6BestScore", progressTrackerChapter6.currentScore);
        }
    }
}
