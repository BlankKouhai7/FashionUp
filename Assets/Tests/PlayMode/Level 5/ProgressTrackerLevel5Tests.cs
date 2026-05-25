using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.TestTools;
using System.Reflection;
using System.Linq;

[Category("Level 5 Standard Quiz Tests")]
public class ProgressTrackerLevel5Tests
{
    private progressTrackerChapter5 mockProgressTracker;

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
        mockProgressTracker = progressTrackerGO.AddComponent<progressTrackerChapter5>();

        // mock gameobjs passed into progressTracker serialized fields
        progressStatusGO = new GameObject("progressStatus");
        mockProgressTracker.progressStatus = progressStatusGO.AddComponent<TextMeshProUGUI>(); 

        mockProgressTracker.quizPage = new GameObject("quizPage");
        mockProgressTracker.resultsPage = new GameObject("resultsPage");

        checkAnswerChapter5.userAnswer = "";

        mockProgressTracker.gameObject.SetActive(false);

        // reset progressTracker static vars
        progressTrackerChapter5.progress = 1;
        progressTrackerChapter5.currentScore = 0;
        progressTrackerChapter5.currentIndex = 0;
        checkAnswerChapter5.userAnswer = "";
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
        progressTrackerChapter5.progress = 1;
        progressTrackerChapter5.currentScore = 0;
        progressTrackerChapter5.currentIndex = 0;
        checkAnswerChapter5.userAnswer = "";

    }


    [Test]
    public void nextQuestion_IncrementsQuestion_WhileProgressLessThan10()
    {
        // Arrange - no need to arrange data, as this tests the modification of 
        // initial values of progressTracker static vars after calling nextQuestion() 

        // Act 
        mockProgressTracker.nextQuestion();

        // Assert 
        Assert.AreEqual(2, progressTrackerChapter5.progress);
        Assert.AreEqual(1, progressTrackerChapter5.currentIndex);

    }

    [Test]
    public void nextQuestion_DisplaysResultsPage_WhenProgressIs10()
    {
        // Arrange
        progressTrackerChapter5.progress = 10;

        // Act 
        mockProgressTracker.nextQuestion();

        // Assert 
        Assert.True(mockProgressTracker.resultsPage.activeSelf);
        Assert.False(mockProgressTracker.quizPage.activeSelf);
        
    }


    [Test]
    public void redoQuiz_ResetsProgress()
    {
        // Arrange
        progressTrackerChapter5.progress = 10;
        progressTrackerChapter5.currentIndex = 9;
        progressTrackerChapter5.currentScore = 5;

        // Act
        mockProgressTracker.redoQuiz();

        // Assert
        Assert.AreEqual(1, progressTrackerChapter5.progress);
        Assert.AreEqual(0, progressTrackerChapter5.currentIndex);
        Assert.AreEqual(0, progressTrackerChapter5.currentScore);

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
    public IEnumerator Start_UpdatesProgressTextAndUserAnswer_AfterCallingNextQuestion()
    {
        // Arrange
        checkAnswerChapter5.userAnswer = "A selected answer";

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

        // checkAnswer.userAnswer = "";
        Assert.AreEqual("", checkAnswerChapter5.userAnswer);

        // progressStatus.text = "Question: " + progress.ToString() + "/10";  
        Assert.AreEqual("Question: 2/10", mockProgressTracker.progressStatus.text);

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

        // checkAnswer.userAnswer = "";
        Assert.AreEqual("", checkAnswerChapter5.userAnswer);

        // progressStatus.text = "Question: " + progress.ToString() + "/10";  
        Assert.AreEqual("Question: 1/10", mockProgressTracker.progressStatus.text);

        // if (progress <= 10) { quizPage.SetActive(true); }
        Assert.True(mockProgressTracker.quizPage.activeSelf);

    }

} 