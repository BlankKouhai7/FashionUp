using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TTcheckAnswer : MonoBehaviour
{   
    // Initializing public variables for level 1's UI 
    public static int questionIndex;
    public TextAsset textJSON;
    public static string userAnswer ;
    public Button submitAnswer;
    public static Button selectedButton;
    public Button option1;
    public Button option2;
    public Button option3;
    public Button option4;
    public Button nextButton;
    public GameObject TorFalse;
    public Button trueButton;
    public Button falseButton;
    
     // Initializing structure to fetch the data from the JSON files     
    [System.Serializable]
    public class question
    {
        public string type;
        public string prompt;
        public string correctAnswer;
        public string[] otherOptions;
    }
    
    // Store the data as an array in this object 
    [System.Serializable]
    public class quiz
    {
        public question[] QuizQuestions;
    }

    // This shall be used for the submit button. 
    // It shall validate the user's answer from the value in the selectedButton variable
    // Change the UI based on whether user gets the answer correct or wrong
    public void checkAnswers()
    {
        // Fetch questions from JSON file
        quiz quizQuestions = JsonUtility.FromJson<quiz>(textJSON.text);
        
        // If the user did not answer anything, DO NOT DO ANYTHING
        if(selectedButton == null || userAnswer == "")
        {
            Debug.Log("No Answer is Displayed");
            return;
        }
        else
        {
            // If the answer is correct
            if(checkSame(userAnswer,quizQuestions.QuizQuestions[questionIndex].correctAnswer))
            {
                // provide indicator that the answer is correct
                // For time trials, the progress will also increase by 1 if they get the correct answer.
                TTProgressTracker.progress += 1;
                TTProgressTracker.currentIndex += 1;
                selectedButton.image.sprite = Resources.Load<Sprite>("CorrectAnswer");
            }
            //If the answer is wrong  
            else
            {
                 // If the type of the current question is a true-or-false question
                if(determineType(quizQuestions.QuizQuestions[questionIndex].type) == "True or False")
                {
                    // If the user answers false and it is wrong
                    if(userAnswer == falseButton.GetComponentInChildren<TextMeshProUGUI>().text)
                    {
                        // Change button sprites
                        falseButton.image.sprite = Resources.Load<Sprite>("WrongAnswer");
                        falseButton.GetComponentInChildren<TextMeshProUGUI>().color = new Color(0f/255f,0f/255f,0f/255f);
                    }
                        // vice-versa
                    else
                    {
                        // Change button sprites
                        trueButton.image.sprite = Resources.Load<Sprite>("WrongAnswer");
                        trueButton.GetComponentInChildren<TextMeshProUGUI>().color = new Color(0f/255f,0f/255f,0f/255f);
                    }
                    // Deactivate the buttons, because the user just answered the question,
                    trueButton.interactable = false;
                    falseButton.interactable = false;
                }
                // If the type of the current question is a multiple-choice question or an image-based question
                else if(determineType(quizQuestions.QuizQuestions[questionIndex].type) == "Multiple Choice" || determineType(quizQuestions.QuizQuestions[questionIndex].type) == "Image-based")
                {
                    // Provide indicator that the answer is wrong. 
                    // In time trials, the user will not progress if the answer is wrong.  
                    selectedButton.image.sprite = Resources.Load<Sprite>("WrongAnswer");
                    selectedButton.GetComponentInChildren<TextMeshProUGUI>().color = new Color(0f/255f,0f/255f,0f/255f);
                }
            }
        
        // User can proceed to the next question by showing the "Next" button
        nextButton.gameObject.SetActive(true);
        submitAnswer.gameObject.SetActive(false);
        
        // Deactivate the buttons, because the user just answered the question
        option1.interactable = false;
        option2.interactable = false;
        option3.interactable = false;
        option4.interactable = false;
        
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

    // A function for assisting in validating the user answer with the JSON file's.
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
