using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.TestTools;
using System.Reflection;
using System.Diagnostics;

public class ScoreboardManagerTests
{
    private GameObject scoreboardGO;
    private ScoreboardManager manager;
    

    [SetUp]
    public void Setup()
    {
        scoreboardGO = new GameObject("ScoreboardManagerTest");
        manager = scoreboardGO.AddComponent<ScoreboardManager>();

        // Simulate canvases
        manager.scoreboardCanvas = new GameObject("ScoreboardCanvas");
        manager.attemptsCanvas = new GameObject("AttemptsCanvas");

        // Selected label
        var selectedTextGO = new GameObject("SelectedLabel");
        manager.selectedLevelText = selectedTextGO.AddComponent<Text>();

        // Dummy MedalManager
        manager.medalManager = scoreboardGO.AddComponent<MedalManager>();

        // Score and history containers
        manager.scoreTableContent = new GameObject("ScoreTable").transform;
        manager.historyTableContent = new GameObject("HistoryTable").transform;

        // Setup test data
        manager.levels = new List<LevelSummary>
        {
            new LevelSummary
            {
                displayName = "Level 1",
                playerPrefKey = "Level1BestScore",
                isScoreMode = true,
                medalType = MedalType.Score10Based,
                scoreText = new GameObject("ScoreText").AddComponent<Text>(),
                timeText = new GameObject("TimeText").AddComponent<Text>(),
                medalImage = new GameObject("MedalImage").AddComponent<Image>()
            }
        };
    }

    [TearDown]
    public void Teardown()
    {
        PlayerPrefs.DeleteKey("Level1BestScore");
        PlayerPrefs.DeleteKey("Level1ScoreHistory");

        GameObject.DestroyImmediate(scoreboardGO);
    }

    [Test]
    public void PopulateMainScoreboard_ShowsScoreIfExists()
    {
        PlayerPrefs.SetInt("Level1BestScore", 8);

        manager.PopulateMainScoreboard();

        var scoreText = manager.levels[0].scoreText.text;
        Assert.AreEqual("8/10", scoreText);
    }

    [Test]
    public void PopulateMainScoreboard_ShowsDashIfMissing()
    {
        PlayerPrefs.DeleteKey("Level1BestScore");

        manager.PopulateMainScoreboard();

        var scoreText = manager.levels[0].scoreText.text;
        Assert.AreEqual("-", scoreText);
    }

    [Test]
    public void ShowHistory_WithNoHistory_DisablesRows()
    {
        PlayerPrefs.DeleteKey("Level1ScoreHistory");

        var row = new GameObject("Row");
        row.transform.SetParent(manager.historyTableContent);
        row.gameObject.SetActive(true); // Ensure it's visible by default

        // Child: DateText
        var dateGO = new GameObject("DateText");
        dateGO.transform.SetParent(row.transform);
        dateGO.AddComponent<Text>();

        // Child: ScoreText
        var scoreGO = new GameObject("ScoreText");
        scoreGO.transform.SetParent(row.transform);
        scoreGO.AddComponent<Text>();

        // Child: TimeText
        var timeGO = new GameObject("TimeText");
        timeGO.transform.SetParent(row.transform);
        timeGO.AddComponent<Text>();

        // Child: Image
        var imageGO = new GameObject("Image");
        imageGO.transform.SetParent(row.transform);
        imageGO.AddComponent<Image>();

        manager.ShowHistory("Level1Score");

        Assert.IsFalse(manager.historyTableContent.GetChild(0).gameObject.activeSelf);
    }

    [Test]
    public void ShowHistory_SetsAttemptsCanvasActive()
    {
        manager.ShowHistory("Level1Score");

        Assert.IsTrue(manager.attemptsCanvas.activeSelf);
        Assert.IsFalse(manager.scoreboardCanvas.activeSelf);
    }

    [Test]
    public void ShowMainScoreboard_SetsScoreboardCanvasActive()
    {
        manager.scoreboardCanvas.SetActive(false);
        manager.attemptsCanvas.SetActive(true);

        manager.ShowMainScoreboard();

        Assert.IsTrue(manager.scoreboardCanvas.activeSelf);
        Assert.IsFalse(manager.attemptsCanvas.activeSelf);
    }

    [Test]
    public void PopulateMainScoreboard_ShowsFormattedTime_IfExists()
    {
        var timeLevel = new LevelSummary
        {
            displayName = "Level 2",
            playerPrefKey = "Level2BestTime",
            isScoreMode = false,
            medalType = MedalType.TimeStandard,
            timeText = new GameObject("TimeText").AddComponent<Text>(),
            scoreText = new GameObject("ScoreText").AddComponent<Text>(),
            medalImage = new GameObject("MedalImage").AddComponent<Image>()
        };

        manager.levels = new List<LevelSummary> { timeLevel };

        PlayerPrefs.SetFloat("Level2BestTime", 125f); // 2:05

        manager.PopulateMainScoreboard();

        Assert.AreEqual("2:05", timeLevel.timeText.text);
    }

    [Test]
    public void PopulateMainScoreboard_ShowsDash_WhenNoTimeExists()
    {
        var timeLevel = new LevelSummary
        {
            displayName = "Level 2",
            playerPrefKey = "Level2BestTime",
            isScoreMode = false,
            medalType = MedalType.TimeStandard,
            timeText = new GameObject("TimeText").AddComponent<Text>(),
            scoreText = new GameObject("ScoreText").AddComponent<Text>(),
            medalImage = new GameObject("MedalImage").AddComponent<Image>()
        };

        manager.levels = new List<LevelSummary> { timeLevel };

        PlayerPrefs.DeleteKey("Level2BestTime");

        manager.PopulateMainScoreboard();

        Assert.AreEqual("-", timeLevel.timeText.text);
    }

    [Test]
    public void FormatTime_ReturnsCorrectFormat()
    {
        string result = typeof(ScoreboardManager)
            .GetMethod("FormatTime", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .Invoke(manager, new object[] { 143f }) as string;

        Assert.AreEqual("2:23", result);
    }

    [Test]
    public void ShowHistory_UnknownId_LogsWarning()
    {
        LogAssert.Expect(LogType.Warning, "Unknown history ID: InvalidID");
        manager.ShowHistory("InvalidID");
    }

    [Test]
    public void PopulateHistory_DisplaysScoreEntryCorrectly()
    {
        // Add test history
        string testHistory = "2024-06-01,8";
        PlayerPrefs.SetString("Level1ScoreHistory", testHistory);

        // Create UI row
        var row = new GameObject("Row");
        row.transform.SetParent(manager.historyTableContent);

        var dateGO = new GameObject("DateText");
        dateGO.transform.SetParent(row.transform);
        var dateText = dateGO.AddComponent<Text>();

        var scoreGO = new GameObject("ScoreText");
        scoreGO.transform.SetParent(row.transform);
        var scoreText = scoreGO.AddComponent<Text>();

        var timeGO = new GameObject("TimeText");
        timeGO.transform.SetParent(row.transform);
        var timeText = timeGO.AddComponent<Text>();

        var imageGO = new GameObject("Image");
        imageGO.transform.SetParent(row.transform);
        var image = imageGO.AddComponent<Image>();

        // Act
        manager.ShowHistory("Level1Score");

        // Assert
        Assert.AreEqual("8", scoreText.text);
        Assert.IsFalse(timeText.gameObject.activeSelf);
    }

    [Test]
    public void PopulateHistory_DisplaysTimeEntryCorrectly()
    {
        PlayerPrefs.SetString("Level1TimeHistory", "2024-06-02,125");

        var row = new GameObject("Row");
        row.transform.SetParent(manager.historyTableContent);

        var dateGO = new GameObject("DateText");
        dateGO.transform.SetParent(row.transform);
        var dateText = dateGO.AddComponent<Text>();

        var scoreGO = new GameObject("ScoreText");
        scoreGO.transform.SetParent(row.transform);
        var scoreText = scoreGO.AddComponent<Text>();

        var timeGO = new GameObject("TimeText");
        timeGO.transform.SetParent(row.transform);
        var timeText = timeGO.AddComponent<Text>();

        var imageGO = new GameObject("Image");
        imageGO.transform.SetParent(row.transform);
        var image = imageGO.AddComponent<Image>();

        // Act
        manager.ShowHistory("Level1Time");

        // Assert
        Assert.AreEqual("2:05", timeText.text); // 125s = 2:05
        Assert.IsFalse(scoreText.gameObject.activeSelf);
    }

    [Test]
    public void PopulateHistory_DisplaysLevelStandardModeLabelCorrectly()
    {

        manager.ShowHistory("Level6Score");

        Assert.AreEqual("Level 6: Standard Mode", manager.selectedLevelText.text);
    }

    [Test]
    public void PopulateHistory_DisplaysLevelTimeModeLabelCorrectly()
    {

        manager.ShowHistory("Level5Time");

        Assert.AreEqual("Level 5: Time Mode", manager.selectedLevelText.text);
    }

    [Test]
    public void PopulateHistory_DisplaysDateOfEntry()
    {
        PlayerPrefs.SetString("Level3TimeHistory", "2024-06-03,100");

        var row = new GameObject("Row");
        row.transform.SetParent(manager.historyTableContent);

        var dateGO = new GameObject("DateText");
        dateGO.transform.SetParent(row.transform);
        var dateText = dateGO.AddComponent<Text>();

        var scoreGO = new GameObject("ScoreText");
        scoreGO.transform.SetParent(row.transform);
        var scoreText = scoreGO.AddComponent<Text>();

        var timeGO = new GameObject("TimeText");
        timeGO.transform.SetParent(row.transform);
        var timeText = timeGO.AddComponent<Text>();

        var imageGO = new GameObject("Image");
        imageGO.transform.SetParent(row.transform);
        var image = imageGO.AddComponent<Image>();

        manager.ShowHistory("Level3Time");

        Assert.AreEqual("2024-06-03", dateText.text);
    }

}
