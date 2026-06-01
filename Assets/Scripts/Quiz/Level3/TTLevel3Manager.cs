using System;
using JetBrains.Annotations;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TTLevel3Manager : MonoBehaviour
{
    // Initializing structure to fetch the data from the JSON files     
    [System.Serializable]
    public class question
    {
        public string instructions;
        public int correctValue;
        public int minimumValue;
        public int maximumValue;
        public string image; 
    }
    
    // Store the data as an array in this object 
    [System.Serializable]
    public class level3Quiz
    {
        public question[] chapter3Questions;
    }
    
    // Initializing public variables for level 3's UI 
    public TextAsset textJSON;

    public Button increaseButton;
    public Button decreaseButton;
    public TextMeshProUGUI valueText;
    private int currentValue;
    public TextMeshProUGUI instructionText;
    public TextMeshProUGUI resultText;
    public Image photoPlaceholder;
    public Button submitButton;
    public Button nextButton;
    private bool hasAnswered;
    public GameObject helpPanel;

    public Button helpButton;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // turn of instruction panel
        helpPanel.SetActive(false);

        // initialize variables 
        hasAnswered = false;
        currentValue = 10;
        valueText.text = currentValue.ToString();
        
        // adding functionality to the gameobjects
        increaseButton.onClick.AddListener(increaseValue);
        decreaseButton.onClick.AddListener(decreaseValue);

        // displaying the question and image on start of render 
        level3Quiz quizQuestions = JsonUtility.FromJson<level3Quiz>(textJSON.text);       
        instructionText.text = quizQuestions.chapter3Questions[TTprogressTrackerLevel3.currentIndex].instructions;

        // display pictures
        photoPlaceholder.sprite = Resources.Load<Sprite>("level3Pictures/"+ quizQuestions.chapter3Questions[TTprogressTrackerLevel3.currentIndex].image);
        
        // Give functionality for submit button. 
        submitButton.gameObject.SetActive(false);
        submitButton.onClick.AddListener(checkAnswer);
    }

    void FixedUpdate()
    {
        // if the user already answered 
        if (hasAnswered == true)
        {
            // deactivate the buttons accept "next" button
            increaseButton.interactable = false;
            decreaseButton.interactable = false; 
        }
        else
        {
             valueText.text = currentValue.ToString();
        
            // check if the current value exceeds upper limit and lower limit 
        if( upperBoundLimit(20, Int32.Parse(valueText.text))== true)
        {
            // deactivate the increase button
            increaseButton.interactable = false;
        }
        else if (lowerBoundLimit(0, Int32.Parse(valueText.text))== true)
        {
            // deactivate the decrease button 
            decreaseButton.interactable = false;
        }
        else
        {
            // default
            increaseButton.interactable = true;
            decreaseButton.interactable = true;
        }
        // hides the panel when the user taps any parts of the screen AND the info panel is active
        if(helpPanel.activeSelf == true && detectInput())
        {
            hidePanel();
        }
        }
    }

    // increase current value 
    public void increaseValue()
    {
        this.currentValue += 1;
        submitButton.gameObject.SetActive(true);
    }

    // decrease current value
    public void decreaseValue()
    {
        this.currentValue -= 1;
        submitButton.gameObject.SetActive(true);
    }

    // check answer 
    public void checkAnswer()
    {
        // Fetch Json file 
        hasAnswered = true;
        int userAnswer = Int32.Parse(valueText.text);
        level3Quiz quizQuestions = JsonUtility.FromJson<level3Quiz>(textJSON.text);
        if(userAnswer == quizQuestions.chapter3Questions[TTprogressTrackerLevel3.currentIndex].correctValue)
        {
            // For time trials, if the user gets a correct answer, the text of the user's input will be turned to a purple colour
            // AND the progress will increase by one 
            valueText.color = new Color(255f/255f, 138f/255f, 255f/255f);
            TTprogressTrackerLevel3.progress += 1;
            TTprogressTrackerLevel3.currentIndex += 1;
            resultText.text = "Correct Answer"; 

        }
        else
        {
            // If the user gets the answer wrong, the text of the user's input will be set to a red colour
            // AND the progress will not increase. 
            valueText.color = new Color(233f/255f,118f/255f,111f/255f);
            resultText.text = "Wrong Answer";
        }
        nextButton.gameObject.SetActive(true);
        submitButton.gameObject.SetActive(false);
        resultText.gameObject.SetActive(true);
    }

    // If value is higher than the maximum value 
    public bool upperBoundLimit(int higherBound, int value)
    {
        if(value >= higherBound)
        {
            return true;
        }
        
        else
        {
            return false;
        }
    }

    // If value is lower than the minimum value
    public bool lowerBoundLimit(int lowerBound, int value)
    {
        if(value <= lowerBound)
        {
            return true;
        }
        else{return false;}
    }

    // Show info panel
    public void showPanel()
    {
        Debug.Log("Show Panel");
        helpPanel.SetActive(true);
    }

    // Hide info panel
    public void hidePanel()
    {
        helpPanel.SetActive(false);
    }

    // Detect any input: Mouse and touch screen 
    public bool detectInput()
    {
        if(Input.GetMouseButtonDown(0))
        {
            return true;
        }
        else if(Input.touchCount>0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    // For unit testing
    public int getCurrentValue()
    {
        return this.currentValue;
    }

    // For unit testing 
    public void setCurrentValue(int val)
    {
        this.currentValue = val; 
    }
}
