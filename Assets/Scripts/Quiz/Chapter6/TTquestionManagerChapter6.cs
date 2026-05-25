using System;
using System.Collections.Generic;
using System.Linq;
using Mono.Cecil;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class TTquestionManagerChapter6 : MonoBehaviour
{
    
    public TextAsset textJSON;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    public TextMeshProUGUI ImageBasedQuestion; 
    public TextMeshProUGUI prompt;
    public TextMeshProUGUI q1;
    public TextMeshProUGUI q2;
    public TextMeshProUGUI q3;
    public TextMeshProUGUI q4;
    public TextMeshProUGUI ToFQuestion;

    public Button option1;
    public Button option2;
    public Button option3;
    public Button option4;
    // variable for keeping selected answer
    private string selectedAnswer;
    public GameObject MCQField;
    public GameObject ImageBasedField;
    public GameObject ToFfield;
    public GameObject MCQQuestionField;

    public Image imagePlaceholder;
    public GameObject submitButton;

    
    [System.Serializable]
    public class question
    {
        public string type;
        public string prompt;
        public string correctAnswer;
        public string[] otherOptions;
        public string image;
    }

    [System.Serializable]
    public class quiz
    {
        public question[] QuizQuestions;
    }
    void Start()
{

    //  submit button not appearing on first render until an answer is made
    submitButton.SetActive(false);

    // reset button states for Time Trial
    option1.interactable = true;
    option2.interactable = true;
    option3.interactable = true;
    option4.interactable = true;

    // reset button sprites
    option1.image.sprite = Resources.Load<Sprite>("normal_Button");
    option2.image.sprite = Resources.Load<Sprite>("normal_Button");
    option3.image.sprite = Resources.Load<Sprite>("normal_Button");
    option4.image.sprite = Resources.Load<Sprite>("normal_Button");

    // rendering the questions from the Json file
    quiz quizQuestions = JsonUtility.FromJson<quiz>(textJSON.text);

    // Randomize the options inserted to the quiz
    System.Random rnd = new System.Random();

    List<string> optionsDisplay = new List<string>();

    //int randomQuestionIndex = rnd.Next(quizQuestions.QuizQuestions.Length);

    TTcheckAnswerChapter6.questionIndex = TTProgressTrackerChapter6.currentIndex;

    // For 4 options : MCQ and image-based questions
    //if(quizQuestions.QuizQuestions[progressTracker.currentIndex].type == "Multiple Choice"|| quizQuestions.QuizQuestions[progressTracker.currentIndex].type == "Image-based")

    if(determineType(quizQuestions.QuizQuestions[TTProgressTrackerChapter6.currentIndex].type) == "Multiple Choice"
    || determineType(quizQuestions.QuizQuestions[TTProgressTrackerChapter6.currentIndex].type) == "Image-based")
    {
        Debug.Log("4 Options");

        // For displaying questions
        // For MCQ type questions

        //if(quizQuestions.QuizQuestions[progressTracker.currentIndex].type == "Multiple Choice")

        if(determineType(quizQuestions.QuizQuestions[TTProgressTrackerChapter6.currentIndex].type) == "Multiple Choice")
        {
            MCQQuestionField.SetActive(true);
        }

        // For Image-based type questions 
        else
        {
            ImageBasedField.SetActive(true);

            ImageBasedQuestion.text =
            quizQuestions.QuizQuestions[TTProgressTrackerChapter6.currentIndex].prompt;

            imagePlaceholder.sprite =
            Resources.Load<Sprite>(
            quizQuestions.QuizQuestions[TTProgressTrackerChapter6.currentIndex].image);
        }

        MCQField.SetActive(true);

        //Add correct value in list
        optionsDisplay.Add(
        quizQuestions.QuizQuestions[TTProgressTrackerChapter6.currentIndex].correctAnswer);

        // shuffle options 
        while(optionsDisplay.Count <4)
        {
            int randomIndex =
            rnd.Next(
            quizQuestions.QuizQuestions[TTProgressTrackerChapter6.currentIndex].otherOptions.Length);

            String newVal =
            quizQuestions.QuizQuestions[TTProgressTrackerChapter6.currentIndex].otherOptions[randomIndex];

            if(!optionsDisplay.Contains(newVal))
            {
                optionsDisplay.Add(newVal);
            }
        }

        // Randomize the positions of the options
        List<string> shuffledList =
        optionsDisplay.OrderBy(x => UnityEngine.Random.value).ToList();

        // place them in each option
        prompt.text =
        quizQuestions.QuizQuestions[TTProgressTrackerChapter6.currentIndex].prompt;

        q1.text = shuffledList[0];
        q2.text = shuffledList[1];
        q3.text = shuffledList[2];
        q4.text = shuffledList[3];
    }

    // for 2 options 
    else
    {
        Debug.Log("2 Options");

        MCQQuestionField.SetActive(true);

        ToFfield.SetActive(true);

        // For displaying the question 
        ToFQuestion.text =
        quizQuestions.QuizQuestions[TTProgressTrackerChapter6.currentIndex].prompt;
    }
}   

    // Update is called once per frame
    void Update()
    {
    }

    public string determineType(String type)
    {
        string final = ""; 
        if(type == "Multiple Choice")
        {
            final = "Multiple Choice";
        }
        else if(type == "Image-based")
        {
            final = "Image-based"; 
        }
        else if (type == "True or False")
        {
            final = "True or False";
        }
        return final;
    }
}