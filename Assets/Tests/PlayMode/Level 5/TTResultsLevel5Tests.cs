using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.TestTools;
using System.Reflection;
using System.Linq;

[Category("Level 5 Time Trial Tests")]
public class TTResultsLevel5Tests
{
    
    private TTResultsChapter5 mockResults;
    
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

    private float savedBestTime;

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
        mockResults = resultsGO.AddComponent<TTResultsChapter5>();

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

        savedBestTime = PlayerPrefs.HasKey("Level5BestTime") ? PlayerPrefs.GetFloat("Level5BestTime") : -1f;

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

        // restore saved best time if exists
        if (savedBestTime > -1f)
        {
            PlayerPrefs.SetFloat("Level5BestTime", savedBestTime);
        }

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
    public IEnumerator Start_SetsDiamondSpriteFor15Seconds_AndGivesCorrectFeedback()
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
        Assert.True(mockResults.feedback.text.Contains("Blazing fast!"));

    }

    [UnityTest]
    public IEnumerator Start_SetsGoldSpriteFor20Seconds_AndGivesCorrectFeedback()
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
        Assert.True(mockResults.feedback.text.Contains("Great job!"));

    }

    [UnityTest]
    public IEnumerator Start_SetsSilverSpriteFor25Seconds_AndGivesCorrectFeedback()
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
        Assert.True(mockResults.feedback.text.Contains("Solid speed!"));
    }

    [UnityTest]
    public IEnumerator Start_SetsBronzeSpriteFor30Seconds_AndGivesCorrectFeedback()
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
        Assert.True(mockResults.feedback.text.Contains("Just in time!"));
    }

    [UnityTest]
    public IEnumerator Start_SetsRustSpriteFor31Seconds_AndGivesCorrectFeedback()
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
        Assert.True(mockResults.feedback.text.Contains("You stayed with it!"));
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

    [Test]
    public void updateTime_UpdatesBestTime_IfCurrentTimeIsShorter()
    {
        // Arrange

        // its possible the game objs are still destroyed when this test runs
        // since it is a coroutine, resulting in error. If game objs are still
        // destroyed, rerun setup 
        if (mockResults == null)
        {
            SetUp();
        }

        PlayerPrefs.SetFloat("Level5BestTime", 11f);

        // Act
        timerTT.currentTime = 10f;
        mockResults.updateTime();

        // Assert
        Assert.AreEqual(10f, PlayerPrefs.GetFloat("Level5BestTime"));
    }

}