using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.TestTools;

[Category("Level 3 Standard Quiz Tests")]
public class ResultsLevel3Tests
{
    
    private resultsLevel3 mockResultsLevel3;
    
    private GameObject resultsGO;

    private GameObject scoreGO;

    private GameObject feedbackGO;

    private GameObject medalFromScoreGO;

    private GameObject highScoreGO;

    private GameObject restartLevelGO;

    private Sprite diamondSprite;

    private Sprite goldSprite;

    private Sprite silverSprite;

    private Sprite bronzeSprite;

    private Sprite rustySprite;

    private int savedBestScore;

    [UnitySetUp]
    public IEnumerator SetUp()
    {
        if (resultsGO != null)
        {
            GameObject.DestroyImmediate(resultsGO);
            GameObject.DestroyImmediate(scoreGO);
            GameObject.DestroyImmediate(feedbackGO);
            GameObject.DestroyImmediate(medalFromScoreGO);
            GameObject.DestroyImmediate(highScoreGO);
            GameObject.DestroyImmediate(restartLevelGO);
        }

        resultsGO = new GameObject("resultsLevel3");
        mockResultsLevel3 = resultsGO.AddComponent<resultsLevel3>();

        // mock gameobjs passed into results serialized fields
        scoreGO = new GameObject("score");
        mockResultsLevel3.score = scoreGO.AddComponent<TextMeshProUGUI>();

        feedbackGO = new GameObject("feedback");
        mockResultsLevel3.feedback = feedbackGO.AddComponent<TextMeshProUGUI>();

        medalFromScoreGO = new GameObject("medalFromScore");
        mockResultsLevel3.medalFromScore = medalFromScoreGO.AddComponent<Image>();

        highScoreGO = new GameObject("highScore");
        mockResultsLevel3.highScore = highScoreGO.AddComponent<TextMeshProUGUI>();

        restartLevelGO = new GameObject("restartLevel");
        mockResultsLevel3.restartLevel = restartLevelGO.AddComponent<Button>();

        progressTrackerLevel3.currentScore = 0;
        
        diamondSprite = Resources.Load<Sprite>("Medals/Diamond");
        goldSprite = Resources.Load<Sprite>("Medals/Gold");
        silverSprite = Resources.Load<Sprite>("Medals/Silver");
        bronzeSprite = Resources.Load<Sprite>("Medals/Bronze");
        rustySprite = Resources.Load<Sprite>("Medals/Rust");

        mockResultsLevel3.gameObject.SetActive(false);

        savedBestScore = PlayerPrefs.HasKey("Level3BestScore") ? PlayerPrefs.GetInt("Level3BestScore") : -1;

        yield return new WaitForSeconds(1f);

    }

    // runs at the end, after all tests have run
    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        GameObject.DestroyImmediate(resultsGO);
        GameObject.DestroyImmediate(scoreGO);
        GameObject.DestroyImmediate(feedbackGO);
        GameObject.DestroyImmediate(medalFromScoreGO);
        GameObject.DestroyImmediate(highScoreGO);
        GameObject.DestroyImmediate(restartLevelGO);

        // reset progressTracker static vars
        progressTrackerLevel3.currentScore = 0;

        // restore saved best score if exists
        if (savedBestScore > -1)
        {
            PlayerPrefs.SetInt("Level3BestScore", savedBestScore);
        }

    }

    [UnityTest]
    public IEnumerator Start_UpdatesScoreAndFeedbackText()
    {
        // Arrange

        // its possible the game objs are still destroyed when this test runs
        // since it is a coroutine, resulting in error. If game objs are still
        // destroyed, rerun setup 
        if (mockResultsLevel3 == null)
        {
            SetUp();
        }

        mockResultsLevel3.feedback.text = "";
        mockResultsLevel3.score.text = "";
        mockResultsLevel3.highScore.text = "";

        // Act
        mockResultsLevel3.gameObject.SetActive(true);
        yield return null;

        // Assert
        Assert.IsNotEmpty(mockResultsLevel3.feedback.text);
        Assert.True(mockResultsLevel3.score.text.Contains("You scored: 0"));
        Assert.True(mockResultsLevel3.highScore.text.Contains("Your best score is: "));

    }


    [UnityTest]
    public IEnumerator Start_SetsDiamondSpriteForScore10_AndGivesCorrectFeedback()
    {
        // Arrange

        // its possible the game objs are still destroyed when this test runs
        // since it is a coroutine, resulting in error. If game objs are still
        // destroyed, rerun setup 
        if (mockResultsLevel3 == null)
        {
            SetUp();
        }

        progressTrackerLevel3.currentScore = 10;

        // Act
        mockResultsLevel3.gameObject.SetActive(true);
        yield return null;

        // Assert
        Assert.AreEqual(diamondSprite, mockResultsLevel3.medalFromScore.sprite);
        Assert.True(mockResultsLevel3.feedback.text.Contains("Perfect!"));

    }

    [UnityTest]
    public IEnumerator Start_SetsGoldSpriteForScore9_AndGivesCorrectFeedback()
    {
        // Arrange

        // its possible the game objs are still destroyed when this test runs
        // since it is a coroutine, resulting in error. If game objs are still
        // destroyed, rerun setup 
        if (mockResultsLevel3 == null)
        {
            SetUp();
        }

        progressTrackerLevel3.currentScore = 9;

        // Act
        mockResultsLevel3.gameObject.SetActive(true);
        yield return null;

        // Assert
        Assert.AreEqual(goldSprite, mockResultsLevel3.medalFromScore.sprite);
        Assert.True(mockResultsLevel3.feedback.text.Contains("Well done!"));

    }

    [UnityTest]
    public IEnumerator Start_SetsSilverSpriteForScore7_AndGivesCorrectFeedback()
    {
        // Arrange

        // its possible the game objs are still destroyed when this test runs
        // since it is a coroutine, resulting in error. If game objs are still
        // destroyed, rerun setup 
        if (mockResultsLevel3 == null)
        {
            SetUp();
        }

        progressTrackerLevel3.currentScore = 7;

        // Act
        mockResultsLevel3.gameObject.SetActive(true);
        yield return null;

        // Assert
        Assert.AreEqual(silverSprite, mockResultsLevel3.medalFromScore.sprite);
        Assert.True(mockResultsLevel3.feedback.text.Contains("Great work!"));
    }

    [UnityTest]
    public IEnumerator Start_SetsBronzeSpriteForScore5_AndGivesCorrectFeedback()
    {
        // Arrange

        // its possible the game objs are still destroyed when this test runs
        // since it is a coroutine, resulting in error. If game objs are still
        // destroyed, rerun setup 
        if (mockResultsLevel3 == null)
        {
            SetUp();
        }

        progressTrackerLevel3.currentScore = 5;

        // Act
        mockResultsLevel3.gameObject.SetActive(true);
        yield return null;

        // Assert
        Assert.AreEqual(bronzeSprite, mockResultsLevel3.medalFromScore.sprite);
        Assert.True(mockResultsLevel3.feedback.text.Contains("Nice try!"));
    }

    [UnityTest]
    public IEnumerator Start_SetsRustSpriteForScore4_AndGivesCorrectFeedback()
    {
        // Arrange

        // its possible the game objs are still destroyed when this test runs
        // since it is a coroutine, resulting in error. If game objs are still
        // destroyed, rerun setup 
        if (mockResultsLevel3 == null)
        {
            SetUp();
        }

        progressTrackerLevel3.currentScore = 4;

        // Act
        mockResultsLevel3.gameObject.SetActive(true);
        yield return null;

        // Assert
        Assert.AreEqual(rustySprite, mockResultsLevel3.medalFromScore.sprite);
        Assert.True(mockResultsLevel3.feedback.text.Contains("Good effort!"));
    }


    [Test]
    public void updateScore_UpdatesBestScore_IfCurrentScoreIsGreater()
    {
        // Arrange

        // its possible the game objs are still destroyed when this test runs
        // since it is a coroutine, resulting in error. If game objs are still
        // destroyed, rerun setup 
        if (mockResultsLevel3 == null)
        {
            SetUp();
        }

        PlayerPrefs.SetInt("Level3BestScore", 9);

        // Act
        progressTrackerLevel3.currentScore = 10;
        mockResultsLevel3.updateScore();

        // Assert
        Assert.AreEqual(10, PlayerPrefs.GetInt("Level3BestScore"));
    }

}