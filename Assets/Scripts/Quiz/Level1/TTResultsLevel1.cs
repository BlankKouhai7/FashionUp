using System;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TTResultsLevel1 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // initializing fields for displaying the results 
    public TextMeshProUGUI timeTaken;
    public TextMeshProUGUI feedback;

    public TextMeshProUGUI fastestTime;
    public Image medalFromScore;
    //public TextMeshProUGUI highScore;
    //private String summaryText;
    //private timerTT stopwatch;


    public Button restartLevel; 
    void Start()
    {
        //score.text = "You Scored: " + progressTracker.currentScore.ToString();
        //highScore.text = "Your best score is: " ; 
        //Debug.Log(stopwatch.GetTime());
        updateTime();
        fastestTime.text = "Your fastest time is: " + GetFormattedTime(PlayerPrefs.GetFloat("Level1BestTime"));

        if(timerTT.currentTime <= 15f)
        {
           medalFromScore.sprite = Resources.Load<Sprite>("Medals/Diamond");  
           //feedback.text = 
        }
        else if(timerTT.currentTime <= 20f)
        {
            medalFromScore.sprite = Resources.Load<Sprite>("Medals/Gold");
        }
        else if(timerTT.currentTime <= 25f)
        {
            medalFromScore.sprite = Resources.Load<Sprite>("Medals/Silver");
        }
        else if(timerTT.currentTime <= 30f)
        {
            medalFromScore.sprite = Resources.Load<Sprite>("Medals/Bronze");
        }
        else
        {
            medalFromScore.sprite = Resources.Load<Sprite>("Medals/Rust");

        }

        feedback.text = getTimeFeedback(timerTT.currentTime);
        timeTaken.text = "Your time is: " + GetFormattedTime(timerTT.currentTime);

        // Add time to level 1 time trial history
        HistoryManager.SaveNewEntry("Level1TimeHistory", timerTT.currentTime);
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private string getTimeFeedback(float time)
    {
        if (time <= 15f) return "Blazing fast! A diamond-worthy performance!";
        else if (time <= 20f) return "Great job! Gold level chemistry ninja!";
        else if (time <= 25f) return "Solid speed, silver for your skill.";
        else if (time <= 30f) return "Just in time! Bronze medal earned!";
        else return "You're persistent! Rust but respect.";
    }


    public string GetFormattedTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);
        return $"{minutes:00}:{seconds:00}";
    }

    public static string FormatTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);
        return $"{minutes:00}:{seconds:00}";
    }

    public void updateTime()
    {
        if (!PlayerPrefs.HasKey("Level1BestTime"))
        {
            PlayerPrefs.SetFloat("Level1BestTime", timerTT.currentTime);
        }
        else
        {
            if (timerTT.currentTime < PlayerPrefs.GetFloat("Level1BestTime"))
            {
                PlayerPrefs.SetFloat("Level1BestTime", timerTT.currentTime);
            } 
        }
        
    }
}
