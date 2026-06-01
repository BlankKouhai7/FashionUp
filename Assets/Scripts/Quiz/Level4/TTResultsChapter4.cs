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

        if (timeTaken != null)
            timeTaken.text = "Your time was: " + GetFormattedTime(timerTT.currentTime);

        if (fastestTime != null)
            fastestTime.text = "Your fastest time is: " + GetFormattedTime(PlayerPrefs.GetFloat("Level4BestTime"));

        if (medalFromScore != null)
        {
            if (timerTT.currentTime <= 15f)
                medalFromScore.sprite = Resources.Load<Sprite>("Medals/Diamond");
            else if (timerTT.currentTime <= 20f)
                medalFromScore.sprite = Resources.Load<Sprite>("Medals/Gold");
            else if (timerTT.currentTime <= 25f)
                medalFromScore.sprite = Resources.Load<Sprite>("Medals/Silver");
            else if (timerTT.currentTime <= 30f)
                medalFromScore.sprite = Resources.Load<Sprite>("Medals/Bronze");
            else
                medalFromScore.sprite = Resources.Load<Sprite>("Medals/Rust");
        }

        if (feedback != null)
            feedback.text = getTimeFeedback(timerTT.currentTime);

        HistoryManager.SaveNewEntry("Level4TimeHistory", timerTT.currentTime);
    }

    public string getTimeFeedback(float time)
    {
        if (time <= 15f) return "Blazing fast! The Platinum Grad Hat is yours. \nSharp, confident and textile-smart.";
        if (time <= 20f) return "Great job! You have earned the Gold T-shirt. \nA fast and well-structured performance.";
        if (time <= 25f) return "Solid speed! You have earned the Silver Cap. \nYour textile skills are coming together.";
        if (time <= 30f) return "Just in time! You have earned the Bronze Bag. \nA steady step forward in Fashion Up.";
        return "You stayed with it! The Yarn icon is yours. \nEvery thread of knowledge counts.";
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