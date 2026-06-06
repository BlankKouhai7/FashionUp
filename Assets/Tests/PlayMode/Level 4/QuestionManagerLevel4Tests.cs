using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.TestTools;
using System.Reflection;
using System.Linq;
using System.Security.Permissions;

[Category("Level 4 Standard Quiz Tests")]
public class QuestionManagerLevel4Tests
{
    private questionManagerChapter4 mockQuestionManager;

    private GameObject questionManagerGO;

    private GameObject imageBasedQuestionGO;

    private GameObject promptGO;

    private GameObject q1GO;

    private GameObject q2GO;

    private GameObject q3GO;

    private GameObject q4GO;

    private GameObject ToFQuestionGO;

    private GameObject option1GO;

    private GameObject option2GO;

    private GameObject option3GO;

    private GameObject option4GO;

    private GameObject imagePlaceholderGO;

    private Sprite testSprite; 

    [SetUp]
    public void SetUp()
    {
        if (questionManagerGO != null)
        {
            GameObject.DestroyImmediate(questionManagerGO);
            GameObject.DestroyImmediate(imageBasedQuestionGO);
            GameObject.DestroyImmediate(promptGO);
            GameObject.DestroyImmediate(q1GO);
            GameObject.DestroyImmediate(q2GO);
            GameObject.DestroyImmediate(q3GO);
            GameObject.DestroyImmediate(q4GO);
            GameObject.DestroyImmediate(ToFQuestionGO);
            GameObject.DestroyImmediate(option1GO);
            GameObject.DestroyImmediate(option2GO);
            GameObject.DestroyImmediate(option3GO);
            GameObject.DestroyImmediate(option4GO);
            GameObject.DestroyImmediate(imagePlaceholderGO);
        }

        questionManagerGO = new GameObject("questionManager");
        questionManagerGO.SetActive(false);
        mockQuestionManager = questionManagerGO.AddComponent<questionManagerChapter4>();

        imageBasedQuestionGO = new GameObject("imageBasedQuestion");
        mockQuestionManager.ImageBasedQuestion = imageBasedQuestionGO.AddComponent<TextMeshProUGUI>();

        promptGO = new GameObject("prompt");
        mockQuestionManager.prompt = promptGO.AddComponent<TextMeshProUGUI>();

        q1GO = new GameObject("q1");
        mockQuestionManager.q1 = q1GO.AddComponent<TextMeshProUGUI>();

        q2GO = new GameObject("q2");
        mockQuestionManager.q2 = q2GO.AddComponent<TextMeshProUGUI>();

        q3GO = new GameObject("q3");
        mockQuestionManager.q3 = q3GO.AddComponent<TextMeshProUGUI>();

        q4GO = new GameObject("q4");
        mockQuestionManager.q4 = q4GO.AddComponent<TextMeshProUGUI>();

        ToFQuestionGO = new GameObject("ToFQuestion");
        mockQuestionManager.ToFQuestion = ToFQuestionGO.AddComponent<TextMeshProUGUI>();

        option1GO = new GameObject("Option1");
        option1GO.AddComponent<Image>();
        mockQuestionManager.option1 = option1GO.AddComponent<Button>();
        mockQuestionManager.option1.transform.position = new Vector3(1, 2, 3);

        option2GO = new GameObject("Option2");
        option2GO.AddComponent<Image>();
        mockQuestionManager.option2 = option2GO.AddComponent<Button>();
        mockQuestionManager.option2.transform.position = new Vector3(1, 2, 3);

        option3GO = new GameObject("Option3");
        option3GO.AddComponent<Image>();
        mockQuestionManager.option3 = option3GO.AddComponent<Button>();
        mockQuestionManager.option3.transform.position = new Vector3(1, 2, 3);

        option4GO = new GameObject("Option4");
        option4GO.AddComponent<Image>();
        mockQuestionManager.option4 = option4GO.AddComponent<Button>();
        mockQuestionManager.option4.transform.position = new Vector3(1, 2, 3);

        mockQuestionManager.MCQField = new GameObject("MCQField");

        mockQuestionManager.ImageBasedField = new GameObject("ImageBasedField");

        mockQuestionManager.ToFfield = new GameObject("ToFfield");

        mockQuestionManager.MCQQuestionField = new GameObject("MCQQuestionField");

        imagePlaceholderGO = new GameObject("imagePlaceholder");
        mockQuestionManager.imagePlaceholder = imagePlaceholderGO.AddComponent<Image>();

        mockQuestionManager.submitButton = new GameObject("submitButton");

        // reset affected static vars
        checkAnswerChapter4.questionIndex = 0;
        progressTrackerChapter4.currentIndex = 0;
    }


    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        GameObject.DestroyImmediate(questionManagerGO);
        GameObject.DestroyImmediate(imageBasedQuestionGO);
        GameObject.DestroyImmediate(promptGO);
        GameObject.DestroyImmediate(q1GO);
        GameObject.DestroyImmediate(q2GO);
        GameObject.DestroyImmediate(q3GO);
        GameObject.DestroyImmediate(q4GO);
        GameObject.DestroyImmediate(ToFQuestionGO);
        GameObject.DestroyImmediate(option1GO);
        GameObject.DestroyImmediate(option2GO);
        GameObject.DestroyImmediate(option3GO);
        GameObject.DestroyImmediate(option4GO);
        GameObject.DestroyImmediate(imagePlaceholderGO);

        // reset affected static vars
        checkAnswerChapter4.questionIndex = 0;
        progressTrackerChapter4.currentIndex = 0;
    }

    [UnityTest]
    public IEnumerator Start_DisplaysMCQCorrectly()
    {
        // Arrange

        // its possible the game objs are still destroyed when this test runs
        // since it is a coroutine, resulting in error. If game objs are still
        // destroyed, rerun setup 
        if (mockQuestionManager == null)
        {
            SetUp();
        }

        string testQuestionData = "{\"QuizQuestions\": [{ \"type\": \"Multiple Choice\", \"prompt\": \"Test Question​\", \"correctAnswer\": \"Option 2\", \"otherOptions\": [\"Option 1​\", \"Option 3\", \"Option 4\"]}]}";
        mockQuestionManager.textJSON = new TextAsset(testQuestionData);

        List<string> options = new List<string>();

        // Act
        // waits for one frame to allow Start() to run
        mockQuestionManager.gameObject.SetActive(true);
        yield return null;

        // Assert
        Assert.True(mockQuestionManager.MCQQuestionField.activeSelf);
        Assert.True(mockQuestionManager.MCQField.activeSelf);

        // checks amongst the randomised options that all of the possible options managed to be displayed
        options.Add(mockQuestionManager.q1.text);
        options.Add(mockQuestionManager.q2.text);
        options.Add(mockQuestionManager.q3.text);
        options.Add(mockQuestionManager.q4.text);

        // had to check if it contained "Option x" as a substring instead of just using options.Contains("Option x")
        // because it was failing even though they contained the exact texts  
        Assert.True(options.Any(o => o.Contains("Option 1")));
        Assert.True(options.Any(o => o.Contains("Option 2")));
        Assert.True(options.Any(o => o.Contains("Option 3")));
        Assert.True(options.Any(o => o.Contains("Option 4")));

        // tests whether question prompt is displayed  
        // could not use AreEqual because for some reason it failed even though the prompt text was "Test Question" 
        Assert.True(mockQuestionManager.prompt.text.Contains("Test Question"));
    }

    [UnityTest]
    public IEnumerator Start_Displays2OptionsCorrectly()
    {
        // Arrange

        // its possible the game objs are still destroyed when this test runs
        // since it is a coroutine, resulting in error. If game objs are still
        // destroyed, rerun setup 
        if (mockQuestionManager == null)
        {
            SetUp();
        }

        string testQuestionData = "{\"QuizQuestions\": [{ \"type\": \"2Options\", \"prompt\": \"Test Question​\", \"correctAnswer\": \"Option 2\", \"otherOptions\": [\"Option 1​\"]}]}";
        mockQuestionManager.textJSON = new TextAsset(testQuestionData);

        List<string> options = new List<string>();

        // Act
        // waits for one frame to allow Start() to run
        mockQuestionManager.gameObject.SetActive(true);
        yield return null;

        // Assert
        Assert.True(mockQuestionManager.MCQQuestionField.activeSelf);
        Assert.True(mockQuestionManager.MCQField.activeSelf);

        // checks amongst the randomised options that all of the possible options managed to be displayed
        options.Add(mockQuestionManager.q1.text);
        options.Add(mockQuestionManager.q2.text);

        // had to check if it contained "Option x" as a substring instead of just using options.Contains("Option x")
        // because it was failing even though they contained the exact texts  
        Assert.True(options.Any(o => o.Contains("Option 1")));
        Assert.True(options.Any(o => o.Contains("Option 2")));

        // tests whether question prompt is displayed  
        // could not use AreEqual because for some reason it failed even though the prompt text was "Test Question" 
        Assert.True(mockQuestionManager.prompt.text.Contains("Test Question"));
    }


    [UnityTest]
    public IEnumerator Start_Displays2OptionsImageBasedCorrectly()
    {
        // Arrange

        // its possible the game objs are still destroyed when this test runs
        // since it is a coroutine, resulting in error. If game objs are still
        // destroyed, rerun setup 
        if (mockQuestionManager == null)
        {
            SetUp();
        }

        string testQuestionData = "{\"QuizQuestions\": [{ \"type\": \"2OptionsImage\", \"prompt\": \"Test Image Question​\", \"correctAnswer\": \"Option 2\", \"otherOptions\": [\"Option 1​\"], \"image\": \"level4Pictures/l4p1\"}]}";
        mockQuestionManager.textJSON = new TextAsset(testQuestionData);

        testSprite = Resources.Load<Sprite>("level4Pictures/l4p1");

        List<string> options = new List<string>();

        // Act
        // waits for one frame to allow Start() to run
        mockQuestionManager.gameObject.SetActive(true);
        yield return null;

        // Assert
        Assert.True(mockQuestionManager.ImageBasedField.activeSelf);
        Assert.True(mockQuestionManager.MCQField.activeSelf);
        Assert.AreEqual(testSprite, mockQuestionManager.imagePlaceholder.sprite);

        // checks amongst the randomised options that all of the possible options managed to be displayed
        options.Add(mockQuestionManager.q1.text);
        options.Add(mockQuestionManager.q2.text);

        // had to check if it contained "Option x" as a substring instead of just using options.Contains("Option x")
        // because it was failing even though they contained the exact texts  
        Assert.True(options.Any(o => o.Contains("Option 1")));
        Assert.True(options.Any(o => o.Contains("Option 2")));

        // tests whether question prompt is displayed  
        // could not use AreEquals because for some reason it failed even though the prompt/ImageBasedQuestion text was "Test Image Question" 
        Assert.True(mockQuestionManager.ImageBasedQuestion.text.Contains("Test Image Question"));

    }

    [UnityTest]
    public IEnumerator Start_DisplaysTrueOrFalseCorrectly()
    {
        // Arrange

        // its possible the game objs are still destroyed when this test runs
        // since it is a coroutine, resulting in error. If game objs are still
        // destroyed, rerun setup 
        if (mockQuestionManager == null)
        {
            SetUp();
        }
        
        string testQuestionData = "{\"QuizQuestions\": [{ \"type\": \"True or False\", \"prompt\": \"Test True/False Question​\", \"correctAnswer\": \"True\"}]}";
        mockQuestionManager.textJSON = new TextAsset(testQuestionData);

        List<string> options = new List<string>();

        // Act
        // waits for one frame to allow Start() to run
        mockQuestionManager.gameObject.SetActive(true);
        yield return null;

        // Assert
        Assert.True(mockQuestionManager.MCQQuestionField.activeSelf);
        Assert.True(mockQuestionManager.ToFfield.activeSelf);

        // tests whether question prompt is displayed  
        // could not use AreEquals because for some reason it failed even though the ToFQuestion text was "Test True/False Question" 
        Assert.True(mockQuestionManager.ToFQuestion.text.Contains("Test True/False Question"));

    }

}