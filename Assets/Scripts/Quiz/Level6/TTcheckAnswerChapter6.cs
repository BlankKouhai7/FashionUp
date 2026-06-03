using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TTcheckAnswerChapter6 : MonoBehaviour
{
    public static int questionIndex;
    public TextAsset textJSON;
    public static string userAnswer;
    public static bool answeredCorrectly = false;

    public Button submitAnswer;

    public static Button selectedButton;
    public Button option1;
    public Button option2;
    public Button option3;
    public Button option4;
    public Button nextButton;
    public TextMeshProUGUI scoreStatus;
    public GameObject TorFalse;
    public Button trueButton;
    public Button falseButton;

    //public GameObject TorFSection;
    //public GameObject MCQSection;
    //public GameObject imageBasedSection;

    [System.Serializable]
    public class question
    {
        public string type;
        public string prompt;
        public string correctAnswer;
        public string[] otherOptions;
    }

    [System.Serializable]
    public class quiz
    {
        public question[] QuizQuestions;
    }

    public void checkAnswers()
    {
        quiz quizQuestions = JsonUtility.FromJson<quiz>(textJSON.text);

        Debug.Log("Answer: " + userAnswer);

        if(selectedButton == null || userAnswer == "")
        {
            Debug.Log("No Answer is Displayed");
            return;
        }

        ColorBlock clr = selectedButton.colors;

        // CORRECT ANSWER
        if(checkSame(userAnswer, quizQuestions.QuizQuestions[questionIndex].correctAnswer))
        {
            Debug.Log("Correct Answer");

            answeredCorrectly = true;


            TTProgressTrackerChapter6.currentScore += 1;

            // Move to next question ONLY when correct
            TTProgressTrackerChapter6.progress += 1;
            TTProgressTrackerChapter6.currentIndex += 1;

            //selectedButton.image.sprite = Resources.Load<Sprite>("CorrectAnswer");
            selectedButton.GetComponent<Image>().sprite = Resources.Load<Sprite>("CorrectAnswer");
            selectedButton.GetComponent<Image>().color = Color.white;
            selectedButton.colors = clr;
            //selectedButton.image.color = Color.green;
            option1.interactable = false;
            option2.interactable = false;
            option3.interactable = false;
            option4.interactable = false;
        }

        // WRONG ANSWER
        else
        {
            answeredCorrectly = false;

            Debug.Log("Wrong Answer");

            

            //selectedButton.image.sprite = Resources.Load<Sprite>("wrongButton");
            selectedButton.GetComponent<Image>().sprite =Resources.Load<Sprite>("WrongAnswer");
            selectedButton.GetComponentInChildren<TextMeshProUGUI>().color = new Color(0f/255f,0f/255f,0f/255f);
            selectedButton.GetComponent<Image>().color = Color.white;
            selectedButton.colors = clr;
            //selectedButton.image.color = Color.red;
            selectedButton.interactable = false;
            // True or False
            if(determineType(quizQuestions.QuizQuestions[questionIndex].type) == "True or False")
            {
                Debug.Log("Type of question: " + quizQuestions.QuizQuestions[questionIndex].type);
            }

            // MCQ / Image-based
            else if(determineType(quizQuestions.QuizQuestions[questionIndex].type) == "Multiple Choice"
                 || determineType(quizQuestions.QuizQuestions[questionIndex].type) == "Image-based")
            {
                Debug.Log("Type of question: " + quizQuestions.QuizQuestions[questionIndex].type);

                // DO NOT SHOW CORRECT ANSWER
                // ONLY WRONG BUTTON SHOULD TURN RED
            }
        }

        nextButton.gameObject.SetActive(true);
        submitAnswer.gameObject.SetActive(false);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        answeredCorrectly = false;

        scoreStatus.text = "Score: " + TTProgressTrackerChapter6.currentScore.ToString();
    }

    // Update is called once per frame
    void Update()
    {

    }

    void FixedUpdate()
    {
        scoreStatus.text = "Score: " + TTProgressTrackerChapter6.currentScore.ToString();
    }

    public string determineType(String type)
    {
        string final = "Multiple Choice";

        if(type == "Multiple Choice")
        {
            final = "Multiple Choice";
        }
        else if(type == "Image-based")
        {
            final = "Image-based";
        }
        else if(type == "True or False")
        {
            final = "True or False";
        }

        return final;
    }

    public bool checkSame(string inputAns, string correctAns)
    {
        if(inputAns == correctAns)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}