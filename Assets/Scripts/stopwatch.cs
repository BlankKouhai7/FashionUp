using TMPro;
using UnityEngine;

public class timerTT : MonoBehaviour
{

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
       if (isRunning)
        {
            currentTime += Time.deltaTime;
            UpdateTimerUI();
        }  
    }

    private void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(currentTime / 60);
        int seconds = Mathf.FloorToInt(currentTime % 60);
        timerText.text = $"Timer: {minutes:00}:{seconds:00}";
    }

    public TextMeshProUGUI timerText;

    public void Initialize()
    {
        currentTime = 0f;
        isRunning = true;
    }


    public void StopTimer()
    {
        isRunning = false;
    }

    public float GetTime()
    {
        return currentTime;
    }

}
