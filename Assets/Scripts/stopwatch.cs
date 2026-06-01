using TMPro;
using UnityEngine;

public class timerTT : MonoBehaviour
{
    // Initialize stopwatch variables
    public static float currentTime = 0f; 
    public static float timeforOneScene; 
    public static bool isRunning;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isRunning = true;
    }

    // Update is called once per frame
    void Update()
    {
        // If the challenge is still running, the time will increase by one second.
        // Every frame, the time will increase by one second
        if (isRunning)
        {
            currentTime += Time.deltaTime;
            UpdateTimerUI();
        }  
    }
    // Update UI of the current time.
    private void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(currentTime / 60);
        int seconds = Mathf.FloorToInt(currentTime % 60);
        timerText.text = $"Timer: {minutes:00}:{seconds:00}";
    }

    public TextMeshProUGUI timerText;

    // Initialize the current time
    public void Initialize()
    {
        currentTime = 0f;
        isRunning = true;
    }


    // function to stop or freeze timer 
    public void StopTimer()
    {
        isRunning = false;
    }
}
