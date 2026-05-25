using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.TestTools;
using System.Reflection;
using System.Linq;

[Category("Level 1 Standard Quiz Tests")]
public class ProgressTrackerTests
{
    private progressTracker mockProgressTracker;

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
        mockProgressTracker = progressTrackerGO.AddComponent<progressTracker>();

        // mock gameobjs passed into progressTracker serialized fields
        progressStatusGO = new GameObject("progressStatus");
        mockProgressTracker.progressStatus = progressStatusGO.AddComponent<TextMeshProUGUI>(); 

        mockProgressTracker.quizPage = new GameObject("quizPage");
        mockProgressTracker.resultsPage = new GameObject("resultsPage");

        checkAnswer.userAnswer = "";

        mockProgressTracker.gameObject.SetActive(false);

        // reset progressTracker static vars
        progressTracker.progress = 1;
        progressTracker.currentScore = 0;
        progressTracker.currentIndex = 0;
        checkAnswer.userAnswer = "";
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
        progressTracker.progress = 1;
        progressTracker.currentScore = 0;
        progressTracker.currentIndex = 0;
        checkAnswer.userAnswer = "";

    }


    [Test]
    public void nextQuestion_IncrementsQuestion_WhileProgressLessThan10()
    {
        // Arrange - no need to arrange data, as this tests the modification of 
        // initial values of progressTracker static vars after calling nextQuestion() 

        // Act 
        mockProgressTracker.nextQuestion();

        // Assert 
        Assert.AreEqual(2, progressTracker.progress);
        Assert.AreEqual(1, progressTracker.currentIndex);

    }

    [Test]
    public void nextQuestion_DisplaysResultsPage_WhenProgressIs10()
    {
        // Arrange
        progressTracker.progress = 10;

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
        progressTracker.progress = 10;
        progressTracker.currentIndex = 9;
        progressTracker.currentScore = 5;

        // Act
        mockProgressTracker.redoQuiz();

        // Assert
        Assert.AreEqual(1, progressTracker.progress);
        Assert.AreEqual(0, progressTracker.currentIndex);
        Assert.AreEqual(0, progressTracker.currentScore);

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
        checkAnswer.userAnswer = "A selected answer";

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
        Assert.AreEqual("", checkAnswer.userAnswer);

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
        Assert.AreEqual("", checkAnswer.userAnswer);

        // progressStatus.text = "Question: " + progress.ToString() + "/10";  
        Assert.AreEqual("Question: 1/10", mockProgressTracker.progressStatus.text);

        // if (progress <= 10) { quizPage.SetActive(true); }
        Assert.True(mockProgressTracker.quizPage.activeSelf);

    }

} 