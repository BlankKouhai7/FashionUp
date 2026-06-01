using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.TestTools;
using System.Reflection;
using System.Linq;

public class ResetScoreTests : MonoBehaviour
{

    private ResetScoreManager mockResetScore;

    private GameObject resetConfirmPanel;
    private GameObject resetScoreGO;

    private List<int> bestScores; 
    private List<float> bestTimes; 
    private List<string> timeHistory; 
    private List<string> scoreHistory; 


    [SetUp]
    public void SetUp()
    {
        bestScores = new List<int>();
        bestTimes = new List<float>();
        scoreHistory = new List<string>();
        timeHistory = new List<string>();

        resetScoreGO = new GameObject("ResetScoreManager");
        mockResetScore = resetScoreGO.AddComponent<ResetScoreManager>();

        mockResetScore.resetConfirmPanel = new GameObject("ResetConfirmPanel");

        mockResetScore.resetConfirmPanel.SetActive(false);

        // store currently stored scores/times in PlayerPrefs 
        for (int i = 1; i < 7; i++)
        {
            if (PlayerPrefs.HasKey($"Level{i}BestScore"))
            {
                bestScores.Add(PlayerPrefs.GetInt($"Level{i}BestScore"));
            } else
            {
                bestScores.Add(-1);
            }

            if (PlayerPrefs.HasKey($"Level{i}BestTime"))
            {
                bestTimes.Add(PlayerPrefs.GetFloat($"Level{i}BestTime"));
            } else
            {
                bestTimes.Add(-1f);
            }

            if (PlayerPrefs.HasKey($"Level{i}ScoreHistory"))
            {
                scoreHistory.Add(PlayerPrefs.GetString($"Level{i}ScoreHistory"));
            } else
            {
                scoreHistory.Add("");
            }

            if (PlayerPrefs.HasKey($"Level{i}TimeHistory"))
            {
                timeHistory.Add(PlayerPrefs.GetString($"Level{i}TimeHistory"));
            } else
            {
                timeHistory.Add("");
            }
        }

    }

    [TearDown]
    public void TearDown()
    {
        GameObject.DestroyImmediate(resetScoreGO);

        // restore stored scores/times in PlayerPrefs 
        for (int i = 1; i < 7; i++)
        {
            if (bestScores[i-1] != -1)
            {
                PlayerPrefs.SetInt($"Level{i}BestScore", bestScores[i-1]);
            }

            if (bestTimes[i-1] != -1f)
            {
                PlayerPrefs.SetFloat($"Level{i}BestTime", bestTimes[i-1]);
            }

            if (scoreHistory[i-1] != "")
            {
                PlayerPrefs.SetString($"Level{i}ScoreHistory", scoreHistory[i-1]);
            }

            if (timeHistory[i-1] != "")
            {
                PlayerPrefs.SetString($"Level{i}TimeHistory", timeHistory[i-1]);
            }
        }

        mockResetScore.resetConfirmPanel.SetActive(false);
    }


    [Test]
    public void ShowResetConfirmation_DisplaysResetConfirmationPanel()
    {

        // Act
        mockResetScore.ShowResetConfirmation();

        // Assert
        Assert.True(mockResetScore.resetConfirmPanel.activeSelf);
        
    }


    [Test]
    public void Yes_Reset_ResetsAllScoresAndTimes_AndHidesConfirmPanel()
    {
        // Arrange
        mockResetScore.resetConfirmPanel.SetActive(true);

        PlayerPrefs.SetInt("Level1BestScore", 10);
        PlayerPrefs.SetInt("Level2BestScore", 9);

        PlayerPrefs.SetFloat("Level1BestTime", 15f);
        PlayerPrefs.SetFloat("Level2BestTime", 25f);

        PlayerPrefs.SetString("Level1ScoreHistory", "2026-01-01,10");
        PlayerPrefs.SetString("Level2ScoreHistory", "2026-01-01,9");

        PlayerPrefs.SetString("Level1TimeHistory", "2026-01-01,15.0");
        PlayerPrefs.SetString("Level2TimeHistory", "2026-01-01,25.0");

        // Act
        mockResetScore.Yes_Reset();

        // Assert
        Assert.False(PlayerPrefs.HasKey("Level1BestScore"));
        Assert.False(PlayerPrefs.HasKey("Level2BestScore"));
        Assert.False(PlayerPrefs.HasKey("Level1BestTime"));
        Assert.False(PlayerPrefs.HasKey("Level2BestTime"));
        Assert.False(PlayerPrefs.HasKey("Level1ScoreHistory"));
        Assert.False(PlayerPrefs.HasKey("Level2ScoreHistory"));
        Assert.False(PlayerPrefs.HasKey("Level1TimeHistory"));
        Assert.False(PlayerPrefs.HasKey("Level2TimeHistory"));

        // assert that reset confirm panel inactive
        Assert.False(mockResetScore.resetConfirmPanel.activeSelf);
    }


    [Test]
    public void No_Reset_KeepsScoreAndTimes_AndHidesConfirmPanel()
    {
        // Arrange
        mockResetScore.resetConfirmPanel.SetActive(true);

        PlayerPrefs.SetInt("Level1BestScore", 10);
        PlayerPrefs.SetInt("Level2BestScore", 9);

        PlayerPrefs.SetFloat("Level1BestTime", 15f);
        PlayerPrefs.SetFloat("Level2BestTime", 25f);

        PlayerPrefs.SetString("Level1ScoreHistory", "2026-01-01,10");
        PlayerPrefs.SetString("Level2ScoreHistory", "2026-01-01,9");

        PlayerPrefs.SetString("Level1TimeHistory", "2026-01-01,15.0");
        PlayerPrefs.SetString("Level2TimeHistory", "2026-01-01,25.0");

        // Act
        mockResetScore.No_Reset();

        // Assert
        Assert.AreEqual(PlayerPrefs.GetInt("Level1BestScore"), 10);
        Assert.AreEqual(PlayerPrefs.GetInt("Level2BestScore"), 9);
        Assert.AreEqual(PlayerPrefs.GetFloat("Level1BestTime"), 15f);
        Assert.AreEqual(PlayerPrefs.GetFloat("Level2BestTime"), 25f);
        Assert.AreEqual(PlayerPrefs.GetString("Level1ScoreHistory"), "2026-01-01,10");
        Assert.AreEqual(PlayerPrefs.GetString("Level2ScoreHistory"), "2026-01-01,9");
        Assert.AreEqual(PlayerPrefs.GetString("Level1TimeHistory"), "2026-01-01,15.0");
        Assert.AreEqual(PlayerPrefs.GetString("Level2TimeHistory"), "2026-01-01,25.0");

        // assert that reset confirm panel inactive
        Assert.False(mockResetScore.resetConfirmPanel.activeSelf);
    }

}