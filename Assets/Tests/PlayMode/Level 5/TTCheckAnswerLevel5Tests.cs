using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.TestTools;
using System.Reflection;

[Category("Level 5 Time Trial Tests")]
public class TTCheckAnswerLevel5Tests
{
    private TTcheckAnswerChapter5 mockCheckAnswer;
    private progressTracker progressTracker;
    private GameObject checkAnswerGO;
    private GameObject submitAnswerGO;
    private GameObject option1GO;
    private GameObject option1TextGO;
    private GameObject option2GO;

    private GameObject option2TextGO;
    private GameObject option3GO;

    private GameObject option3TextGO;
    private GameObject option4GO;
    private GameObject option4TextGO;

    private GameObject nextButtonGO;

    private GameObject TorFalseGO;
    private GameObject trueButtonGO;
    private GameObject trueButtonTextGO;

    private GameObject falseButtonGO;
    private GameObject falseButtonTextGO;

    private Sprite correctButtonSprite;
    private Sprite wrongButtonSprite;
    private Sprite selectedButtonSprite;


    [SetUp]
    public void Setup()
    {
        checkAnswerGO = new GameObject("TTcheckAnswer");
        mockCheckAnswer = checkAnswerGO.AddComponent<TTcheckAnswerChapter5>();

        // mock GameObjects passed into checkAnswer's serialized fields + some child game objs
        submitAnswerGO = new GameObject("Submit");
        mockCheckAnswer.submitAnswer = submitAnswerGO.AddComponent<Button>();

        option1GO = new GameObject("Option1");
        option1GO.AddComponent<Image>();
        mockCheckAnswer.option1 = option1GO.AddComponent<Button>();

        option1TextGO = new GameObject("o1");
        option1TextGO.AddComponent<TextMeshProUGUI>();
        option1TextGO.transform.SetParent(option1GO.transform);

        option2GO = new GameObject("Option2");
        option2GO.AddComponent<Image>();
        mockCheckAnswer.option2 = option2GO.AddComponent<Button>();

        option2TextGO = new GameObject("o2");
        option2TextGO.AddComponent<TextMeshProUGUI>();
        option2TextGO.transform.SetParent(option2GO.transform); 

        option3GO = new GameObject("Option3");
        option3GO.AddComponent<Image>();
        mockCheckAnswer.option3 = option3GO.AddComponent<Button>();

        option3TextGO = new GameObject("o3");
        option3TextGO.AddComponent<TextMeshProUGUI>();
        option3TextGO.transform.SetParent(option3GO.transform); 

        option4GO = new GameObject("Option4");
        option4GO.AddComponent<Image>();
        mockCheckAnswer.option4 = option4GO.AddComponent<Button>();

        option4TextGO = new GameObject("o4");
        option4TextGO.AddComponent<TextMeshProUGUI>();
        option4TextGO.transform.SetParent(option4GO.transform); 

        nextButtonGO = new GameObject("nextButton");
        mockCheckAnswer.nextButton = nextButtonGO.AddComponent<Button>();

        TorFalseGO = new GameObject("TorFalse");

        trueButtonGO = new GameObject("True");
        trueButtonGO.AddComponent<Image>();
        mockCheckAnswer.trueButton = trueButtonGO.AddComponent<Button>();

        trueButtonTextGO = new GameObject("trueText");
        var trueText = trueButtonTextGO.AddComponent<TextMeshProUGUI>();
        trueText.text = "True";
        trueButtonTextGO.transform.SetParent(trueButtonGO.transform); 

        falseButtonGO = new GameObject("False");
        falseButtonGO.AddComponent<Image>();
        mockCheckAnswer.falseButton = falseButtonGO.AddComponent<Button>();

        falseButtonTextGO = new GameObject("falseText");
        var falseText = falseButtonTextGO.AddComponent<TextMeshProUGUI>();
        falseText.text = "False";
        falseButtonTextGO.transform.SetParent(falseButtonGO.transform); 

        // initialise static variables
        TTcheckAnswerChapter5.selectedButton = null;
        TTcheckAnswerChapter5.questionIndex = 0;
        TTcheckAnswerChapter5.userAnswer = "";
        TTProgressTrackerChapter5.progress = 1;
        TTProgressTrackerChapter5.currentIndex = 0;

        // initialise sprites
        correctButtonSprite = Resources.Load<Sprite>("CorrectAnswer");
        wrongButtonSprite = Resources.Load<Sprite>("WrongAnswer");
    }

    [TearDown]
    public void Teardown()
    {
        GameObject.DestroyImmediate(checkAnswerGO);
        GameObject.DestroyImmediate(submitAnswerGO);
        GameObject.DestroyImmediate(option1GO);
        GameObject.DestroyImmediate(option1TextGO);
        GameObject.DestroyImmediate(option2GO);
        GameObject.DestroyImmediate(option2TextGO);
        GameObject.DestroyImmediate(option3GO);
        GameObject.DestroyImmediate(option3TextGO);
        GameObject.DestroyImmediate(option4GO);
        GameObject.DestroyImmediate(option4TextGO);
        GameObject.DestroyImmediate(nextButtonGO);
        GameObject.DestroyImmediate(TorFalseGO);
        GameObject.DestroyImmediate(trueButtonGO);
        GameObject.DestroyImmediate(trueButtonTextGO);
        GameObject.DestroyImmediate(falseButtonGO);
        GameObject.DestroyImmediate(falseButtonTextGO);

        // reset affected static variables
        TTcheckAnswerChapter5.selectedButton = null;
        TTcheckAnswerChapter5.questionIndex = 0;
        TTcheckAnswerChapter5.userAnswer = "";
        TTProgressTrackerChapter5.progress = 1;
        TTProgressTrackerChapter5.currentIndex = 0;
    }

    [Test]
    public void checkAnswers_LogsWhenNoUserAnswer()
    {
        // Arrange
        string testQuestionData = "{\"QuizQuestions\": [{ \"type\": \"Multiple Choice\", \"prompt\": \"Test Question​\", \"correctAnswer\": \"Option 2\", \"otherOptions\": [\"Option 1​\", \"Option 2\", \"Option 3\"]}]}";
        mockCheckAnswer.textJSON = new TextAsset(testQuestionData);

        TTcheckAnswerChapter5.userAnswer = "";
        TTcheckAnswerChapter5.selectedButton = option1GO.GetComponent<Button>();

        // Act
        mockCheckAnswer.checkAnswers();

        // Assert
        LogAssert.Expect(LogType.Log, "No Answer is Selected");
    }


    [Test]
    public void checkAnswers_CorrectAnswer_UpdatesSelectedButton()
    {
        // Arrange - arrange dummy question data
        string testQuestionData = "{\"QuizQuestions\": [{ \"type\": \"Multiple Choice\", \"prompt\": \"Test Question​\", \"correctAnswer\": \"Option 2\", \"otherOptions\": [\"Option 1​\", \"Option 3\", \"Option 4\"]}]}";
        mockCheckAnswer.textJSON = new TextAsset(testQuestionData);

        // Correct answer
        TTcheckAnswerChapter5.userAnswer = "Option 2";
        TTcheckAnswerChapter5.selectedButton = mockCheckAnswer.option2; 

        // Act
        mockCheckAnswer.checkAnswers();

        // Assert
        Assert.AreEqual(correctButtonSprite, TTcheckAnswerChapter5.selectedButton.image.sprite);

    }



    [Test]
    public void checkAnswers_SubmitAnswer_MakesOptionsNotInteractable()
    {
        // Arrange - arrange dummy question data
        string testQuestionData = "{\"QuizQuestions\": [{ \"type\": \"Multiple Choice\", \"prompt\": \"Test Question​\", \"correctAnswer\": \"Option 2\", \"otherOptions\": [\"Option 1​\", \"Option 3\", \"Option 4\"]}]}";

        mockCheckAnswer.textJSON = new TextAsset(testQuestionData);

        // Correct answer
        TTcheckAnswerChapter5.userAnswer = "Option 2";
        TTcheckAnswerChapter5.selectedButton = mockCheckAnswer.option2; 

        // Act
        mockCheckAnswer.checkAnswers();

        // Assert
        Assert.False(mockCheckAnswer.option1.interactable);
        Assert.False(mockCheckAnswer.option2.interactable);
        Assert.False(mockCheckAnswer.option3.interactable);
        Assert.False(mockCheckAnswer.option4.interactable);

    }

    [Test]
    public void checkAnswers_SubmitAnswer_MakesNextButtonActive()
    {
        // Arrange - arrange dummy question data
        string testQuestionData = "{\"QuizQuestions\": [{ \"type\": \"Multiple Choice\", \"prompt\": \"Test Question​\", \"correctAnswer\": \"Option 2\", \"otherOptions\": [\"Option 1​\", \"Option 3\", \"Option 4\"]}]}";

        mockCheckAnswer.textJSON = new TextAsset(testQuestionData);

        // Correct answer
        TTcheckAnswerChapter5.userAnswer = "Option 2";
        TTcheckAnswerChapter5.selectedButton = mockCheckAnswer.option2; 

        // Act
        mockCheckAnswer.checkAnswers();

        // Assert
        Assert.True(mockCheckAnswer.nextButton.gameObject.activeSelf);
        Assert.False(mockCheckAnswer.submitAnswer.gameObject.activeSelf);

    }

    [Test]
    public void checkAnswers_IncrementsQuestion_WhenCorrectAnswer()
    {
        // Arrange - arrange dummy question data
        string testQuestionData = "{\"QuizQuestions\": [{ \"type\": \"Multiple Choice\", \"prompt\": \"Test Question​\", \"correctAnswer\": \"Option 2\", \"otherOptions\": [\"Option 1​\", \"Option 3\", \"Option 4\"]}]}";

        mockCheckAnswer.textJSON = new TextAsset(testQuestionData);

        // Correct answer
        TTcheckAnswerChapter5.userAnswer = "Option 2";
        TTcheckAnswerChapter5.selectedButton = mockCheckAnswer.option2; 

        // Act
        mockCheckAnswer.checkAnswers();

        // Assert 
        Assert.AreEqual(2, TTProgressTrackerChapter5.progress);
        Assert.AreEqual(1, TTProgressTrackerChapter5.currentIndex);

    }


    [Test]
    public void checkAnswers_DoesNotIncrementQuestion_WhenWrongAnswer()
    {
        // Arrange - arrange dummy question data
        string testQuestionData = "{\"QuizQuestions\": [{ \"type\": \"Multiple Choice\", \"prompt\": \"Test Question​\", \"correctAnswer\": \"Option 2\", \"otherOptions\": [\"Option 1​\", \"Option 3\", \"Option 4\"]}]}";

        mockCheckAnswer.textJSON = new TextAsset(testQuestionData);

        // Wrong answer
        TTcheckAnswerChapter5.userAnswer = "Option 1";
        TTcheckAnswerChapter5.selectedButton = mockCheckAnswer.option1; 

        // Act
        mockCheckAnswer.checkAnswers();

        // Assert 
        Assert.AreEqual(1, TTProgressTrackerChapter5.progress);
        Assert.AreEqual(0, TTProgressTrackerChapter5.currentIndex);

    }


    [Test]
    public void checkAnswers_WrongAnswerForTrueOrFalse_ShowsOnlyWrongButton()
    {
        // Arrange - arrange dummy question data
        string testQuestionData = "{\"QuizQuestions\": [{ \"type\": \"True or False\", \"prompt\": \"Test Question​\", \"correctAnswer\": \"True\"}]}";

        mockCheckAnswer.textJSON = new TextAsset(testQuestionData);

        // Wrong answer
        TTcheckAnswerChapter5.userAnswer = "False";
        TTcheckAnswerChapter5.selectedButton = mockCheckAnswer.falseButton; 

        // Act
        mockCheckAnswer.checkAnswers();

        // Assert
        Assert.AreEqual(wrongButtonSprite, mockCheckAnswer.falseButton.image.sprite);
        Assert.AreNotEqual(correctButtonSprite, mockCheckAnswer.trueButton.image.sprite);
    }


    [Test]
    public void checkAnswers_WrongAnswerForMCQ_ShowsOnlyWrongButton()
    {
        // Arrange - arrange dummy question data
        string testQuestionData = "{\"QuizQuestions\": [{ \"type\": \"Multiple Choice\", \"prompt\": \"Test Question​\", \"correctAnswer\": \"Option 2\", \"otherOptions\": [\"Option 1​\", \"Option 3\", \"Option 4\"]}]}";

        mockCheckAnswer.textJSON = new TextAsset(testQuestionData);

        // set the text for each option - when answer is wrong, code should look for correct answer
        // by comparing the text of each option with the stored correctAnswer 
        option1TextGO.GetComponent<TextMeshProUGUI>().text = "Option 1";
        option2TextGO.GetComponent<TextMeshProUGUI>().text = "Option 2";
        option3TextGO.GetComponent<TextMeshProUGUI>().text = "Option 3";
        option4TextGO.GetComponent<TextMeshProUGUI>().text = "Option 4";

        // Wrong answer
        TTcheckAnswerChapter5.userAnswer = "Option 1";
        TTcheckAnswerChapter5.selectedButton = mockCheckAnswer.option1; 

        // Act
        mockCheckAnswer.checkAnswers();

        // Assert
        Assert.AreEqual(wrongButtonSprite, TTcheckAnswerChapter5.selectedButton.image.sprite);
        Assert.AreNotEqual(correctButtonSprite, mockCheckAnswer.option2.image.sprite);
    }


    [Test]
    public void checkAnswers_WrongAnswerForImageBased_ShowsOnlyWrongButton()
    {
        // Arrange - arrange dummy question data
        string testQuestionData = "{\"QuizQuestions\": [{ \"type\": \"Image-based\", \"prompt\": \"Test Question​\", \"correctAnswer\": \"Option 2\", \"otherOptions\": [\"Option 1​\", \"Option 3\", \"Option 4\"], \"image\": \"test_image\"}]}";

        mockCheckAnswer.textJSON = new TextAsset(testQuestionData);

        // set the text for each option - when answer is wrong, code should look for correct answer
        // by comparing the text of each option with the stored correctAnswer 
        option1TextGO.GetComponent<TextMeshProUGUI>().text = "Option 1";
        option2TextGO.GetComponent<TextMeshProUGUI>().text = "Option 2";
        option3TextGO.GetComponent<TextMeshProUGUI>().text = "Option 3";
        option4TextGO.GetComponent<TextMeshProUGUI>().text = "Option 4";

        // Wrong answer
        TTcheckAnswerChapter5.userAnswer = "Option 1";
        TTcheckAnswerChapter5.selectedButton = mockCheckAnswer.option1; 

        // Act
        mockCheckAnswer.checkAnswers();

        // Assert
        Assert.AreEqual(wrongButtonSprite, TTcheckAnswerChapter5.selectedButton.image.sprite);
        Assert.AreNotEqual(correctButtonSprite, mockCheckAnswer.option2.image.sprite);
    }


}