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
public class TTProgressTrackerLevel5Tests
{
    private TTProgressTrackerChapter5 mockProgressTracker;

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
        mockProgressTracker = progressTrackerGO.AddComponent<TTProgressTrackerChapter5>();

        // mock gameobjs passed into progressTracker serialized fields
        progressStatusGO = new GameObject("progressStatus");
        mockProgressTracker.progressStatus = progressStatusGO.AddComponent<TextMeshProUGUI>(); 

        mockProgressTracker.quizPage = new GameObject("quizPage");
        mockProgressTracker.resultsPage = new GameObject("resultsPage");

        mockProgressTracker.gameObject.SetActive(false);

        // reset progressTracker static vars
        TTProgressTrackerChapter5.progress = 1;
        TTProgressTrackerChapter5.currentIndex = 0;
        TTcheckAnswerChapter5.userAnswer = "";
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
        TTProgressTrackerChapter5.progress = 1;
        TTProgressTrackerChapter5.currentIndex = 0;
        TTcheckAnswerChapter5.userAnswer = "";

    }


    [Test]
    public void nextQuestion_DisplaysResultsPage_AndStopsTimer_WhenProgressIs10()
    {
        // Arrange
        TTProgressTrackerChapter5.progress = 11;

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
        TTProgressTrackerChapter5.progress = 10;
        TTProgressTrackerChapter5.currentIndex = 9;

        timerTT.currentTime = 10f;

        // Act
        mockProgressTracker.redoQuiz();

        // Assert
        Assert.AreEqual(1, TTProgressTrackerChapter5.progress);
        Assert.AreEqual(0, TTProgressTrackerChapter5.currentIndex);
        Assert.AreEqual(0f, timerTT.currentTime);

    }


    [UnityTest]
    public IEnumerator Start_DisplaysQuizPage_AndHidesResultsPage()
    {
        // Arrange
        mockProgressTracker.resultsPage.SetActive(true);
        mockProgressTracker.quizPage.SetActive(false);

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
        Assert.True(mockProgressTracker.quizPage.activeSelf);
        Assert.False(mockProgressTracker.resultsPage.activeSelf);

    }

    [UnityTest]
    public IEnumerator Start_DisplaysCorrectProgressTextAndResetsUserAnswer_AfterCallingNextQuestion()
    {
        // Arrange
        TTcheckAnswerChapter5.userAnswer = "A selected answer";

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
        Assert.AreEqual("", TTcheckAnswerChapter5.userAnswer);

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
        Assert.AreEqual("", TTcheckAnswerChapter5.userAnswer);

        // progressStatus.text = "Question: " + progress.ToString() + "/10";  
        Assert.AreEqual("Question: 1/10", mockProgressTracker.progressStatus.text);

        // if (progress <= 10) { quizPage.SetActive(true); }
        Assert.True(mockProgressTracker.quizPage.activeSelf);

    }

} 