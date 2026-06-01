using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

public class ScrollResetOnEnableTests
{
    private ScrollResetOnEnable scrollResetScript;
    private ScrollRect scrollRect;

    [UnitySetUp]
    public IEnumerator SetUp()
    {
        // Load the MainMenu scene
        SceneManager.LoadScene("AboutUsPage");
        yield return new WaitForSeconds(1f);

        // Find the MainAboutPanel (even if inactive)
        var aboutPanel = GameObject.FindObjectsOfType<Transform>(true)
            .FirstOrDefault(t => t.name == "Image")?.gameObject;

        Assert.IsNotNull(aboutPanel, "About image not found. Please check object name.");
        aboutPanel.SetActive(true); // Activate the panel so OnEnable is called

        yield return null;

        // Get the ScrollResetOnEnable script
        scrollResetScript = aboutPanel.GetComponentInChildren<ScrollResetOnEnable>(true);
        Assert.IsNotNull(scrollResetScript, "ScrollResetOnEnable script not found on MainAboutPanel.");

        scrollRect = scrollResetScript.scrollRect;
        Assert.IsNotNull(scrollRect, "ScrollRect not assigned in ScrollResetOnEnable.");
    }

    [UnityTest]
    public IEnumerator AutoScroll_MovesScroll_WhenNotUserScrolling()
    {
        // Set the scroll position to top (1f)
        scrollRect.verticalNormalizedPosition = 1f;

        // Simulate 1 second of time where user has not touched screen
        for (int i = 0; i < 60; i++)  // simulate ~1 second at 60 FPS
        {
            scrollResetScript.Invoke("Update", 0f); // manually trigger Update
            yield return null;
        }

        Assert.Less(scrollRect.verticalNormalizedPosition, 1f, "Scroll should have moved down automatically.");
    }

    [UnityTest]
    public IEnumerator UserScroll_StopsAutoScrolling()
    {
        // Simulate user scroll by setting velocity
        scrollRect.velocity = new Vector2(0f, 100f);

        // Let Update detect user interaction
        scrollResetScript.Invoke("Update", 0f);
        yield return null;

        // Capture position
        float posBefore = scrollRect.verticalNormalizedPosition;

        // Wait a bit and make sure it stays similar (auto-scroll does not override)
        yield return new WaitForSeconds(0.5f);

        float posAfter = scrollRect.verticalNormalizedPosition;
        Assert.AreEqual(posBefore, posAfter, 0.03f, "Scroll position should not change after user interaction.");
    }
}