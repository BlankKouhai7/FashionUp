using System.Collections;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.TestTools;

[Category("Level 3 Standard Quiz Tests")]
public class ProgressTrackerLevel3Test
{
    private progressTrackerLevel3 mockProgressTrackerLevel3;
    private GameObject progressTrackerGO;

    private GameObject progressStatusGo;

    [SetUp]
    // setting up mock game objects for this unit test
    public void SetUp()
    {
        if (progressTrackerGO != null)
        {
            GameObject.DestroyImmediate(progressTrackerGO);
            GameObject.DestroyImmediate(progressStatusGo);
            GameObject.DestroyImmediate(mockProgressTrackerLevel3.quizPage);
            GameObject.DestroyImmediate(mockProgressTrackerLevel3.resultsPage);
        }

        progressTrackerGO = new GameObject("progressTrackerLevel3");
        mockProgressTrackerLevel3 = progressTrackerGO.AddComponent<progressTrackerLevel3>();

        progressStatusGo = new GameObject("progressStatus");
        mockProgressTrackerLevel3.progressStatus = progressStatusGo.AddComponent<TextMeshProUGUI>();

        mockProgressTrackerLevel3.quizPage = new GameObject("quizPage");
        mockProgressTrackerLevel3.resultsPage = new GameObject("resultsPage");
        

        mockProgressTrackerLevel3.gameObject.SetActive(false);
        mockProgressTrackerLevel3.resultsPage.SetActive(false);

        // reset progressTracker static vars
        progressTrackerLevel3.progress = 1;
        progressTrackerLevel3.currentScore = 0;
        progressTrackerLevel3.currentIndex = 0;
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        GameObject.DestroyImmediate(progressTrackerGO);
        GameObject.DestroyImmediate(progressStatusGo);
        GameObject.DestroyImmediate(mockProgressTrackerLevel3.quizPage);
        GameObject.DestroyImmediate(mockProgressTrackerLevel3.resultsPage);

        // reset progressTracker static vars
        progressTrackerLevel3.progress = 1;
        progressTrackerLevel3.currentScore = 0;
        progressTrackerLevel3.currentIndex = 0;
    }

    [Test]
    public void test_NextQuestion_StillLessthan10_PanelsAppearance()
    {
         // Arrange

        //Act
        mockProgressTrackerLevel3.nextQuestion();
        

        //Assert
        Assert.False(mockProgressTrackerLevel3.resultsPage.activeSelf);
        Assert.True(mockProgressTrackerLevel3.quizPage.activeSelf);
    }

     [Test]
    public void test_NextQuestion_StillLessthan10_AssertValue()
    {
         // Arrange

        //Act
        mockProgressTrackerLevel3.nextQuestion();
        

        //Assert
        Assert.AreEqual(2, progressTrackerLevel3.progress);
        Assert.AreEqual(1, progressTrackerLevel3.currentIndex);
    }

    [Test]
    public void test_NextQuestion_Morethan10_PanelsAppearance()
    {
         // Arrange 
        progressTrackerLevel3.progress = 10; 
        
        //Act
        //Debug.Log(mockProgressTrackerLevel3.getProgress());
        mockProgressTrackerLevel3.nextQuestion();

        //Assert
        Assert.False(mockProgressTrackerLevel3.quizPage.activeSelf);
        Assert.True(mockProgressTrackerLevel3.resultsPage.activeSelf);
    }
    
    [Test]
    public void redoQuiz_ResetsProgress()
    {
        // Arrange
        progressTrackerLevel3.progress = 10;
        progressTrackerLevel3.currentIndex = 9;
        progressTrackerLevel3.currentScore = 5;

        // Act
        mockProgressTrackerLevel3.redoQuiz();

        // Assert
        Assert.AreEqual(1, progressTrackerLevel3.progress);
        Assert.AreEqual(0, progressTrackerLevel3.currentIndex);
        Assert.AreEqual(0, progressTrackerLevel3.currentScore);
    }

}
