using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TTresultsLevel6 : MonoBehaviour
{
 // Start is called once before the first execution of Update after the MonoBehaviour is created
    // initializing fields for displaying the results 
    public TextMeshProUGUI timeTaken;
    public TextMeshProUGUI feedback;

    public TextMeshProUGUI fastestTime;
    public Image medalFromScore;

    public Button restartLevel; 
    void Start()
    {
        updateTime();
        // Get final results 
        fastestTime.text = "Your fastest time is: " + GetFormattedTime(PlayerPrefs.GetFloat("Level6BestTime"));
        timeTaken.text = "Your time was: " + GetFormattedTime(timerTT.currentTime);

        // render medal
        medalFromScore.sprite = ResultManager.getMedalTimeTrial(timerTT.currentTime);
        
        // render feedback text
        feedback.text = ResultManager.addFeedbackTimeTrial(timerTT.currentTime);

        // Add time to level 6 time trial history
        HistoryManager.SaveNewEntry("Level6TimeHistory", timerTT.currentTime);
        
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
        if (!PlayerPrefs.HasKey("Level6BestTime"))
        {
            PlayerPrefs.SetFloat("Level6BestTime", timerTT.currentTime);
        }
        else
        {
            if (timerTT.currentTime < PlayerPrefs.GetFloat("Level6BestTime"))
            {
                PlayerPrefs.SetFloat("Level6BestTime", timerTT.currentTime);
            } 
        }
        
    }
}
