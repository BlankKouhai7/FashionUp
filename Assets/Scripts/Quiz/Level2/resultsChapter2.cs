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
    private String summaryText;


    public Button restartLevel; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        updateScore(); 
        score.text = "You scored: " + progressTrackerChapter2.currentScore.ToString();
        highScore.text = "Your best score is: " + PlayerPrefs.GetInt("Level2BestScore"); 
        
        if(progressTrackerChapter2.currentScore == 10)
        {
           medalFromScore.sprite = Resources.Load<Sprite>("Medals/Diamond");  
           //feedback.text = 
        }
        else if(progressTrackerChapter2.currentScore >= 9)
        {
            medalFromScore.sprite = Resources.Load<Sprite>("Medals/Gold");
        }
        else if(progressTrackerChapter2.currentScore >= 7)
        {
            medalFromScore.sprite = Resources.Load<Sprite>("Medals/Silver");
        }
        else if(progressTrackerChapter2.currentScore >= 5)
        {
            medalFromScore.sprite = Resources.Load<Sprite>("Medals/Bronze");
        }
        else
        {
            medalFromScore.sprite = Resources.Load<Sprite>("Medals/Rust");

        }


        feedback.text = addFeedback(progressTrackerChapter2.currentScore);

        // Add score to level 2 standard quiz history
        HistoryManager.SaveNewEntry("Level2ScoreHistory", progressTrackerChapter2.currentScore);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public string addFeedback(int score)
    {
        string feedbackSummary = score switch
        {
            
            10 => "Perfect! You have earned the Platinum Grad Hat. \nYour knowledge is polished and ready to lead.", 
            >= 9 => "Well done! You have earned the Gold T-shirt. \nYour textile knowledge is shining.", 
            >= 7 => "Great work! You have earned the Silver Cap. \nYour textile thinking is taking shape with style.", 
            >= 5 => "Nice try! You have earned the Bronze Bag. \nYou have a strong foundation in textile knowledge.",
            _ => "Good effort! You have earned the Yarn icon. \nKeep spinning your textile knowledge."
        };
        return feedbackSummary;
    }

    public void updateScore()
    {
        if(progressTrackerChapter2.currentScore >= PlayerPrefs.GetInt("Level2BestScore"))
        {
            PlayerPrefs.SetInt("Level2BestScore",progressTrackerChapter2.currentScore);
        }
    }
}
