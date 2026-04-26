using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class Level2T_QuestionManager : MonoBehaviour
{
    public Level2QuestionData[] questions;
    public Image equipmentImage;
    public TextMeshProUGUI questionText;
    public Button nextButton;
    public GameObject answerDropZone;

    public ProgressTracker progressTracker;

    public DraggableAnswer correctOption;
    public DraggableAnswer incorrectOption;
    public DraggableAnswer cantTellOption;
    public static bool hasPlayedLevel2Before = false;

    private Level2QuestionData[] selectedQuestions;

    private int currentQuestionIndex = 0;

    private bool showFeedback = false;
    private bool isAnswerCorrect = false;

    //Action event for when the quiz is over.
    public static event Action questions_completed;


    public void Start()
    {
        // Shuffle and select questions every time level starts
        ShuffleQuestions();
        SelectQuestionsForPlay();

        // Load the question
        LoadQuestion(0);
        hasPlayedLevel2Before = true;

        progressTracker.Initialize(selectedQuestions.Length); 

    }

    public void LoadQuestion(int index) 
    {
        // Make sure it's not going out of bounds
        if (index < questions.Length)
        {
            // Show the question image and set the question text
            equipmentImage.sprite = selectedQuestions[index].equipmentImage;
            questionText.text = "Is the solution correctly made up to the mark, from the point of view illustrated?\nYou can move to the next question only after answering correctly.";
            // Disable Next button until an answer is selected
            nextButton.interactable = false;

            // Reset sprites to default when a new question loads
            correctOption.GetComponent<AnswerFeedbackHandler>()?.SetDefault();
            incorrectOption.GetComponent<AnswerFeedbackHandler>()?.SetDefault();
            cantTellOption.GetComponent<AnswerFeedbackHandler>()?.SetDefault();
        }
    }

    public void CheckAnswer()
    {
        // Loop through children of the drop zone to find the current answer in drop box
        foreach (Transform child in answerDropZone.transform)
        {
            DraggableAnswer droppedAnswer = child.GetComponent<DraggableAnswer>();
            if (droppedAnswer != null)
            {
                // Compare the dropped answer to the correct answer in the question
                string userAnswer = droppedAnswer.answerValue;
                string correctAnswer = selectedQuestions[currentQuestionIndex].correctAnswer;

                // Get the feedback handler for each option
                var correctHandler = correctOption.GetComponent<AnswerFeedbackHandler>();
                var incorrectHandler = incorrectOption.GetComponent<AnswerFeedbackHandler>();
                var cantTellHandler = cantTellOption.GetComponent<AnswerFeedbackHandler>();


                if (userAnswer == correctAnswer)
                {
                    // give correct answer a green highlight sprite
                    droppedAnswer.GetComponent<AnswerFeedbackHandler>()?.SetCorrect();
                    isAnswerCorrect = true;
                }
                else
                {   // give incorrect answer a red highlight sprite
                    droppedAnswer.GetComponent<AnswerFeedbackHandler>()?.SetIncorrect();

                    isAnswerCorrect = false;
                }

                return; // Only one answer allowed, so break after checking
            }
        }
    }

    public void OnNextButtonClicked()
    {
        if (!showFeedback || !isAnswerCorrect)
        {
            CheckAnswer();
            showFeedback = true;

            if (isAnswerCorrect)
            {
                SetAllDraggable(false); // Freeze correct answer
            }

            return;
        }
        
        ResetAllAnswers();
        SetAllDraggable(true);

        currentQuestionIndex++;
        showFeedback = false;

        if (currentQuestionIndex < selectedQuestions.Length)
        {
            LoadQuestion(currentQuestionIndex);
            progressTracker.IncrementQuestion();
        }
        else
        {
            questions_completed?.Invoke();
        }
    }

    private void SetAllDraggable(bool isDraggable)
    {
        correctOption.SetDraggable(isDraggable);
        incorrectOption.SetDraggable(isDraggable);
        cantTellOption.SetDraggable(isDraggable);
    }

    private void ResetAllAnswers()
    {
        correctOption.ResetToOriginal();
        incorrectOption.ResetToOriginal();
        cantTellOption.ResetToOriginal();
    }

    private void ShuffleQuestions()
    {
        for (int i = 0; i < questions.Length; i++)
        {
            int randomIndex = UnityEngine.Random.Range(i, questions.Length);
            var temp = questions[i];
            questions[i] = questions[randomIndex];
            questions[randomIndex] = temp;
        }
    }


    // Select up to 10 shuffled questions for this session
    private void SelectQuestionsForPlay()
    {
        int questionsToPick = Mathf.Min(10, questions.Length);
        selectedQuestions = new Level2QuestionData[questionsToPick];

        for (int i = 0; i < questionsToPick; i++)
        {
            selectedQuestions[i] = questions[i];
        }
    }


}
