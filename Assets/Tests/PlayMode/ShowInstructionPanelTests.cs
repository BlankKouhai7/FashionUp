using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.TestTools;
using System.Reflection;
using System.Linq;
using System.Runtime;

public class ShowInstructionPanelTests : MonoBehaviour
{
    private GameObject instructionPanelGO;

    private showInstructionsPanel mockShowInstructions; 


    [SetUp]
    public void SetUp()
    {
        instructionPanelGO = new GameObject("instructionPanel");
        mockShowInstructions = instructionPanelGO.AddComponent<showInstructionsPanel>();
        instructionPanelGO.SetActive(false);

        mockShowInstructions.helpPanel = new GameObject("helpPanel");
    }


    [OneTimeTearDown]
    public void TearDown()
    {
        GameObject.DestroyImmediate(instructionPanelGO);
        GameObject.DestroyImmediate(mockShowInstructions.helpPanel);
    }

    [UnityTest]
    public IEnumerator Start_HidesHelpPanel_ByDefault()
    {
        mockShowInstructions.helpPanel.SetActive(true);
        mockShowInstructions.gameObject.SetActive(true);
        yield return null;
        
        Assert.False(mockShowInstructions.helpPanel.activeSelf);
    }

    [Test]
    public void showPanel_DisplaysHelpPanel()
    {
        mockShowInstructions.helpPanel.SetActive(false);

        mockShowInstructions.showPanel();
        
        Assert.True(mockShowInstructions.helpPanel.activeSelf);
    }


    [Test]
    public void hidePanel_HidesHelpPanel()
    {
        mockShowInstructions.helpPanel.SetActive(true);

        mockShowInstructions.hidePanel();
        
        Assert.False(mockShowInstructions.helpPanel.activeSelf);
    }

}