using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TTResultsChapter4 : MonoBehaviour
{
    public TextMeshProUGUI timeTaken;
    public TextMeshProUGUI feedback;
    public TextMeshProUGUI fastestTime;
    public Image medalFromScore;
    public Button restartLevel;

    void Start()
    {
        updateTime();

        // Get final results 
        if (timeTaken != null)
            timeTaken.text = "Your time was: " + GetFormattedTime(timerTT.currentTime);

        if (fastestTime != null)
            fastestTime.text = "Your fastest time is: " + GetFormattedTime(PlayerPrefs.GetFloat("Level4BestTime"));
        
        // render medal

        if (medalFromScore != null)
        {
                medalFromScore.sprite = ResultManager.getMedalTimeTrial(timerTT.currentTime);
        }

        // render feedback text
        if (feedback != null)
            feedback.text = ResultManager.addFeedbackTimeTrial(timerTT.currentTime);

        HistoryManager.SaveNewEntry("Level4TimeHistory", timerTT.currentTime);
    }

    public string GetFormattedTime(float time)
    {
        int minutes = Mathf.FloorToInt(time / 60);
        int seconds = Mathf.FloorToInt(time % 60);
        return $"{minutes:00}:{seconds:00}";
    }

    public void updateTime()
    {
        if (!PlayerPrefs.HasKey("Level4BestTime"))
        {
            PlayerPrefs.SetFloat("Level4BestTime", timerTT.currentTime);
        }
        else if (timerTT.currentTime < PlayerPrefs.GetFloat("Level4BestTime"))
        {
            PlayerPrefs.SetFloat("Level4BestTime", timerTT.currentTime);
        }

        PlayerPrefs.Save();
    }
}