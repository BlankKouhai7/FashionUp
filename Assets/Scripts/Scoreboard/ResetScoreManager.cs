using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResetScoreManager : MonoBehaviour
{
    [Header("Reset UI")]
    public GameObject resetConfirmPanel;


    void Start()
    {
        resetConfirmPanel.SetActive(false);
    }

    public void ShowResetConfirmation()
    {
        resetConfirmPanel.SetActive(true);
    }

    public void Yes_Reset()
    {
        // --- Level 1 ---
        PlayerPrefs.DeleteKey("Level1BestScore");
        PlayerPrefs.DeleteKey("Level1ScoreHistory");
        PlayerPrefs.DeleteKey("Level1BestTime");
        PlayerPrefs.DeleteKey("Level1TimeHistory");

        // --- Level 2 ---
        PlayerPrefs.DeleteKey("Level2BestScore");
        PlayerPrefs.DeleteKey("Level2ScoreHistory");
        PlayerPrefs.DeleteKey("Level2BestTime");
        PlayerPrefs.DeleteKey("Level2TimeHistory");

        // --- Level 3 ---
        PlayerPrefs.DeleteKey("Level3BestScore");
        PlayerPrefs.DeleteKey("Level3ScoreHistory");
        PlayerPrefs.DeleteKey("Level3BestTime");
        PlayerPrefs.DeleteKey("Level3TimeHistory");

        // --- Level 4 ---
        PlayerPrefs.DeleteKey("Level4BestScore");
        PlayerPrefs.DeleteKey("Level4ScoreHistory");
        PlayerPrefs.DeleteKey("Level4BestTime");
        PlayerPrefs.DeleteKey("Level4TimeHistory");

        // --- Level 5 ---
        PlayerPrefs.DeleteKey("Level5BestScore");
        PlayerPrefs.DeleteKey("Level5ScoreHistory");
        PlayerPrefs.DeleteKey("Level5BestTime");
        PlayerPrefs.DeleteKey("Level5TimeHistory");

        // --- Level 6 ---
        PlayerPrefs.DeleteKey("Level6BestScore");
        PlayerPrefs.DeleteKey("Level6ScoreHistory");
        PlayerPrefs.DeleteKey("Level6BestTime");
        PlayerPrefs.DeleteKey("Level6TimeHistory");


        resetConfirmPanel.SetActive(false);
    }

    public void No_Reset()
    {
        resetConfirmPanel.SetActive(false);
    }

}