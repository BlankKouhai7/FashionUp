using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.TestTools;
using TMPro;
using System.Collections;
using System.Reflection;

[Category("Level 3 Time Trial Tests")]
public class TTLevel3ManagerTest
{
    private TTLevel3Manager mockLevel3Manager;

    public GameObject Level3ManagerGO;
    public GameObject increaseButtonTest;
    public GameObject decreaseButtonTest;
    public GameObject valueTextTest;
    public GameObject instructionTextTest;
    public GameObject resultTextTest;
    public GameObject photoPlaceholderTest;
    public GameObject submitButtonTest;
    public GameObject nextButtonTest;
    //private bool hasAnswered;

    public GameObject helpPanelTest;

    public GameObject helpButtonTest;

    [SetUp]
    public void Setup()
    {
        // initialize the mock game objects with Level 3 manager as the template
        Level3ManagerGO = new GameObject("Level3Manager");
        mockLevel3Manager = Level3ManagerGO.AddComponent<TTLevel3Manager>(); 
        
        increaseButtonTest = new GameObject("increaseButton");
        mockLevel3Manager.increaseButton = increaseButtonTest.AddComponent<Button>();

        decreaseButtonTest = new GameObject("decreaseButton");
        mockLevel3Manager.decreaseButton = decreaseButtonTest.AddComponent<Button>();

        valueTextTest = new GameObject("valueText");
        mockLevel3Manager.valueText = valueTextTest.AddComponent<TextMeshProUGUI>();

        instructionTextTest = new GameObject("instructionText");
        mockLevel3Manager.instructionText = instructionTextTest.AddComponent<TextMeshProUGUI>();

        resultTextTest = new GameObject("resultText");
        mockLevel3Manager.resultText = resultTextTest.AddComponent<TextMeshProUGUI>();

        photoPlaceholderTest = new GameObject("photoPlaceholder");
        mockLevel3Manager.photoPlaceholder = photoPlaceholderTest.AddComponent<Image>();

        submitButtonTest= new GameObject("submitButton");
        mockLevel3Manager.submitButton = submitButtonTest.AddComponent<Button>();

        helpButtonTest = new GameObject("helpButton");
        mockLevel3Manager.helpButton = helpButtonTest.AddComponent<Button>();

        helpPanelTest = new GameObject("helpPanel");      
        mockLevel3Manager.helpPanel = helpPanelTest ;  

        nextButtonTest = new GameObject("nextButton");
        mockLevel3Manager.nextButton = nextButtonTest.AddComponent<Button>();

        mockLevel3Manager.gameObject.SetActive(false);
        
        // initialize static functions 
        TTprogressTrackerLevel3.currentIndex = 0;

        // initialize expected colour of texts
        //correctAnswerText.color = new Color(55f/255f, 53f/255f, 145f/255f);
        //wrongAnswerText.color = new Color(233f/255f,118f/255f,111f/255f);
    }

    [TearDown]
    public void Teardown()
    {
        GameObject.DestroyImmediate(Level3ManagerGO);
        GameObject.DestroyImmediate(increaseButtonTest);
        GameObject.DestroyImmediate(decreaseButtonTest);
        GameObject.DestroyImmediate(valueTextTest);
        GameObject.DestroyImmediate(resultTextTest);
        GameObject.DestroyImmediate(photoPlaceholderTest);
        GameObject.DestroyImmediate(submitButtonTest);
        GameObject.DestroyImmediate(helpButtonTest);
        GameObject.DestroyImmediate(helpPanelTest);
    }
    // A Test behaves as an ordinary method

    // A UnityTest behaves like a coroutine in Play Mode. In Edit Mode you can use
    // `yield return null;` to skip a frame.
    [Test]
    public void check_increaseValue()
    {
        // arrange 
        int correctAnswer = 11;
        mockLevel3Manager.setCurrentValue(10);

        // act
        mockLevel3Manager.increaseValue();    

        // assert
        Assert.AreEqual(mockLevel3Manager.getCurrentValue(), correctAnswer);
    }

    [Test]
    public void check_decreaseValue()
    {
        //arrange
        int correctAnswer = 9;
        mockLevel3Manager.setCurrentValue(10);

        //act
        mockLevel3Manager.decreaseValue();
        
        //assert
        Assert.AreEqual(mockLevel3Manager.getCurrentValue(), correctAnswer);
    }

    [Test]
    public void check_exceedMaximumValueTrue()
    {
        // arrange 
        int maximum = 100;
        mockLevel3Manager.setCurrentValue(101);

        //act
        bool test = mockLevel3Manager.upperBoundLimit(maximum, mockLevel3Manager.getCurrentValue());

        //assert
        Assert.IsTrue(test);
    }

    [Test]
    public void check_exceedMaximumValueFalse()
    {
        // arrange 
        int maximum = 10;
        mockLevel3Manager.setCurrentValue(9);

        //act
        bool test = mockLevel3Manager.upperBoundLimit(maximum, mockLevel3Manager.getCurrentValue());

        //assert
        Assert.IsFalse(test);
    }

    [Test]
    public void check_exceedMinimumValueTrue()
    {
        // arrange 
        int minimum = 0;
        mockLevel3Manager.setCurrentValue(-1);

        //act
        bool test = mockLevel3Manager.lowerBoundLimit(minimum, mockLevel3Manager.getCurrentValue());

        //assert
        Assert.IsTrue(test);
    }

    [Test]
    public void check_exceedMinimumValueFalse()
    {
        int minimum = 0 ;
        mockLevel3Manager.setCurrentValue(1);

        bool test = mockLevel3Manager.lowerBoundLimit(minimum, mockLevel3Manager.getCurrentValue());

        Assert.IsFalse(test);
    }

    [Test]
    public void checkAnswer_CorrectAnswerTest()
    {
        // Arrange
        
        //initialize dummy data
        string dummyData = "{\"chapter3Questions\": [{ \"instructions\": \"instruction1\", \"correctValue\": 11, \"maximumValue\": 20, \"minimumValue\": 0, \"image\": \"image\" }]}";
        mockLevel3Manager.textJSON = new TextAsset(dummyData);
        valueTextTest.GetComponent<TextMeshProUGUI>().text =  "11";
        mockLevel3Manager.valueText.text = "11";
        TTprogressTrackerLevel3.currentIndex = 0;
        
        //Act
        Color expectedColor =  new Color(255f/255f, 138f/255f, 255f/255f);
        mockLevel3Manager.checkAnswer();

        //Assert 
        Assert.AreEqual(valueTextTest.GetComponent<TextMeshProUGUI>().color ,expectedColor);

        // moves on to next question and just says Correct Answer
        Assert.AreEqual(1, TTprogressTrackerLevel3.currentIndex);
        Assert.AreEqual("Correct Answer", mockLevel3Manager.resultText.text);
    }
    
    [Test]
    public void checkAnswer_WrongAnswerTest()
    {
        // Arrange
        
        //initialize dummy data
        string dummyData = "{\"chapter3Questions\": [{ \"instructions\": \"instruction1\", \"correctValue\": 11, \"maximumValue\": 20, \"minimumValue\": 0, \"image\": \"image\" }]}";
        mockLevel3Manager.textJSON = new TextAsset(dummyData);
        valueTextTest.GetComponent<TextMeshProUGUI>().text =  "10";
        mockLevel3Manager.valueText.text = "10";
        TTprogressTrackerLevel3.currentIndex = 0;
        
        //Act
        Color expectedColor = new Color(233f/255f,118f/255f,111f/255f);
        mockLevel3Manager.checkAnswer();

        //Assert 
        Assert.AreEqual(valueTextTest.GetComponent<TextMeshProUGUI>().color, expectedColor);

        // does not move on to next question and just says Wrong Answer
        Assert.AreEqual(0, TTprogressTrackerLevel3.currentIndex);
        Assert.AreEqual("Wrong Answer", mockLevel3Manager.resultText.text);
    }

    // check whether the help panel is activated
    [Test]
    public void checkhelpPanel_Appear()
    {
        //arrange
        string dummyData = "{\"chapter3Questions\": [{ \"instructions\": \"instruction1\", \"correctValue\": 11, \"maximumValue\": 20, \"minimumValue\": 0, \"image\": \"image\" }]}";
        mockLevel3Manager.textJSON = new TextAsset(dummyData);

        //act
        mockLevel3Manager.showPanel();
                
        //assert
        Assert.True(mockLevel3Manager.helpPanel.activeSelf);
    }

    // check whether the help panel is deactivated
    [Test]
       public void checkhelpPanel_Hidden()
    {
        //arrange
        string dummyData = "{\"chapter3Questions\": [{ \"instructions\": \"instruction1\", \"correctValue\": 11, \"maximumValue\": 20, \"minimumValue\": 0, \"image\": \"image\" }]}";
        mockLevel3Manager.textJSON = new TextAsset(dummyData);
        mockLevel3Manager.showPanel();
        
        //act
        mockLevel3Manager.hidePanel();
        
        
        //assert
        Assert.False(mockLevel3Manager.helpPanel.activeSelf);
    }

    [UnityTest]
    public IEnumerator FixedUpdate_DisablesInput_WhenAnswered()
    {
        //initialize dummy data
        string dummyData = "{\"chapter3Questions\": [{ \"instructions\": \"instruction1\", \"correctValue\": 11, \"maximumValue\": 20, \"minimumValue\": 0, \"image\": \"image\" }]}";
        mockLevel3Manager.textJSON = new TextAsset(dummyData);
        TTprogressTrackerLevel3.currentIndex = 0;

        mockLevel3Manager.gameObject.SetActive(true);

        // Act
        yield return null;
        mockLevel3Manager.checkAnswer(); // hasAnswered = true
        yield return new WaitForFixedUpdate();

        // Assert
        Assert.False(mockLevel3Manager.increaseButton.interactable);
        Assert.False(mockLevel3Manager.decreaseButton.interactable); 

    }

    [UnityTest]
    public IEnumerator FixedUpdate_DisablesInput_WhenMinimumValueExceeded()
    {
        //initialize dummy data
        string dummyData = "{\"chapter3Questions\": [{ \"instructions\": \"instruction1\", \"correctValue\": 11, \"maximumValue\": 20, \"minimumValue\": 0, \"image\": \"image\" }]}";
        mockLevel3Manager.textJSON = new TextAsset(dummyData);
        TTprogressTrackerLevel3.currentIndex = 0;
        
        mockLevel3Manager.gameObject.SetActive(true);

        // Act
        yield return null;
        mockLevel3Manager.setCurrentValue(-1); // exceeds minimum value
        yield return new WaitForFixedUpdate();

        // Assert
        Assert.False(mockLevel3Manager.decreaseButton.interactable); 
        Assert.True(mockLevel3Manager.increaseButton.interactable);

    }


    [UnityTest]
    public IEnumerator FixedUpdate_DisablesInput_WhenMaximumValueExceeded()
    {
        //initialize dummy data
        string dummyData = "{\"chapter3Questions\": [{ \"instructions\": \"instruction1\", \"correctValue\": 11, \"maximumValue\": 20, \"minimumValue\": 0, \"image\": \"image\" }]}";
        mockLevel3Manager.textJSON = new TextAsset(dummyData);
        TTprogressTrackerLevel3.currentIndex = 0;

        mockLevel3Manager.gameObject.SetActive(true);

        // Act
        yield return null;
        mockLevel3Manager.setCurrentValue(21); // exceeds maximum value
        yield return new WaitForFixedUpdate();

        // Assert
        Assert.False(mockLevel3Manager.increaseButton.interactable);
        Assert.True(mockLevel3Manager.decreaseButton.interactable); 

    }
}
