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
    private String summaryText;


    public Button restartLevel; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        updateScore();
        score.text = "You Scored: " + progressTrackerChapter6.currentScore.ToString();
        highScore.text = "Your best score is: " + PlayerPrefs.GetInt("Level6BestScore"); 

        if(progressTrackerChapter6.currentScore == 10)
        {
           medalFromScore.sprite = Resources.Load<Sprite>("Medals/Diamond");  
           //feedback.text = 
        }
        else if(progressTrackerChapter6.currentScore >= 9)
        {
            medalFromScore.sprite = Resources.Load<Sprite>("Medals/Gold");
        }
        else if(progressTrackerChapter6.currentScore >= 7)
        {
            medalFromScore.sprite = Resources.Load<Sprite>("Medals/Silver");
        }
        else if(progressTrackerChapter6.currentScore >= 5)
        {
            medalFromScore.sprite = Resources.Load<Sprite>("Medals/Bronze");
        }
        else
        {
            medalFromScore.sprite = Resources.Load<Sprite>("Medals/Rust");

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
            
            10 => "A perfect score! You have earned the Platinum Grad Hat : your textile knowledge is polished and ready to lead.", 
            >= 9 => "Well done! You have earned the Gold T-shirt : your understanding of yarns, fabrics and structures is shining.", 
            >= 7 => "Great work! You have earned the Silver Cap : your textile thinking is taking shape with style.", 
            >= 5 => "Nice try! You have earned the Bronze Bag : you are carrying a strong foundation in textile knowledge.",
            _ => "Good effort! You have earned the Yarn icon : keep spinning your textile knowledge into something stronger."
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
