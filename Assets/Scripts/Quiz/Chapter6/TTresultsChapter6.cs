using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TTresultsChapter6 : MonoBehaviour
{
    // initializing fields for displaying the results 
    public TextMeshProUGUI score;
    public TextMeshProUGUI feedback;
    public Image medalFromScore;
    public TextMeshProUGUI highScore;
    private String summaryText;

    // Time Trial timer text
    public TextMeshProUGUI timerScore;

    public Button restartLevel; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // stop timer
        timerTT.isRunning = false;

        updateScore();

        // Original score text
        score.text = "You Scored: " + progressTrackerChapter6.currentScore.ToString();

        // Time Trial final time
        int minutes = Mathf.FloorToInt(timerTT.currentTime / 60);
        int seconds = Mathf.FloorToInt(timerTT.currentTime % 60);

        if(timerScore != null)
        {
            timerScore.text = "Final Time: " + minutes.ToString("00") + ":" + seconds.ToString("00");
        }

        highScore.text = "Your best score is: " + PlayerPrefs.GetInt("Level6BestScore"); 

        if(progressTrackerChapter6.currentScore == 10)
        {
           medalFromScore.sprite = Resources.Load<Sprite>("Diamond");  
           //feedback.text = 
        }
        else if(progressTrackerChapter6.currentScore >= 9)
        {
            medalFromScore.sprite = Resources.Load<Sprite>("Gold");
        }
        else if(progressTrackerChapter6.currentScore >= 7)
        {
            medalFromScore.sprite = Resources.Load<Sprite>("Silver");
        }
        else if(progressTrackerChapter6.currentScore >= 5)
        {
            medalFromScore.sprite = Resources.Load<Sprite>("Bronze");
        }
        else
        {
            medalFromScore.sprite = Resources.Load<Sprite>("Rust");

        }

        feedback.text = addFeedback(progressTrackerChapter6.currentScore);

        // Add score to level 6 standard quiz history
        HistoryManager.SaveNewEntry("Level6ScoreHistory", progressTrackerChapter6.currentScore);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public string addFeedback(int score)
    {
        string feedbackSummary = score switch
        {
            
            10 => "A perfect score! Your knowledge is obviously crystal clear.", 
            >= 9 => "Well done! Your chemistry prowess is gold standard.", 
            >= 7 => "Great work with sterling effort!", 
            >= 5 => "Nice try! You joined tin and copper.",
            _ => "Good Effort! But your chemistry is a little rusty."
        };

        return feedbackSummary;
    }

    public void updateScore()
    {
        if (progressTrackerChapter6.currentScore >= PlayerPrefs.GetInt("Level6BestScore"))
        {
            PlayerPrefs.SetInt("Level6BestScore", progressTrackerChapter6.currentScore);
        }
    }
}