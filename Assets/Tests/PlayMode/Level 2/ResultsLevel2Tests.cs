using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.TestTools;
using System.Reflection;
using System.Linq;

[Category("Level 2 Standard Quiz Tests")]
public class ResultsLevel2Tests
{
    
    private resultsChapter2 mockResults;
    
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

        resultsGO = new GameObject("results");
        mockResults = resultsGO.AddComponent<resultsChapter2>();

        // mock gameobjs passed into results serialized fields
        scoreGO = new GameObject("score");
        mockResults.score = scoreGO.AddComponent<TextMeshProUGUI>();

        feedbackGO = new GameObject("feedback");
        mockResults.feedback = feedbackGO.AddComponent<TextMeshProUGUI>();

        medalFromScoreGO = new GameObject("medalFromScore");
        mockResults.medalFromScore = medalFromScoreGO.AddComponent<Image>();

        highScoreGO = new GameObject("highScore");
        mockResults.highScore = highScoreGO.AddComponent<TextMeshProUGUI>();

        restartLevelGO = new GameObject("restartLevel");
        mockResults.restartLevel = restartLevelGO.AddComponent<Button>();

        progressTrackerChapter2.currentScore = 0;
        
        diamondSprite = Resources.Load<Sprite>("Medals/Diamond");
        goldSprite = Resources.Load<Sprite>("Medals/Gold");
        silverSprite = Resources.Load<Sprite>("Medals/Silver");
        bronzeSprite = Resources.Load<Sprite>("Medals/Bronze");
        rustySprite = Resources.Load<Sprite>("Medals/Rust");

        mockResults.gameObject.SetActive(false);

        savedBestScore = PlayerPrefs.HasKey("Level2BestScore") ? PlayerPrefs.GetInt("Level2BestScore") : -1;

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
        progressTrackerChapter2.currentScore = 0;

        // restore saved best score if exists
        if (savedBestScore > -1)
        {
            PlayerPrefs.SetInt("Level2BestScore", savedBestScore);
        }

    }

    [UnityTest]
    public IEnumerator Start_UpdatesScoreAndFeedbackText()
    {
        // Arrange

        // its possible the game objs are still destroyed when this test runs
        // since it is a coroutine, resulting in error. If game objs are still
        // destroyed, rerun setup 
        if (mockResults == null)
        {
            SetUp();
        }

        mockResults.feedback.text = "";
        mockResults.score.text = "";
        mockResults.highScore.text = "";

        // Act
        mockResults.gameObject.SetActive(true);
        yield return null;

        Debug.Log(mockResults.feedback.text);
        Debug.Log(mockResults.score.text);
        Debug.Log(mockResults.highScore.text);

        // Assert
        Assert.IsNotEmpty(mockResults.feedback.text);
        Assert.True(mockResults.score.text.Contains("You scored: 0"));
        Assert.True(mockResults.highScore.text.Contains("Your best score is: "));

    }


    [UnityTest]
    public IEnumerator Start_SetsDiamondSpriteForScore10_AndGivesCorrectFeedback()
    {
        // Arrange

        // its possible the game objs are still destroyed when this test runs
        // since it is a coroutine, resulting in error. If game objs are still
        // destroyed, rerun setup 
        if (mockResults == null)
        {
            SetUp();
        }

        progressTrackerChapter2.currentScore = 10;

        // Act
        mockResults.gameObject.SetActive(true);
        yield return null;

        // Assert
        Assert.AreEqual(diamondSprite, mockResults.medalFromScore.sprite);
        Assert.True(mockResults.feedback.text.Contains("Perfect!"));

    }

    [UnityTest]
    public IEnumerator Start_SetsGoldSpriteForScore9_AndGivesCorrectFeedback()
    {
        // Arrange

        // its possible the game objs are still destroyed when this test runs
        // since it is a coroutine, resulting in error. If game objs are still
        // destroyed, rerun setup 
        if (mockResults == null)
        {
            SetUp();
        }

        progressTrackerChapter2.currentScore = 9;

        // Act
        mockResults.gameObject.SetActive(true);
        yield return null;

        // Assert
        Assert.AreEqual(goldSprite, mockResults.medalFromScore.sprite);
        Assert.True(mockResults.feedback.text.Contains("Well done!"));

    }

    [UnityTest]
    public IEnumerator Start_SetsSilverSpriteForScore7_AndGivesCorrectFeedback()
    {
        // Arrange

        // its possible the game objs are still destroyed when this test runs
        // since it is a coroutine, resulting in error. If game objs are still
        // destroyed, rerun setup 
        if (mockResults == null)
        {
            SetUp();
        }

        progressTrackerChapter2.currentScore = 7;

        // Act
        mockResults.gameObject.SetActive(true);
        yield return null;

        // Assert
        Assert.AreEqual(silverSprite, mockResults.medalFromScore.sprite);
        Assert.True(mockResults.feedback.text.Contains("Great work!"));
    }

    [UnityTest]
    public IEnumerator Start_SetsBronzeSpriteForScore5_AndGivesCorrectFeedback()
    {
        // Arrange

        // its possible the game objs are still destroyed when this test runs
        // since it is a coroutine, resulting in error. If game objs are still
        // destroyed, rerun setup 
        if (mockResults == null)
        {
            SetUp();
        }

        progressTrackerChapter2.currentScore = 5;

        // Act
        mockResults.gameObject.SetActive(true);
        yield return null;

        // Assert
        Assert.AreEqual(bronzeSprite, mockResults.medalFromScore.sprite);
        Assert.True(mockResults.feedback.text.Contains("Nice try!"));
    }

    [UnityTest]
    public IEnumerator Start_SetsRustSpriteForScore4_AndGivesCorrectFeedback()
    {
        // Arrange

        // its possible the game objs are still destroyed when this test runs
        // since it is a coroutine, resulting in error. If game objs are still
        // destroyed, rerun setup 
        if (mockResults == null)
        {
            SetUp();
        }

        progressTrackerChapter2.currentScore = 4;

        // Act
        mockResults.gameObject.SetActive(true);
        yield return null;

        // Assert
        Assert.AreEqual(rustySprite, mockResults.medalFromScore.sprite);
        Assert.True(mockResults.feedback.text.Contains("Good effort!"));
    }


    [Test]
    public void updateScore_UpdatesBestScore_IfCurrentScoreIsGreater()
    {
        // Arrange

        // its possible the game objs are still destroyed when this test runs
        // since it is a coroutine, resulting in error. If game objs are still
        // destroyed, rerun setup 
        if (mockResults == null)
        {
            SetUp();
        }

        PlayerPrefs.SetInt("Level2BestScore", 9);

        // Act
        progressTrackerChapter2.currentScore = 10;
        mockResults.updateScore();

        // Assert
        Assert.AreEqual(10, PlayerPrefs.GetInt("Level2BestScore"));
    }

}