using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.UI;
using System.ComponentModel;
using System.Reflection;


public class ScoreboardManager : MonoBehaviour
{
    [Header("Canvases")]
    public GameObject scoreboardCanvas;
    public GameObject attemptsCanvas;

    [Header("Selected View Elements")]
    public Text selectedLevelText;

    [Header("Score Table")]
    public Transform scoreTableContent; // Content under ScoreboardCanvas

    [Header("Level Data")]
    public List<LevelSummary> levels;

    [Header("Medal Logic")]
    public MedalManager medalManager;

    [Header("History Table")]
    public Transform historyTableContent;

    private bool currentIsScoreMode;
    private MedalType currentMedalType;

    // Start is called before the first frame update
    void Start()
    {
        ShowMainScoreboard(); // Show ScoreboardCanvas by default
        PopulateMainScoreboard();

    }

    public void ShowMainScoreboard()
    {
        scoreboardCanvas.SetActive(true);
        attemptsCanvas.SetActive(false);
    }

    // populates ScoreboardCanvas
    public void PopulateMainScoreboard()
    {
        foreach (var row in levels)
        {
            if (row.isScoreMode)
            {
                if (PlayerPrefs.HasKey(row.playerPrefKey))
                {
                    int score = PlayerPrefs.GetInt(row.playerPrefKey, 0);
                    row.scoreText.text = score.ToString() + "/10";

                    if (row.medalType == MedalType.Score10Based)
                        medalManager.SetMedalImage(row.medalImage, score);
                }
                else
                {
                    row.scoreText.text = "-";
                    row.medalImage.sprite = null;
                    row.medalImage.color = new Color(1, 1, 1, 0); // Make image transparent
                }
            }
            else
            {
                if (PlayerPrefs.HasKey(row.playerPrefKey))
                {
                    float time = PlayerPrefs.GetFloat(row.playerPrefKey, 0f);
                    row.timeText.text = FormatTime(time);

                    switch (row.medalType)
                    {
                        case MedalType.TimeStandard:
                            medalManager.SetMedalImageByTime(row.medalImage, time);
                            break;
                        case MedalType.TimeLevel3:
                            medalManager.SetMedalImageByTime_Level3(row.medalImage, time);
                            break;
                    }
                }
                else
                {
                    row.timeText.text = "-";
                    row.medalImage.sprite = null;
                    row.medalImage.color = new Color(1, 1, 1, 0); // Hide medal
                }
            }
        }
    }

    // populates AttemptsCanvas
    public void PopulateHistory(string historyKey, string levelLabel, bool isScoreMode, MedalType medalType)
    {
        selectedLevelText.text = levelLabel;
        currentIsScoreMode = isScoreMode;
        currentMedalType = medalType;

        scoreboardCanvas.SetActive(false);
        attemptsCanvas.SetActive(true);

        List<PlayHistoryEntry> history = HistoryManager.LoadHistory(historyKey);
        history.Reverse();

        if (history.Count == 0)
        {
            // Just hide all rows and return early
            for (int i = 0; i < historyTableContent.childCount; i++)
            {
                historyTableContent.GetChild(i).gameObject.SetActive(false);
            }

            return; // Nothing to populate
        }


        // Get all child rows automatically
        int rowCount = historyTableContent.childCount;

        // Hide all rows by default
        for (int i = 0; i < rowCount; i++)
        {
            historyTableContent.GetChild(i).gameObject.SetActive(false);
        }

        for (int i = 0; i < history.Count && i < rowCount; i++)
        {
            PlayHistoryEntry entry = history[i];
            Transform row = historyTableContent.GetChild(i);
            row.gameObject.SetActive(true);

            Text dateText = row.Find("DateText").gameObject.GetComponent<Text>();
            Text scoreText = row.Find("ScoreText").gameObject.GetComponent<Text>();
            Text timeText = row.Find("TimeText").gameObject.GetComponent<Text>();
            Image medalImage = row.Find("Image").GetComponent<Image>();

            dateText.text = entry.date;

            if (isScoreMode)
            {
                int score = Mathf.RoundToInt(entry.value);
                scoreText.text = score.ToString();
                scoreText.gameObject.SetActive(true);
                timeText.gameObject.SetActive(false);

                if (medalType == MedalType.Score10Based)
                    medalManager.SetMedalImage(medalImage, score);
            }
            else
            {
                scoreText.gameObject.SetActive(false);
                timeText.text = FormatTime(entry.value);
                timeText.gameObject.SetActive(true);

                switch (medalType)
                {
                    case MedalType.TimeStandard:
                        medalManager.SetMedalImageByTime(medalImage, entry.value);
                        break;
                    case MedalType.TimeLevel3:
                        medalManager.SetMedalImageByTime_Level3(medalImage, entry.value);
                        break;
                }
            }
        }
    }

    string FormatTime(float seconds)
    {
        int min = (int)(seconds / 60f);
        int sec = (int)(seconds % 60f);
        return $"{min}:{sec:D2}";
    }

    public void ShowHistory(string id)
    {
        switch (id)
        {
            case "Level1Score":
                PopulateHistory("Level1ScoreHistory", "Level 1: Standard Mode", true, MedalType.Score10Based);
                break;

            case "Level1Time":
                PopulateHistory("Level1TimeHistory", "Level 1: Time Mode", false, MedalType.TimeStandard);
                break;

            case "Level2Score":
                PopulateHistory("Level2ScoreHistory", "Level 2: Standard Mode", true, MedalType.Score10Based);
                break;

            case "Level2Time":
                PopulateHistory("Level2TimeHistory", "Level 2: Time Mode", false, MedalType.TimeStandard);
                break;

            case "Level3Score":
                PopulateHistory("Level3ScoreHistory", "Level 3: Standard Mode", true, MedalType.Score10Based);
                break;

            case "Level3Time":
                PopulateHistory("Level3TimeHistory", "Level 3: Time Mode", false, MedalType.TimeStandard);
                break;

            case "Level4Score":
                PopulateHistory("Level4ScoreHistory", "Level 4: Standard Mode", true, MedalType.Score10Based);
                break;

            case "Level4Time":
                PopulateHistory("Level4TimeHistory", "Level 4: Time Mode", false, MedalType.TimeStandard);
                break;

            case "Level5Score":
                PopulateHistory("Level5ScoreHistory", "Level 5: Standard Mode", true, MedalType.Score10Based);
                break;

            case "Level5Time":
                PopulateHistory("Level5TimeHistory", "Level 5: Time Mode", false, MedalType.TimeStandard);
                break;

            case "Level6Score":
                PopulateHistory("Level6ScoreHistory", "Level 6: Standard Mode", true, MedalType.Score10Based);
                break;

            case "Level6Time":
                PopulateHistory("Level6TimeHistory", "Level 6: Time Mode", false, MedalType.TimeStandard);
                break;

            default:
                UnityEngine.Debug.LogWarning("Unknown history ID: " + id); 
                break;
        }
    }
}


public enum MedalType { Score10Based, TimeStandard, TimeLevel3 }

[System.Serializable]
public class LevelSummary
{
    public string displayName;       // e.g. "Level 1: Standard Mode"
    public Text scoreText;           // BestScoreText
    public Text timeText;            // BestTimeText
    public Image medalImage;         // Medal image
    public string playerPrefKey;     // e.g. "Level1BestScore"
    public bool isScoreMode;         // true for score, false for time
    public MedalType medalType;      // Score10Based, TimeStandard, TimeLevel3
}
