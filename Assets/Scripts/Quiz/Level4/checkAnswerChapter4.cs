using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class checkAnswerChapter4 : MonoBehaviour
{
    public static int questionIndex;
    public TextAsset textJSON;
    public static string userAnswer = "";
    public Button submitAnswer;

    public static Button selectedButton;
    public Button option1;
    public Button option2;
    public Button option3;
    public Button option4;
    public Button nextButton;
    public TextMeshProUGUI scoreStatus;

    public Button trueButton;
    public Button falseButton;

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

        if (selectedButton == null || string.IsNullOrEmpty(userAnswer))
        {
            Debug.Log("No Answer is Selected");
            return;
        }

        question currentQuestion = quizQuestions.QuizQuestions[questionIndex];
        string questionType = determineType(currentQuestion.type);

        if (userAnswer == currentQuestion.correctAnswer)
        {
            Debug.Log("Correct Answer");
            progressTrackerChapter4.currentScore += 1;
            selectedButton.image.sprite = Resources.Load<Sprite>("CorrectAnswer");
        }
        else
        {
            Debug.Log("Wrong Answer");
            selectedButton.image.sprite = Resources.Load<Sprite>("WrongAnswer");
            selectedButton.GetComponentInChildren<TextMeshProUGUI>().color = new Color(0f/255f,0f/255f,0f/255f);

            if (questionType == "True or False")
            {
                if (trueButton.GetComponentInChildren<TextMeshProUGUI>().text == currentQuestion.correctAnswer)
                {
                    trueButton.image.sprite = Resources.Load<Sprite>("CorrectAnswer");
                }
                else
                {
                    falseButton.image.sprite = Resources.Load<Sprite>("CorrectAnswer");
                }
            }
            else
            {
                List<Button> options = new List<Button>() { option1, option2, option3, option4 };

                foreach (Button button in options)
                {
                    if (button == null || !button.gameObject.activeSelf) continue;

                    TextMeshProUGUI text = button.GetComponentInChildren<TextMeshProUGUI>();
                    if (text != null && text.text == currentQuestion.correctAnswer)
                    {
                        button.image.sprite = Resources.Load<Sprite>("CorrectAnswer");
                        break;
                    }
                }
            }
        }

        if (nextButton != null) nextButton.gameObject.SetActive(true);
        if (submitAnswer != null) submitAnswer.gameObject.SetActive(false);

        DisableButton(option1);
        DisableButton(option2);
        DisableButton(option3);
        DisableButton(option4);
        DisableButton(trueButton);
        DisableButton(falseButton);
    }

    void Start()
    {
        selectedButton = null;
        userAnswer = "";

        if (nextButton != null) nextButton.gameObject.SetActive(false);
        if (scoreStatus != null) scoreStatus.text = "Score: " + progressTrackerChapter4.currentScore.ToString();
    }

    void FixedUpdate()
    {
        if (scoreStatus != null) scoreStatus.text = "Score: " + progressTrackerChapter4.currentScore.ToString();
    }

    public string determineType(string type)
    {
        if (type == "Multiple Choice") return "Multiple Choice";
        if (type == "Image-based") return "Image-based";
        if (type == "True or False") return "True or False";
        return "Multiple Choice";
    }

    private void DisableButton(Button button)
    {
        if (button != null) button.interactable = false;
    }
}
