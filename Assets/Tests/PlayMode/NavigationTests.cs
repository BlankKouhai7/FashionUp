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

public class NavigationTests : MonoBehaviour
{

    private Navigation mockNavigation; 

    private GameObject navigationGO; 

    private IEnumerator sceneLoadTimeout(string TargetSceneName) {

        // allow scene to load within timeout to handle heavier scenes
        float timeout = 5f;
        float timer = 0f;
        while (!SceneManager.GetActiveScene().name.Equals(TargetSceneName) && timer < timeout)
        {
            timer += Time.deltaTime;
            yield return null;
        }
    }

    [SetUp]
    public void Setup()
    {
        navigationGO = new GameObject("Navigation");
        mockNavigation = navigationGO.AddComponent<Navigation>();

        // initially load home page
        SceneManager.LoadScene("HomePage");
    }

    [TearDown]
    public void Teardown()
    {
        GameObject.DestroyImmediate(navigationGO);
    }


    // go to non-level scenes -  about us, home page, settings, bg info, scoreboard in this order
    [UnityTest]
    public IEnumerator GoToNonLevelScenes_ScenesLoadSuccessfully()
    {

        List<string> orderOfActiveScenes = new List<string>();

        mockNavigation.gotoAboutUsPage();

        // process scene transition
        yield return null;

        sceneLoadTimeout("AboutUsPage");
        orderOfActiveScenes.Add(SceneManager.GetActiveScene().name);

        mockNavigation.gotoHomePage();

        // process scene transition
        yield return null;

        sceneLoadTimeout("HomePage");
        orderOfActiveScenes.Add(SceneManager.GetActiveScene().name);

        mockNavigation.gotoSettingsPage();

        // process scene transition
        yield return null;

        sceneLoadTimeout("settingsPage");
        orderOfActiveScenes.Add(SceneManager.GetActiveScene().name);

        mockNavigation.gotoBgInfoPage();

        // process scene transition
        yield return null;

        sceneLoadTimeout("BgInfoPage");
        orderOfActiveScenes.Add(SceneManager.GetActiveScene().name);

        mockNavigation.gotoScoreboard();

        // process scene transition
        yield return null;

        sceneLoadTimeout("Scoreboard");
        orderOfActiveScenes.Add(SceneManager.GetActiveScene().name);

        // Assert - check the scenes were visited in correct order 
        Assert.AreEqual("AboutUsPage", orderOfActiveScenes[0]);
        Assert.AreEqual("HomePage", orderOfActiveScenes[1]);
        Assert.AreEqual("settingsPage", orderOfActiveScenes[2]);
        Assert.AreEqual("BgInfoPage", orderOfActiveScenes[3]);
        Assert.AreEqual("Scoreboard", orderOfActiveScenes[4]);
    }

    // go to mode scenes - level 1-6 mode pages 
    [UnityTest]
    public IEnumerator GoToModePages_ScenesLoadSuccessfully()
    {

        List<string> orderOfActiveScenes = new List<string>();

        mockNavigation.gotoModeLevel1Scene();

        // process scene transition
        yield return null;

        sceneLoadTimeout("level1ModePage");
        orderOfActiveScenes.Add(SceneManager.GetActiveScene().name);

        mockNavigation.gotoModeLevel2Scene();

        // process scene transition
        yield return null;

        sceneLoadTimeout("level2ModePage");
        orderOfActiveScenes.Add(SceneManager.GetActiveScene().name);

        mockNavigation.gotoModeLevel3Scene();

        // process scene transition
        yield return null;

        sceneLoadTimeout("level3ModePage");
        orderOfActiveScenes.Add(SceneManager.GetActiveScene().name);

        mockNavigation.gotoModeLevel4Scene();

        // process scene transition
        yield return null;

        sceneLoadTimeout("level4ModePage");
        orderOfActiveScenes.Add(SceneManager.GetActiveScene().name);

        mockNavigation.gotoModeLevel5Scene();

        // process scene transition
        yield return null;

        sceneLoadTimeout("level5ModePage");
        orderOfActiveScenes.Add(SceneManager.GetActiveScene().name);

        mockNavigation.gotoModeLevel6Scene();

        // process scene transition
        yield return null;

        sceneLoadTimeout("level6ModePage");
        orderOfActiveScenes.Add(SceneManager.GetActiveScene().name);

        // Assert - check the scenes were visited in correct order 
        Assert.AreEqual("level1ModePage", orderOfActiveScenes[0]);
        Assert.AreEqual("level2ModePage", orderOfActiveScenes[1]);
        Assert.AreEqual("level3ModePage", orderOfActiveScenes[2]);
        Assert.AreEqual("level4ModePage", orderOfActiveScenes[3]);
        Assert.AreEqual("level5ModePage", orderOfActiveScenes[4]);
        Assert.AreEqual("level6ModePage", orderOfActiveScenes[5]);
    }

    // go to level info scenes - level 1-6 info pages 
    [UnityTest]
    public IEnumerator GoToLevelInfoPages_ScenesLoadSuccessfully()
    {

        List<string> orderOfActiveScenes = new List<string>();

        mockNavigation.gotoInfoLevel1Scene();

        // process scene transition
        yield return null;

        sceneLoadTimeout("Level1Info");
        orderOfActiveScenes.Add(SceneManager.GetActiveScene().name);

        mockNavigation.gotoInfoLevel2Scene();

        // process scene transition
        yield return null;

        sceneLoadTimeout("Level2Info");
        orderOfActiveScenes.Add(SceneManager.GetActiveScene().name);

        mockNavigation.gotoInfoLevel3Scene();

        // process scene transition
        yield return null;

        sceneLoadTimeout("Level3Info");
        orderOfActiveScenes.Add(SceneManager.GetActiveScene().name);

        mockNavigation.gotoInfoLevel4Scene();

        // process scene transition
        yield return null;

        sceneLoadTimeout("Level4Info");
        orderOfActiveScenes.Add(SceneManager.GetActiveScene().name);

        mockNavigation.gotoInfoLevel5Scene();

        // process scene transition
        yield return null;

        sceneLoadTimeout("Level5Info");
        orderOfActiveScenes.Add(SceneManager.GetActiveScene().name);

        mockNavigation.gotoInfoLevel6Scene();

        // process scene transition
        yield return null;

        sceneLoadTimeout("Level6Info");
        orderOfActiveScenes.Add(SceneManager.GetActiveScene().name);

        // Assert - check the scenes were visited in correct order 
        Assert.AreEqual("Level1Info", orderOfActiveScenes[0]);
        Assert.AreEqual("Level2Info", orderOfActiveScenes[1]);
        Assert.AreEqual("Level3Info", orderOfActiveScenes[2]);
        Assert.AreEqual("Level4Info", orderOfActiveScenes[3]);
        Assert.AreEqual("Level5Info", orderOfActiveScenes[4]);
        Assert.AreEqual("Level6Info", orderOfActiveScenes[5]);
    }

    // go to standard quiz scenes - level 1-6 standard quiz pages 
    [UnityTest]
    public IEnumerator GoToStandardQuizPages_ScenesLoadSuccessfully()
    {

        List<string> orderOfActiveScenes = new List<string>();

        mockNavigation.gotoLevel1Quiz();

        // process scene transition
        yield return null;

        sceneLoadTimeout("level1Quiz");
        orderOfActiveScenes.Add(SceneManager.GetActiveScene().name);

        mockNavigation.gotoLevel2Quiz();

        // process scene transition
        yield return null;

        sceneLoadTimeout("level2Quiz");
        orderOfActiveScenes.Add(SceneManager.GetActiveScene().name);

        mockNavigation.gotoLevel3Quiz();

        // process scene transition
        yield return null;

        sceneLoadTimeout("level3Quiz");
        orderOfActiveScenes.Add(SceneManager.GetActiveScene().name);

        mockNavigation.gotoLevel4Quiz();

        // process scene transition
        yield return null;

        sceneLoadTimeout("level4Quiz");
        orderOfActiveScenes.Add(SceneManager.GetActiveScene().name);

        mockNavigation.gotoLevel5Quiz();

        // process scene transition
        yield return null;

        sceneLoadTimeout("level5Quiz");
        orderOfActiveScenes.Add(SceneManager.GetActiveScene().name);

        mockNavigation.gotoLevel6Quiz();

        // process scene transition
        yield return null;

        sceneLoadTimeout("level6Quiz");
        orderOfActiveScenes.Add(SceneManager.GetActiveScene().name);

        // Assert - check the scenes were visited in correct order 
        Assert.AreEqual("level1Quiz", orderOfActiveScenes[0]);
        Assert.AreEqual("level2Quiz", orderOfActiveScenes[1]);
        Assert.AreEqual("Level3Quiz", orderOfActiveScenes[2]);
        Assert.AreEqual("level4Quiz", orderOfActiveScenes[3]);
        Assert.AreEqual("level5Quiz", orderOfActiveScenes[4]);
        Assert.AreEqual("level6Quiz", orderOfActiveScenes[5]);
    }

    // go to time trial quiz scenes - level 1-6 time trial quiz pages 
    [UnityTest]
    public IEnumerator GoToTimeTrialQuizPages_ScenesLoadSuccessfully()
    {

        List<string> orderOfActiveScenes = new List<string>();

        mockNavigation.gotoLevel1TT();

        // process scene transition
        yield return null;

        sceneLoadTimeout("TTLevel1");
        orderOfActiveScenes.Add(SceneManager.GetActiveScene().name);

        mockNavigation.gotoLevel2TT();

        // process scene transition
        yield return null;

        sceneLoadTimeout("TTLevel2");
        orderOfActiveScenes.Add(SceneManager.GetActiveScene().name);

        mockNavigation.gotoLevel3TT();

        // process scene transition
        yield return null;

        sceneLoadTimeout("TTLevel3");
        orderOfActiveScenes.Add(SceneManager.GetActiveScene().name);

        mockNavigation.gotoLevel4TT();

        // process scene transition
        yield return null;

        sceneLoadTimeout("TTLevel4");
        orderOfActiveScenes.Add(SceneManager.GetActiveScene().name);

        mockNavigation.gotoLevel5TT();

        // process scene transition
        yield return null;

        sceneLoadTimeout("TTLevel5");
        orderOfActiveScenes.Add(SceneManager.GetActiveScene().name);

        mockNavigation.gotoLevel6TT();

        // process scene transition
        yield return null;

        sceneLoadTimeout("TTLevel6");
        orderOfActiveScenes.Add(SceneManager.GetActiveScene().name);

        // Assert - check the scenes were visited in correct order 
        Assert.AreEqual("TTLevel1", orderOfActiveScenes[0]);
        Assert.AreEqual("TTLevel2", orderOfActiveScenes[1]);
        Assert.AreEqual("TTLevel3", orderOfActiveScenes[2]);
        Assert.AreEqual("TTLevel4", orderOfActiveScenes[3]);
        Assert.AreEqual("TTLevel5", orderOfActiveScenes[4]);
        Assert.AreEqual("TTLevel6", orderOfActiveScenes[5]);
    }
}
