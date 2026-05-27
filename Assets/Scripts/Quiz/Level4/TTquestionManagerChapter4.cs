using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TTquestionManagerChapter4 : MonoBehaviour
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
        Debug.Log("TT QUESTION MANAGER CHAPTER 4 STARTED");

        if (submitButton != null)
        {
            submitButton.SetActive(false);
        }

        TTcheckAnswerChapter4.userAnswer = "";
        TTcheckAnswerChapter4.selectedButton = null;

        if (textJSON == null)
        {
            Debug.LogError("textJSON is NULL");
            return;
        }

        quiz quizQuestions = JsonUtility.FromJson<quiz>(textJSON.text);

        if (quizQuestions == null || quizQuestions.QuizQuestions == null)
        {
            Debug.LogError("Quiz JSON failed to load");
            return;
        }

        int index = TTProgressTrackerChapter4.currentIndex;

        if (index >= quizQuestions.QuizQuestions.Length)
        {
            Debug.LogError("Question index too high: " + index);
            return;
        }

        TTcheckAnswerChapter4.questionIndex = index;

        question currentQuestion = quizQuestions.QuizQuestions[index];

        HideAllSections();
        ResetButtons();

        string type = currentQuestion.type.Trim().ToLower();

        if (type == "multiple choice")
        {
            MCQQuestionField.SetActive(true);
            MCQField.SetActive(true);
            prompt.text = currentQuestion.prompt;
            ShowOptions(currentQuestion, 4);
        }
        else if (type == "2options")
        {
            MCQQuestionField.SetActive(true);
            MCQField.SetActive(true);
            prompt.text = currentQuestion.prompt;
            ShowTwoOptionsInOption2And3Positions(currentQuestion);
        }
        else if (type == "2optionsimage")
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
        else if (type == "image-based")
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

            ShowOptions(currentQuestion, 4);
        }
        else if (type == "true or false")
        {
            MCQQuestionField.SetActive(true);
            ToFfield.SetActive(true);
            ToFQuestion.text = currentQuestion.prompt;
        }
        else
        {
            Debug.LogError("UNKNOWN QUESTION TYPE = [" + type + "]");
        }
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
        if (MCQField != null) MCQField.SetActive(false);
        if (ImageBasedField != null) ImageBasedField.SetActive(false);
        if (ToFfield != null) ToFfield.SetActive(false);
        if (MCQQuestionField != null) MCQQuestionField.SetActive(false);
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
            if (btn != null)
            {
                btn.gameObject.SetActive(true);
                btn.interactable = true;
                btn.image.sprite = Resources.Load<Sprite>("normal_Button");
            }
        }
    }
}