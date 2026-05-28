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
        score.text = "You Scored: " + progressTrackerChapter4.currentScore.ToString();

        updateScore();
        highScore.text = "Your best score is: " + PlayerPrefs.GetInt("Level4BestScore");

        if (progressTrackerChapter4.currentScore == 10)
        {
            medalFromScore.sprite = Resources.Load<Sprite>("Medals/Diamond");
        }
        else if (progressTrackerChapter4.currentScore >= 9)
        {
            medalFromScore.sprite = Resources.Load<Sprite>("Medals/Gold");
        }
        else if (progressTrackerChapter4.currentScore >= 7)
        {
            medalFromScore.sprite = Resources.Load<Sprite>("Medals/Silver");
        }
        else if (progressTrackerChapter4.currentScore >= 5)
        {
            medalFromScore.sprite = Resources.Load<Sprite>("Medals/Bronze");
        }
        else
        {
            medalFromScore.sprite = Resources.Load<Sprite>("Medals/Rust");
        }

        feedback.text = addFeedback(progressTrackerChapter4.currentScore);

        // Add score to level 4 standard quiz history
        HistoryManager.SaveNewEntry("Level4ScoreHistory", progressTrackerChapter4.currentScore);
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
        if (progressTrackerChapter4.currentScore >= PlayerPrefs.GetInt("Level4BestScore"))
        {
            PlayerPrefs.SetInt("Level4BestScore", progressTrackerChapter4.currentScore);
        }
    }
}
