using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class questionManagerChapter4 : MonoBehaviour
{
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

    private Vector3 option1StartPosition;
    private Vector3 option2StartPosition;
    private Vector3 option3StartPosition;
    private Vector3 option4StartPosition;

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
        public string chapter;
        public question[] QuizQuestions;
    }

    void Awake()
    {
        option1StartPosition = option1.transform.position;
        option2StartPosition = option2.transform.position;
        option3StartPosition = option3.transform.position;
        option4StartPosition = option4.transform.position;
    }

    void Start()
    {
        Debug.Log("QUESTION MANAGER CHAPTER 4 STARTED");

        submitButton.SetActive(false);

        checkAnswerChapter4.userAnswer = "";
        checkAnswerChapter4.selectedButton = null;

        quiz quizQuestions = JsonUtility.FromJson<quiz>(textJSON.text);

        int index = progressTrackerChapter4.currentIndex;

        if (index >= quizQuestions.QuizQuestions.Length)
        {
            Debug.LogError("Question index is too high: " + index);
            return;
        }

        checkAnswerChapter4.questionIndex = index;

        question currentQuestion = quizQuestions.QuizQuestions[index];

        Debug.Log("Current Question Type: [" + currentQuestion.type + "]");
        Debug.Log("Current Question Prompt: " + currentQuestion.prompt);

        HideAllSections();
        ResetButtons();

        string type = currentQuestion.type.Trim();

        if (type == "Multiple Choice")
        {
            ShowQuestionText(currentQuestion.prompt);
            ShowOptions(currentQuestion, 4);
        }
        else if (type == "2Options")
        {
            ShowQuestionText(currentQuestion.prompt);
            ShowTwoOptionsInOption2And3Positions(currentQuestion);
        }
        else if (type == "2OptionsImage")
        {
            ImageBasedField.SetActive(true);
            MCQField.SetActive(true);

            ImageBasedQuestion.text = currentQuestion.prompt;

            Sprite img = Resources.Load<Sprite>(currentQuestion.image);
            if (img != null)
            {
                imagePlaceholder.sprite = img;
            }
            else
            {
                Debug.LogError("Image not found: " + currentQuestion.image);
            }

            ShowTwoOptionsInOption2And3Positions(currentQuestion);
        }
        else if (type == "True or False")
        {
            MCQQuestionField.SetActive(true);
            ToFfield.SetActive(true);

            ToFQuestion.text = currentQuestion.prompt;
        }
        else
        {
            Debug.LogError("Unknown question type: " + type);
        }
    }

    void ShowQuestionText(string questionText)
    {
        MCQQuestionField.SetActive(true);
        MCQField.SetActive(true);
        prompt.text = questionText;
    }

    void ShowOptions(question currentQuestion, int optionCount)
    {
        List<string> options = new List<string>();
        options.Add(currentQuestion.correctAnswer);

        if (currentQuestion.otherOptions != null)
        {
            options.AddRange(currentQuestion.otherOptions);
        }

        List<string> shuffled = options.OrderBy(x => Random.value).ToList();

        option1.gameObject.SetActive(true);
        option2.gameObject.SetActive(true);
        option3.gameObject.SetActive(optionCount >= 3);
        option4.gameObject.SetActive(optionCount >= 4);

        q1.text = shuffled[0];
        q2.text = shuffled[1];

        if (optionCount >= 3) q3.text = shuffled[2];
        if (optionCount >= 4) q4.text = shuffled[3];
    }

    void ShowTwoOptionsInOption2And3Positions(question currentQuestion)
    {
        List<string> options = new List<string>();
        options.Add(currentQuestion.correctAnswer);

        if (currentQuestion.otherOptions != null)
        {
            options.AddRange(currentQuestion.otherOptions);
        }

        List<string> shuffled = options.OrderBy(x => Random.value).ToList();

        option1.gameObject.SetActive(true);
        option2.gameObject.SetActive(true);
        option3.gameObject.SetActive(false);
        option4.gameObject.SetActive(false);

        option1.transform.position = option2StartPosition;
        option2.transform.position = option3StartPosition;

        q1.text = shuffled[0];
        q2.text = shuffled[1];
    }

    void HideAllSections()
    {
        MCQField.SetActive(false);
        ImageBasedField.SetActive(false);
        ToFfield.SetActive(false);
        MCQQuestionField.SetActive(false);
    }

    void ResetButtons()
    {
        option1.transform.position = option1StartPosition;
        option2.transform.position = option2StartPosition;
        option3.transform.position = option3StartPosition;
        option4.transform.position = option4StartPosition;

        Button[] buttons = { option1, option2, option3, option4 };

        foreach (Button btn in buttons)
        {
            btn.gameObject.SetActive(true);
            btn.interactable = true;
            btn.image.sprite = Resources.Load<Sprite>("normal_Button");
        }
    }
}