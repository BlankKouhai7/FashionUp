using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class resultsChapter4 : MonoBehaviour
{
    public TextMeshProUGUI score;
    public TextMeshProUGUI feedback;
    public Image medalFromScore;
    public TextMeshProUGUI highScore;
    public Button restartLevel;

    void Start()
    {
        updateScore();
        // Display final results 
        score.text = "You scored: " + progressTrackerChapter4.currentScore.ToString();
        highScore.text = "Your best score is: " + PlayerPrefs.GetInt("Level4BestScore");

        // render medal
        medalFromScore.sprite = ResultManager.getMedalStandardQuiz(progressTrackerChapter4.currentScore);
        
        // render feedback text
        feedback.text = ResultManager.addFeedbackStandardQuiz(progressTrackerChapter4.currentScore);

        // Add score to level 4 standard quiz history
        HistoryManager.SaveNewEntry("Level4ScoreHistory", progressTrackerChapter4.currentScore);
    }

    public void updateScore()
    {
        if (progressTrackerChapter4.currentScore >= PlayerPrefs.GetInt("Level4BestScore"))
        {
            PlayerPrefs.SetInt("Level4BestScore", progressTrackerChapter4.currentScore);
        }
    }
}
