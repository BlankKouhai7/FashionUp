using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.TestTools;
using System.Reflection;
using System.Linq;

[Category("Level 1 Time Trial Tests")]
public class TTProgressTrackerTests
{
    private TTProgressTracker mockProgressTracker;

    private GameObject progressTrackerGO;

    private GameObject progressStatusGO; 

    [SetUp]
    public void SetUp()
    {
        if (progressTrackerGO != null)
        {
            GameObject.DestroyImmediate(progressTrackerGO);
            GameObject.DestroyImmediate(progressStatusGO);
            GameObject.DestroyImmediate(mockProgressTracker.quizPage);
            GameObject.DestroyImmediate(mockProgressTracker.resultsPage);

        }

        progressTrackerGO = new GameObject("progressTracker");
        mockProgressTracker = progressTrackerGO.AddComponent<TTProgressTracker>();

        // mock gameobjs passed into progressTracker serialized fields
        progressStatusGO = new GameObject("progressStatus");
        mockProgressTracker.progressStatus = progressStatusGO.AddComponent<TextMeshProUGUI>(); 

        mockProgressTracker.quizPage = new GameObject("quizPage");
        mockProgressTracker.resultsPage = new GameObject("resultsPage");

        TTcheckAnswer.userAnswer = "";

        mockProgressTracker.gameObject.SetActive(false);

        // reset progressTracker static vars
        TTProgressTracker.progress = 1;
        TTProgressTracker.currentIndex = 0;
        TTcheckAnswer.userAnswer = "";
    }

    // runs at the end, after all tests have run
    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        GameObject.DestroyImmediate(progressTrackerGO);
        GameObject.DestroyImmediate(progressStatusGO);
        GameObject.DestroyImmediate(mockProgressTracker.quizPage);
        GameObject.DestroyImmediate(mockProgressTracker.resultsPage);

        // reset progressTracker static vars
        TTProgressTracker.progress = 1;
        TTProgressTracker.currentIndex = 0;
        TTcheckAnswer.userAnswer = "";

    }


    [Test]
    public void nextQuestion_DisplaysResultsPage_AndStopsTimer_WhenProgressIs10()
    {
        // Arrange
        TTProgressTracker.progress = 11;

        // Act 
        mockProgressTracker.nextQuestion();

        // Assert 
        Assert.True(mockProgressTracker.resultsPage.activeSelf);
        Assert.False(mockProgressTracker.quizPage.activeSelf);
        Assert.False(timerTT.isRunning);
        
    }


    [Test]
    public void redoQuiz_ResetsProgressAndTimer()
    {
        // Arrange
        TTProgressTracker.progress = 10;
        TTProgressTracker.currentIndex = 9;

        timerTT.currentTime = 10f;

        // Act
        mockProgressTracker.redoQuiz();

        // Assert
        Assert.AreEqual(1, TTProgressTracker.progress);
        Assert.AreEqual(0, TTProgressTracker.currentIndex);
        Assert.AreEqual(0f, timerTT.currentTime);

    }


    [Test]
    public void redoQuiz_DisplaysQuizPage_AndHidesResultsPage()
    {
        // Arrange
        mockProgressTracker.resultsPage.SetActive(true);
        mockProgressTracker.quizPage.SetActive(false);

        // Act
        mockProgressTracker.redoQuiz();

        // Assert
        Assert.True(mockProgressTracker.quizPage.activeSelf);
        Assert.False(mockProgressTracker.resultsPage.activeSelf);

    }

    [UnityTest]
    public IEnumerator Start_DisplaysCorrectProgressTextAndResetsUserAnswer_AfterCallingNextQuestion()
    {
        // Arrange
        TTcheckAnswer.userAnswer = "A selected answer";

        // its possible the game objs are still destroyed when this test runs
        // since it is a coroutine, resulting in error. If game objs are still
        // destroyed, rerun setup 
        if (mockProgressTracker == null)
        {
            SetUp();
        }
        // Act
        mockProgressTracker.nextQuestion();
        mockProgressTracker.gameObject.SetActive(true);

        // waits for one frame to allow Start() to run
        yield return null;

        // Assert

        // TTcheckAnswer.userAnswer = "";
        Assert.AreEqual("", TTcheckAnswer.userAnswer);

        // progressStatus.text = "Question: " + progress.ToString() + "/10";  
        Assert.AreEqual("Question: 1/10", mockProgressTracker.progressStatus.text);

    }

    [UnityTest]
    public IEnumerator Start_SetsUpQuizPage_AtStartOfQuiz()
    {
        // Arrange

        // its possible the game objs are still destroyed when this test runs
        // since it is a coroutine, resulting in error. If game objs are still
        // destroyed, rerun setup 
        if (mockProgressTracker == null)
        {
            SetUp();
        }

        // Act
        mockProgressTracker.gameObject.SetActive(true);
        // waits for one frame to allow Start() to run
        yield return null;

        // Assert

        // TTcheckAnswer.userAnswer = "";
        Assert.AreEqual("", TTcheckAnswer.userAnswer);

        // progressStatus.text = "Question: " + progress.ToString() + "/10";  
        Assert.AreEqual("Question: 1/10", mockProgressTracker.progressStatus.text);

        // if (progress <= 10) { quizPage.SetActive(true); }
        Assert.True(mockProgressTracker.quizPage.activeSelf);

    }

} 