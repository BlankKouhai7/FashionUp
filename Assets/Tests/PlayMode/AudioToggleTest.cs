using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.TestTools;
using System.Reflection;
using System.Linq;
using UnityEngine.SceneManagement;
using UnityEngine.Events;

public class AudioToggleTests
{

    private GameObject toggleGO;

    private SettingsToggleHandler mockSettingsToggleHandler;

    private GameObject imageGO;


    // Helper to access private 'backgroundMusic' member from SettingsToggleHandler using reflection
    private AudioSource GetBackgroundMusic(AudioManager audioManager) {
        var bgMusicField = mockSettingsToggleHandler.GetType()
            .GetField("backgroundMusic", BindingFlags.NonPublic | BindingFlags.Instance);

        bgMusicField.SetValue(mockSettingsToggleHandler, audioManager.GetAudioSource());

        return (AudioSource)bgMusicField.GetValue(mockSettingsToggleHandler);
    }

    // Helper to access private 'OnToggleChanged' method from SettingsToggleHandler using reflection
    private MethodInfo GetOnToggleChanged()
    {
        return mockSettingsToggleHandler.GetType()
            .GetMethod("OnToggleChanged", BindingFlags.NonPublic | BindingFlags.Instance);
    }

    [UnitySetUp]
    public IEnumerator SetUp()
    {
        // loads home page, which contains the AudioManager 
        SceneManager.LoadScene("HomePage");

        // mock game obj with SettingsToggleHandler script
        toggleGO = new GameObject("audioToggle");
        mockSettingsToggleHandler = toggleGO.AddComponent<SettingsToggleHandler>();

        mockSettingsToggleHandler.bgMusicToggle = toggleGO.AddComponent<Toggle>();

        // mock toggle image game obj
        imageGO = new GameObject("toggleImage");
        mockSettingsToggleHandler.toggleImage = imageGO.AddComponent<Image>();

        mockSettingsToggleHandler.offSprite = Resources.Load<Sprite>("../Icons/off"); 
        mockSettingsToggleHandler.onSprite = Resources.Load<Sprite>("../Icons/On"); 

        yield return new WaitForSeconds(0.5f);
    }

    [OneTimeTearDown]
    public void TearDown()
    {
        // turn off music and destroy objects
        var audioManager = Object.FindAnyObjectByType<AudioManager>();
        audioManager.GetAudioSource().Stop();
        GameObject.DestroyImmediate(toggleGO);
        GameObject.DestroyImmediate(imageGO);
        Object.Destroy(audioManager);
    }

    [UnityTest]
    public IEnumerator Start_DoesNotPlayMusic_WhenDisabledByDefault()
    {
        yield return new WaitForSeconds(0.5f);

        // Arrange
        var audioManager = Object.FindAnyObjectByType<AudioManager>();
        Assert.IsNotNull(audioManager, "AudioManager not found in the scene.");

        var backgroundMusic = GetBackgroundMusic(audioManager);

        // Assert
        Assert.False(backgroundMusic.isPlaying, "Music should not be playing by default.");
    }


    [UnityTest]
    public IEnumerator Toggle_DisablesMusic_AndDisplaysOffSprite_WhenToggledOff()
    {
        yield return new WaitForSeconds(0.5f);

        var audioManager = Object.FindAnyObjectByType<AudioManager>();
        Assert.IsNotNull(audioManager, "AudioManager not found in the scene.");

        yield return null;

        // Act - toggle off by invoking OnToggleChanged(false)
        var onToggleChanged = GetOnToggleChanged();
        onToggleChanged.Invoke(mockSettingsToggleHandler, new object[] {false});

        var backgroundMusic = GetBackgroundMusic(audioManager);

        Assert.False(backgroundMusic.isPlaying, "Music should not be playing when toggled off.");
        Assert.AreEqual(mockSettingsToggleHandler.toggleImage.sprite, Resources.Load<Sprite>("../Icons/off"));

    }


    [UnityTest]
    public IEnumerator Toggle_EnablesMusic_AndDisplaysOnSprite_WhenToggledOn()
    {
        yield return new WaitForSeconds(0.5f);

        var audioManager = Object.FindAnyObjectByType<AudioManager>();
        Assert.IsNotNull(audioManager, "AudioManager not found in the scene.");

        yield return null;
        
        // Act - toggle on by invoking OnToggleChanged(true)
        var onToggleChanged = GetOnToggleChanged();
        onToggleChanged.Invoke(mockSettingsToggleHandler, new object[] {true});

        var backgroundMusic = GetBackgroundMusic(audioManager);

        Assert.True(backgroundMusic.isPlaying, "Music should be playing when toggled on.");
        Assert.AreEqual(mockSettingsToggleHandler.toggleImage.sprite, Resources.Load<Sprite>("../Icons/On"));

    }

}