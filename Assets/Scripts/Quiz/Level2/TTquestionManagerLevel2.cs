using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TTquestionManagerLevel2 : MonoBehaviour
{
    // Initializing public variables for level 2's UI 
    public TextAsset textJSON;    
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
    public GameObject MCQField;
    public GameObject ImageBasedField;
    public GameObject ToFfield;
    public GameObject MCQQuestionField;

    public Image imagePlaceholder;
    public GameObject submitButton;

    // Initializing structure to fetch the data from the JSON files     
    [System.Serializable]
    public class question
    {
        public string type;
        public string prompt;
        public string correctAnswer;
        public string[] otherOptions;
        public string image;
    }

    // Store the data as an array in this object 
    [System.Serializable]
    public class quiz
    {
        public question[] QuizQuestions;
    }
    void Start()
    {

        //  submit button not appearing on first render until an answer is made
        submitButton.SetActive(false);

        // rendering the questions from the Json file
        quiz quizQuestions = JsonUtility.FromJson<quiz>(textJSON.text);
        //Debug.Log(quizQuestions.QuizQuestions[1].otherOptions[0]);

        // Randomize the options inserted to the quiz
        System.Random rnd = new System.Random();
        List<string> optionsDisplay = new List<string>();
        //int randomQuestionIndex = rnd.Next(quizQuestions.QuizQuestions.Length);
        TTcheckAnswerLevel2.questionIndex = TTprogressTrackerLevel2.currentIndex;
        
        // For 4 options : MCQ and image-based questions
        //if(quizQuestions.QuizQuestions[progressTracker.currentIndex].type == "Multiple Choice"|| quizQuestions.QuizQuestions[progressTracker.currentIndex].type == "Image-based")
        if(determineType(quizQuestions.QuizQuestions[TTprogressTrackerLevel2.currentIndex].type) == "Multiple Choice" || determineType(quizQuestions.QuizQuestions[TTprogressTrackerLevel2.currentIndex].type) == "Image-based")
        {
            // For displaying questions
            // For MCQ type questions
            if(determineType(quizQuestions.QuizQuestions[TTprogressTrackerLevel2.currentIndex].type) == "Multiple Choice")
            {
                MCQQuestionField.SetActive(true);
            }
            // For Image-based type questions 
            else
            {
                ImageBasedField.SetActive(true);
                ImageBasedQuestion.text = quizQuestions.QuizQuestions[TTprogressTrackerLevel2.currentIndex].prompt;
                imagePlaceholder.sprite = Resources.Load<Sprite>("level2Pictures/" +quizQuestions.QuizQuestions[TTprogressTrackerLevel2.currentIndex].image);
            }
            MCQField.SetActive(true);
             //Add correct value in list
            optionsDisplay.Add(quizQuestions.QuizQuestions[TTprogressTrackerLevel2.currentIndex].correctAnswer);
            // shuffle options 
            while(optionsDisplay.Count <4)
            {
                int randomIndex = rnd.Next(quizQuestions.QuizQuestions[TTprogressTrackerLevel2.currentIndex].otherOptions.Length);
                String newVal = quizQuestions.QuizQuestions[TTprogressTrackerLevel2.currentIndex].otherOptions[randomIndex];
                if(!optionsDisplay.Contains(newVal))
                {
                    optionsDisplay.Add(newVal);
                }
            }

            // Randomize the positions of the options
            List<string> shuffledList = optionsDisplay.OrderBy(x => UnityEngine.Random.value).ToList();

            // place them in each option
            prompt.text = quizQuestions.QuizQuestions[TTprogressTrackerLevel2.currentIndex].prompt;
            q1.text = shuffledList[0];
            q2.text = shuffledList[1];
            q3.text = shuffledList[2];
            q4.text = shuffledList[3];
        }
        // for 2 options 
        else
        {
            MCQQuestionField.SetActive(true);
            ToFfield.SetActive(true);

            // For displaying the question 
            ToFQuestion.text = quizQuestions.QuizQuestions[TTprogressTrackerLevel2.currentIndex].prompt;
        }
    }    

    // A function to determine the type of question.
    public string determineType(string type)
    {
        // Initialize final value
        string final = "Multiple Choice"; 
        // If the type of question is a multiple-choice question.
        if(type == "Multiple Choice")
        {
            final = "Multiple Choice";
        }
        // If the type of question is a image-based question. 
        else if(type == "Image-based")
        {
            final = "Image-based"; 
        }
        // If the type of question is a true or false question. 
        else if (type == "True or False")
        {
            final = "True or False";
        }
        return final;
    }
}
