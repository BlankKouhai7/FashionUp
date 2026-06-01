using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.TestTools;
using System.Reflection;
using System.Linq;

[Category("Level 4 Time Trial Tests")]
public class TTResultsLevel4Tests
{
    
    private TTResultsChapter4 mockResults;
    
    private GameObject resultsGO;

    private GameObject timeTakenGO;

    private GameObject feedbackGO;

    private GameObject medalFromScoreGO;

    private GameObject fastestTimeGO;

    private GameObject restartLevelGO;

    private Sprite diamondSprite;

    private Sprite goldSprite;

    private Sprite silverSprite;

    private Sprite bronzeSprite;

    private Sprite rustySprite;

    [UnitySetUp]
    public IEnumerator SetUp()
    {
        if (resultsGO != null)
        {
            GameObject.DestroyImmediate(resultsGO);
            GameObject.DestroyImmediate(timeTakenGO);
            GameObject.DestroyImmediate(feedbackGO);
            GameObject.DestroyImmediate(medalFromScoreGO);
            GameObject.DestroyImmediate(fastestTimeGO);
            GameObject.DestroyImmediate(restartLevelGO);
        }

        resultsGO = new GameObject("results");
        mockResults = resultsGO.AddComponent<TTResultsChapter4>();

        // mock gameobjs passed into results serialized fields
        timeTakenGO = new GameObject("timeTaken");
        mockResults.timeTaken = timeTakenGO.AddComponent<TextMeshProUGUI>();

        feedbackGO = new GameObject("feedback");
        mockResults.feedback = feedbackGO.AddComponent<TextMeshProUGUI>();

        medalFromScoreGO = new GameObject("medalFromScore");
        mockResults.medalFromScore = medalFromScoreGO.AddComponent<Image>();

        fastestTimeGO = new GameObject("fastestTime");
        mockResults.fastestTime = fastestTimeGO.AddComponent<TextMeshProUGUI>();

        restartLevelGO = new GameObject("restartLevel");
        mockResults.restartLevel = restartLevelGO.AddComponent<Button>();

        timerTT.currentTime = 0f;
        
        diamondSprite = Resources.Load<Sprite>("Medals/Diamond");
        goldSprite = Resources.Load<Sprite>("Medals/Gold");
        silverSprite = Resources.Load<Sprite>("Medals/Silver");
        bronzeSprite = Resources.Load<Sprite>("Medals/Bronze");
        rustySprite = Resources.Load<Sprite>("Medals/Rust");

        mockResults.gameObject.SetActive(false);

        yield return new WaitForSeconds(1f);
    }

    // runs at the end, after all tests have run
    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        GameObject.DestroyImmediate(resultsGO);
        GameObject.DestroyImmediate(timeTakenGO);
        GameObject.DestroyImmediate(feedbackGO);
        GameObject.DestroyImmediate(medalFromScoreGO);
        GameObject.DestroyImmediate(fastestTimeGO);
        GameObject.DestroyImmediate(restartLevelGO);

        // reset timerTT static vars
        timerTT.currentTime = 0f;

    }

    [UnityTest]
    public IEnumerator Start_UpdatesTimeAndFeedbackText()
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
        mockResults.timeTaken.text = "";
        mockResults.fastestTime.text = "";

        // Act
        mockResults.gameObject.SetActive(true);
        yield return null;

        Debug.Log(mockResults.feedback.text);
        Debug.Log(mockResults.timeTaken.text);
        Debug.Log(mockResults.fastestTime.text);

        // Assert
        Assert.IsNotEmpty(mockResults.feedback.text);
        Assert.True(mockResults.timeTaken.text.Contains("Your time was: 00:00"));
        Assert.True(mockResults.fastestTime.text.Contains("Your fastest time is: "));

    }


    [UnityTest]
    public IEnumerator Start_SetsDiamondSpriteFor15Seconds()
    {
        // Arrange

        // its possible the game objs are still destroyed when this test runs
        // since it is a coroutine, resulting in error. If game objs are still
        // destroyed, rerun setup 
        if (mockResults == null)
        {
            SetUp();
        }

        timerTT.currentTime = 15f;

        // Act
        mockResults.gameObject.SetActive(true);
        yield return null;

        // Assert
        Assert.AreEqual(diamondSprite, mockResults.medalFromScore.sprite);

    }

    [UnityTest]
    public IEnumerator Start_SetsGoldSpriteFor20Seconds()
    {
        // Arrange

        // its possible the game objs are still destroyed when this test runs
        // since it is a coroutine, resulting in error. If game objs are still
        // destroyed, rerun setup 
        if (mockResults == null)
        {
            SetUp();
        }

        timerTT.currentTime = 20f;

        // Act
        mockResults.gameObject.SetActive(true);
        yield return null;

        // Assert
        Assert.AreEqual(goldSprite, mockResults.medalFromScore.sprite);

    }

    [UnityTest]
    public IEnumerator Start_SetsSilverSpriteFor25Seconds()
    {
        // Arrange

        // its possible the game objs are still destroyed when this test runs
        // since it is a coroutine, resulting in error. If game objs are still
        // destroyed, rerun setup 
        if (mockResults == null)
        {
            SetUp();
        }

        timerTT.currentTime = 25f;

        // Act
        mockResults.gameObject.SetActive(true);
        yield return null;

        // Assert
        Assert.AreEqual(silverSprite, mockResults.medalFromScore.sprite);
    }

    [UnityTest]
    public IEnumerator Start_SetsBronzeSpriteFor30Seconds()
    {
        // Arrange

        // its possible the game objs are still destroyed when this test runs
        // since it is a coroutine, resulting in error. If game objs are still
        // destroyed, rerun setup 
        if (mockResults == null)
        {
            SetUp();
        }

        timerTT.currentTime = 30f;

        // Act
        mockResults.gameObject.SetActive(true);
        yield return null;

        // Assert
        Assert.AreEqual(bronzeSprite, mockResults.medalFromScore.sprite);
    }

    [UnityTest]
    public IEnumerator Start_SetsRustSpriteFor31Seconds()
    {
        // Arrange

        // its possible the game objs are still destroyed when this test runs
        // since it is a coroutine, resulting in error. If game objs are still
        // destroyed, rerun setup 
        if (mockResults == null)
        {
            SetUp();
        }

        timerTT.currentTime = 31f;

        // Act
        mockResults.gameObject.SetActive(true);
        yield return null;

        // Assert
        Assert.AreEqual(rustySprite, mockResults.medalFromScore.sprite);
    }


    [Test]
    public void getTimeFeedback_ReturnsCorrectFeedbackText_BasedOnTime()
    {
        // Arrange

        // its possible the game objs are still destroyed when this test runs
        // since it is a coroutine, resulting in error. If game objs are still
        // destroyed, rerun setup 
        if (mockResults == null)
        {
            SetUp();
        }

        var time1 = 15f;
        var time2 = 20f;

        // Act
        var feedbackText1 = mockResults.getTimeFeedback(time1);
        var feedbackText2 = mockResults.getTimeFeedback(time2);

        Debug.Log(feedbackText1);
        Debug.Log(feedbackText2);

        // Assert
        Assert.True(feedbackText1.Contains("Blazing fast!"));
        Assert.True(feedbackText2.Contains("Great job!"));


    }

    [Test]
    public void GetFormattedTime_FormatsTimeCorrectly()
    {
        // Arrange
        var time1 = 0f;
        var time2 = 15f;
        var time3 = 123f;

        // Act
        var formattedTime1 = mockResults.GetFormattedTime(time1);
        var formattedTime2 = mockResults.GetFormattedTime(time2);
        var formattedTime3 = mockResults.GetFormattedTime(time3);

        // Assert
        Assert.AreEqual("00:00", formattedTime1);
        Assert.AreEqual("00:15", formattedTime2);
        Assert.AreEqual("02:03", formattedTime3);

    }

}