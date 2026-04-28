using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [Header("Reset UI")]
    public GameObject resetConfirmPanel;
    public Button resetNo;

    [Header("Best Score Texts")]
    public TextMeshProUGUI level1Best;
    public TextMeshProUGUI level2Best;
    public TextMeshProUGUI level3Best;

    [Header("Medal Refresher")]
    public MainMenuMedalInitializer medalInitializer; // Drag this in from the scene

    void Start()
    {
        resetConfirmPanel.SetActive(false);
    }

    public void Reset()
    {
        int level1_score = PlayerPrefs.GetInt("Level1BestScore", 0);
        int level2_score = PlayerPrefs.GetInt("Level2BestScore", 0);
        int level3_score = PlayerPrefs.GetInt("Level3BestScore", 0);
       

        resetConfirmPanel.SetActive(true);

        level1Best.SetText(level1_score.ToString());
        level2Best.SetText(level2_score.ToString());
        level3Best.SetText(level3_score.ToString());
    
    }

    public void Yes_Reset()
    {
        // --- Level 1 ---
        PlayerPrefs.DeleteKey("Level1BestScore");
        PlayerPrefs.DeleteKey("Level1ScoreHistory");
        PlayerPrefs.DeleteKey("Level1BestTime");
        PlayerPrefs.DeleteKey("Level1TimeHistory");
        level1Best.SetText("-");

        // --- Level 2 ---
        PlayerPrefs.DeleteKey("Level2BestScore");
        PlayerPrefs.DeleteKey("Level2ScoreHistory");
        PlayerPrefs.DeleteKey("Level2BestTime");
        PlayerPrefs.DeleteKey("Level2TimeHistory");
        level2Best.SetText("-");

        // --- Level 3 ---
        PlayerPrefs.DeleteKey("Level3BestScore");
        PlayerPrefs.DeleteKey("Level3ScoreHistory");
        PlayerPrefs.DeleteKey("Level3BestTime");
        PlayerPrefs.DeleteKey("Level3TimeHistory");
        level3Best.SetText("-");

        // Refresh medal UI display after resetting scores
        if (medalInitializer != null)
        {
            medalInitializer.RefreshMedals();
        }

        GoBack();
    }

    public void No_Reset()
    {
        resetConfirmPanel.SetActive(false);
    }

    public void GoBack()
    {
        TextMeshProUGUI goBack = resetNo.GetComponentInChildren<TextMeshProUGUI>();
        goBack.SetText("Go Back");
        resetConfirmPanel.SetActive(false);
    }
}