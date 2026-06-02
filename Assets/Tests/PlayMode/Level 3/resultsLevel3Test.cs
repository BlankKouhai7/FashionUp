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

    [SetUp]
    public void SetUp()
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

        //Debug.Log(mockResults.feedback.text);
        //Debug.Log(mockResults.score.text);
        //Debug.Log(mockResults.highScore.text);

        // Assert
        Assert.IsNotEmpty(mockResultsLevel3.feedback.text);
        Assert.True(mockResultsLevel3.score.text.Contains("You scored: 0"));
        Assert.True(mockResultsLevel3.highScore.text.Contains("Your best score is: "));

    }


    [UnityTest]
    public IEnumerator Start_SetsDiamondSpriteForScore10()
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

    }

    [UnityTest]
    public IEnumerator Start_SetsGoldSpriteForScore9()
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

    }

    [UnityTest]
    public IEnumerator Start_SetsSilverSpriteForScore7()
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
    }

    [UnityTest]
    public IEnumerator Start_SetsBronzeSpriteForScore5()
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
    }

    [UnityTest]
    public IEnumerator Start_SetsRustSpriteForScore4()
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
    }


    [Test]
    public void addFeedback_ReturnsCorrectFeedbackText_BasedOnScore()
    {
        // Arrange

        // its possible the game objs are still destroyed when this test runs
        // since it is a coroutine, resulting in error. If game objs are still
        // destroyed, rerun setup 
        if (mockResultsLevel3 == null)
        {
            SetUp();
        }

        var score1 = 10;
        var score2 = 8;

        // Act
        var feedbackText1 = mockResultsLevel3.addFeedback(score1);
        var feedbackText2 = mockResultsLevel3.addFeedback(score2);

        //Debug.Log(feedbackText1);
        //Debug.Log(feedbackText2);

        // Assert
        Assert.True(feedbackText1.Contains("Perfect!"));
        Assert.True(feedbackText2.Contains("Great work"));


    }

}