using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.TestTools;
using System.Reflection;
using System.Linq;

public class StopwatchTests : MonoBehaviour
{

    private timerTT mockTimerTT;

    private GameObject timerTTGO;

    private GameObject timerTextGO;


    [SetUp]
    public void SetUp()
    {
        if (timerTTGO != null)
        {
            GameObject.DestroyImmediate(timerTTGO);
            GameObject.DestroyImmediate(timerTextGO);
        }

        timerTTGO = new GameObject("timerTT");
        mockTimerTT = timerTTGO.AddComponent<timerTT>();

        timerTextGO = new GameObject("timerText");
        mockTimerTT.timerText = timerTextGO.AddComponent<TextMeshProUGUI>();

        // initialise static vars
        timerTT.currentTime = 0f;
        timerTT.timeforOneScene = 0f;
        timerTT.isRunning = false;

    }

    // runs at the end, after all tests have run
    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        GameObject.DestroyImmediate(timerTTGO);
        GameObject.DestroyImmediate(timerTextGO);

        // reset static vars
        timerTT.currentTime = 0f;
        timerTT.timeforOneScene = 0f;
        timerTT.isRunning = false;

    }


    [UnityTest]
    public IEnumerator Start_StartsTimer_AndUpdatesUI()
    {
        // Arrange
        mockTimerTT.timerText.text = "";

        // Act
        // next frame - triggers Update()
        yield return null;

        Debug.Log(timerTT.currentTime);

        int minutes = Mathf.FloorToInt(timerTT.currentTime / 60);
        int seconds = Mathf.FloorToInt(timerTT.currentTime % 60);

        // Assert
        Assert.True(timerTT.isRunning);
        Assert.True(timerTT.currentTime > 0f);
        Assert.AreEqual($"Timer: {minutes:00}:{seconds:00}", mockTimerTT.timerText.text);

    }

    [Test]
    public void Initialize_initialisesTimerTTVariables()
    {
        // Arrange
        timerTT.currentTime = 15f;
        timerTT.isRunning = false;

        // Act
        mockTimerTT.Initialize();

        // Assert
        Assert.AreEqual(0f, timerTT.currentTime);
        Assert.True(timerTT.isRunning);
        
    }

    [UnityTest]
    public IEnumerator StopTimer_StopsUpdatingTimer()
    {
        // Arrange
        timerTT.currentTime = 15f;
        timerTT.isRunning = true;

        // Act
        mockTimerTT.StopTimer();
        // trigger Update() to try to update time
        yield return null;

        // Assert
        // time should stay the same
        Assert.AreEqual(15f, timerTT.currentTime);
        Assert.False(timerTT.isRunning);
        
    }

}