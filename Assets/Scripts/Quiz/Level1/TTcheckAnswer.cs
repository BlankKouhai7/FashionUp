using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TTcheckAnswer : MonoBehaviour
{   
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
        Debug.Log(selectedButton);
        ColorBlock clr = selectedButton.colors;
        if(selectedButton == null || userAnswer == "")
        {
            Debug.Log("No Answer is Displayed");
            return;
        }
        else
        {
            //if(userAnswer == quizQuestions.QuizQuestions[questionIndex].correctAnswer)
            Debug.Log("Supposed Answer: "+ quizQuestions.QuizQuestions[questionIndex].correctAnswer);
            if(checkSame(userAnswer,quizQuestions.QuizQuestions[questionIndex].correctAnswer))
            {
                // indicate that the answer is correct
                Debug.Log("Correct Answer");
                clr.normalColor = Color.green;
                clr.disabledColor = Color.green;
                //progressTracker.currentScore += 1;
                TTProgressTracker.progress += 1;
                TTProgressTracker.currentIndex += 1;
                Debug.Log("Progress:" + TTProgressTracker.progress);
                Debug.Log("Current Index: " + TTProgressTracker.currentIndex);
                selectedButton.image.sprite = Resources.Load<Sprite>("correctButton");
            }
            else
            {
                //if(quizQuestions.QuizQuestions[questionIndex].type == "True or False")
                //if(TorFSection.activeSelf == true)
                if(determineType(quizQuestions.QuizQuestions[questionIndex].type) == "True or False")
                {
                    Debug.Log("Type of question: "  + quizQuestions.QuizQuestions[questionIndex].type);
                    if(userAnswer == falseButton.GetComponentInChildren<TextMeshProUGUI>().text)
                    {
                        falseButton.image.sprite = Resources.Load<Sprite>("wrongButton");
                        trueButton.image.sprite = Resources.Load<Sprite>("correctButton");
                    }
                    else
                    {
                        trueButton.image.sprite = Resources.Load<Sprite>("wrongButton");
                        falseButton.image.sprite = Resources.Load<Sprite>("correctButton");   
                    }
                    trueButton.interactable = false;
                    falseButton.interactable = false;
                }
                // indicate that the answer is wrong 
                //Debug.Log("Wrong Answer");
                //clr.normalColor = Color.red;
                //clr.disabledColor = Color.red;
                // Highlighting the correct answer from 
                //else if(quizQuestions.QuizQuestions[questionIndex].type == "Multiple Choice" || quizQuestions.QuizQuestions[questionIndex].type == "Image-based")
                else if(determineType(quizQuestions.QuizQuestions[questionIndex].type) == "Multiple Choice" || determineType(quizQuestions.QuizQuestions[questionIndex].type) == "Image-based")
                {
                    //Debug.Log("Type of question: "  + quizQuestions.QuizQuestions[questionIndex].type);
                    // find and highlight the correct answer
                    //List<Button> options = new List<Button>();
                    //options.Add(option1);
                    //options.Add(option2);
                    //options.Add(option3);
                    //options.Add(option4);
                    //Button correctAns = options.Find(ans => ans.GetComponentInChildren<TextMeshProUGUI>().text == quizQuestions.QuizQuestions[questionIndex].correctAnswer);
                    //Debug.Log("Correct Answer: "+correctAns);
                    //ColorBlock supposedlyCorrect = correctAns.colors;
                    //supposedlyCorrect.normalColor = Color.green;
                    //supposedlyCorrect.disabledColor = Color.green;
                    //correctAns.colors = supposedlyCorrect;
                    selectedButton.image.sprite = Resources.Load<Sprite>("wrongButton");
                    //correctAns.image.sprite = Resources.Load<Sprite>("correctButton");
                }
            }
        selectedButton.colors = clr;
        nextButton.gameObject.SetActive(true);
        submitAnswer.gameObject.SetActive(false);
        option1.interactable = false;
        option2.interactable = false;
        option3.interactable = false;
        option4.interactable = false;
        
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreStatus.text = "Score: " + progressTracker.currentScore.ToString(); 
   
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void FixedUpdate()
    {
        scoreStatus.text = "Score: " + progressTracker.currentScore.ToString(); 
    }

     public string determineType(string type)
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
        else if (type == "True or False")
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
