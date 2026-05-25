using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TTcheckAnswerChapter4 : MonoBehaviour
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
    public GameObject TorFalse;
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
        public string chapter;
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

        if (checkSame(userAnswer, currentQuestion.correctAnswer))
        {
            Debug.Log("Correct Answer");
            selectedButton.image.sprite = Resources.Load<Sprite>("correctButton");

            // Time Trial feature: only correct answers move to the next question.
            TTProgressTrackerChapter4.progress += 1;
            TTProgressTrackerChapter4.currentIndex += 1;
        }
        else
        {
            Debug.Log("Wrong Answer");
            selectedButton.image.sprite = Resources.Load<Sprite>("wrongButton");

            // Time Trial feature: wrong MCQ answers do not reveal the correct option.
            // True/False still shows correct/wrong button feedback.
            if (questionType == "True or False")
            {
                if (trueButton != null && trueButton.GetComponentInChildren<TextMeshProUGUI>().text == currentQuestion.correctAnswer)
                {
                    trueButton.image.sprite = Resources.Load<Sprite>("correctButton");
                }
                else if (falseButton != null)
                {
                    falseButton.image.sprite = Resources.Load<Sprite>("correctButton");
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
    }

    public string determineType(string type)
    {
        if (type == "Multiple Choice") return "Multiple Choice";
        if (type == "Image-based") return "Image-based";
        if (type == "2Options") return "Multiple Choice";
        if (type == "2OptionsImage") return "Image-based";
        if (type == "True or False") return "True or False";
        return "Multiple Choice";
    }

    public bool checkSame(string inputAns, string correctAns)
    {
        return inputAns == correctAns;
    }

    private void DisableButton(Button button)
    {
        if (button != null) button.interactable = false;
    }
}
