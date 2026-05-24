using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.TestTools;
using System.Reflection;
using System.Linq;

[Category("Level 6 Time Trial Tests")]
public class TTUpdateAnswerLevel6Tests
{
    
    private TTupdateAnswerChapter6 mockUpdateAnswer;
    
    private GameObject selectedButtonGO;

    private GameObject mcqSectionGO;
    private GameObject TorFSectionGO;
    private GameObject submitButtonGO;

    private GameObject option1GO;
    private GameObject option2GO;
    private GameObject option3GO;
    private GameObject option4GO;

    private GameObject option1TextGO;
    private GameObject option2TextGO;
    private GameObject option3TextGO;
    private GameObject option4TextGO;

    private GameObject trueButtonGO;
    private GameObject falseButtonGO;

    private GameObject trueButtonTextGO;
    private GameObject falseButtonTextGO;

    private Sprite normalButtonSprite;
    private Sprite selectedButtonSprite;

    [SetUp]
    public void SetUp()
    {

        // mock mcqSection, TorFSection, submitButton game objs
        mcqSectionGO = new GameObject("mcqSection");
        TorFSectionGO = new GameObject("TorFSection");
        submitButtonGO = new GameObject("submitButton");

        // mock answer game objs 
        option1GO = new GameObject("Option1");
        option1GO.AddComponent<Image>();
        option1GO.AddComponent<TTupdateAnswerChapter6>();
        option1GO.transform.SetParent(mcqSectionGO.transform);

        option1TextGO = new GameObject("o1");
        option1TextGO.AddComponent<TextMeshProUGUI>();
        option1TextGO.transform.SetParent(option1GO.transform);

        option2GO = new GameObject("Option2");
        option2GO.AddComponent<Image>();
        option2GO.AddComponent<TTupdateAnswerChapter6>();
        option2GO.transform.SetParent(mcqSectionGO.transform);

        option2TextGO = new GameObject("o2");
        option2TextGO.AddComponent<TextMeshProUGUI>();
        option2TextGO.transform.SetParent(option2GO.transform);

        option3GO = new GameObject("Option3");
        option3GO.AddComponent<Image>();
        option3GO.AddComponent<TTupdateAnswerChapter6>();
        option3GO.transform.SetParent(mcqSectionGO.transform);

        option3TextGO = new GameObject("o3");
        option3TextGO.AddComponent<TextMeshProUGUI>();
        option3TextGO.transform.SetParent(option3GO.transform);

        option4GO = new GameObject("Option4");
        option4GO.AddComponent<Image>();
        option4GO.AddComponent<TTupdateAnswerChapter6>();
        option4GO.transform.SetParent(mcqSectionGO.transform);

        option4TextGO = new GameObject("o4");
        option4TextGO.AddComponent<TextMeshProUGUI>();
        option4TextGO.transform.SetParent(option4GO.transform);

        trueButtonGO = new GameObject("True");
        trueButtonGO.AddComponent<Image>();
        trueButtonGO.AddComponent<TTupdateAnswerChapter6>();
        trueButtonGO.transform.SetParent(TorFSectionGO.transform);

        trueButtonTextGO = new GameObject("trueText");
        trueButtonTextGO.AddComponent<TextMeshProUGUI>();
        trueButtonTextGO.transform.SetParent(trueButtonGO.transform);

        falseButtonGO = new GameObject("False");
        falseButtonGO.AddComponent<Image>();
        falseButtonGO.AddComponent<TTupdateAnswerChapter6>();
        falseButtonGO.transform.SetParent(TorFSectionGO.transform);

        falseButtonTextGO = new GameObject("falseText");
        falseButtonTextGO.AddComponent<TextMeshProUGUI>();
        falseButtonTextGO.transform.SetParent(falseButtonGO.transform);

        // initialise sprites
        normalButtonSprite = Resources.Load<Sprite>("normal_Button");
        selectedButtonSprite = Resources.Load<Sprite>("selectedButton");

    }

    [TearDown]
    public void Teardown()
    {
        GameObject.DestroyImmediate(mcqSectionGO);
        GameObject.DestroyImmediate(TorFSectionGO);
        GameObject.DestroyImmediate(submitButtonGO);
        GameObject.DestroyImmediate(option1GO);
        GameObject.DestroyImmediate(option2GO);
        GameObject.DestroyImmediate(option3GO);
        GameObject.DestroyImmediate(option4GO);
        GameObject.DestroyImmediate(option1TextGO);
        GameObject.DestroyImmediate(option2TextGO);
        GameObject.DestroyImmediate(option3TextGO);
        GameObject.DestroyImmediate(option4TextGO);
        GameObject.DestroyImmediate(trueButtonGO);
        GameObject.DestroyImmediate(falseButtonGO);
        
        // reset static vars
        TTcheckAnswerChapter6.userAnswer = "";
        TTcheckAnswerChapter6.selectedButton = null;
    }

    [Test]
    public void updateUserAnswer_SetsOptionButtonSprites_WhenMCQSectionIsActive()
    {
        // Arrange 
        Button selectedButton = option1GO.AddComponent<Button>();
        Button option2Button = option2GO.AddComponent<Button>(); 
        Button option3Button = option3GO.AddComponent<Button>(); 
        Button option4Button = option4GO.AddComponent<Button>(); 
        mockUpdateAnswer = selectedButton.GetComponent<TTupdateAnswerChapter6>();

        mockUpdateAnswer.submitButton = submitButtonGO; 
        mockUpdateAnswer.mcqSection = mcqSectionGO; 
        mockUpdateAnswer.TorFSection = TorFSectionGO; 

        mockUpdateAnswer.mcqSection.SetActive(true);

        // Act
        mockUpdateAnswer.updateUserAnswer();
        
        // Assert
        Assert.AreEqual(selectedButtonSprite, selectedButton.image.sprite);
        Assert.AreEqual(normalButtonSprite, option2Button.image.sprite);
        Assert.AreEqual(normalButtonSprite, option3Button.image.sprite);
        Assert.AreEqual(normalButtonSprite, option4Button.image.sprite);
    }


    [Test]
    public void updateUserAnswer_SetsTrueOrFalseButtonSprites_WhenTorFSectionIsActive()
    {
        // Arrange 
        Button selectedButton = trueButtonGO.AddComponent<Button>();
        Button falseButton = falseButtonGO.AddComponent<Button>();
        mockUpdateAnswer = selectedButton.GetComponent<TTupdateAnswerChapter6>();

        mockUpdateAnswer.submitButton = submitButtonGO;
        mockUpdateAnswer.mcqSection = mcqSectionGO;
        mockUpdateAnswer.TorFSection = TorFSectionGO;

        mockUpdateAnswer.mcqSection.SetActive(false);
        mockUpdateAnswer.TorFSection.SetActive(true);

        // Act
        mockUpdateAnswer.updateUserAnswer();
        
        // Assert
        Assert.AreEqual(selectedButtonSprite, selectedButton.image.sprite);
        Assert.AreEqual(normalButtonSprite, falseButton.image.sprite);
    }

    [Test]
    public void updateUserAnswer_GetsUserAnswer_AndSetsSubmitButtonToActive()
    {

        // Arrange
        option1TextGO.GetComponent<TextMeshProUGUI>().text = "Option 1";
        Button selectedButton = option1GO.AddComponent<Button>();
        mockUpdateAnswer = selectedButton.GetComponent<TTupdateAnswerChapter6>();

        mockUpdateAnswer.submitButton = submitButtonGO; 
        mockUpdateAnswer.mcqSection = mcqSectionGO; 
        mockUpdateAnswer.TorFSection = TorFSectionGO; 

        mockUpdateAnswer.mcqSection.SetActive(true);

        // Act
        mockUpdateAnswer.updateUserAnswer();

        // Assert
        Assert.AreEqual("Option 1", TTcheckAnswerChapter6.userAnswer);
        Assert.True(mockUpdateAnswer.submitButton.activeSelf);

    }

    [Test]
    public void resetSprite_SetsButtonSprite_ToNormalSprite()
    {
        // Arrange
        Button selectedButton = option1GO.AddComponent<Button>();
        mockUpdateAnswer = selectedButton.GetComponent<TTupdateAnswerChapter6>();

        Button testButton = option2GO.AddComponent<Button>();

        // Act
        mockUpdateAnswer.resetSprite(testButton);

        // Assert
        Assert.AreEqual(normalButtonSprite, testButton.image.sprite);

    }

}