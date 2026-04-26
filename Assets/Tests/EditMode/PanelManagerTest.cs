using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

public class PanelManagerTest
{
    private GameObject testPanel;
    private PanelManager panelManager;

    [SetUp]
    public void SetUp()
    {
        // Create a dummy GameObject for the panel
        testPanel = new GameObject("TestPanel");
        testPanel.SetActive(false); // Make sure it's initially inactive

        // Create a GameObject with the PanelManager attached
        GameObject managerObject = new GameObject("PanelManager");
        panelManager = managerObject.AddComponent<PanelManager>();
    }

    [TearDown]
    public void TearDown()
    {
        // Clean up after each test
        Object.DestroyImmediate(testPanel);
        Object.DestroyImmediate(panelManager.gameObject);
    }

    [Test]
    public void ShowPanel_ActivatesPanel()
    {
        // Act
        panelManager.ShowPanel(testPanel);

        // Assert
        Assert.IsTrue(testPanel.activeSelf, "Panel should be active after ShowPanel is called.");
    }

    [Test]
    public void HidePanel_DeactivatesPanel()
    {
        // First activate it
        testPanel.SetActive(true);

        // Act
        panelManager.HidePanel(testPanel);

        // Assert
        Assert.IsFalse(testPanel.activeSelf, "Panel should be inactive after HidePanel is called.");
    }

    [Test]
    public void ShowPanel_NullPanel_DoesNotThrow()
    {
        // Act & Assert
        Assert.DoesNotThrow(() => panelManager.ShowPanel(null));
    }

    [Test]
    public void HidePanel_NullPanel_DoesNotThrow()
    {
        // Act & Assert
        Assert.DoesNotThrow(() => panelManager.HidePanel(null));
    }
}
