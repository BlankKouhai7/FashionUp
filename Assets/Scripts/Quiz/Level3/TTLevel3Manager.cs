using System;
using JetBrains.Annotations;
using NUnit.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TTLevel3Manager : MonoBehaviour
{

    [System.Serializable]
    public class question
    {
        public string instructions;
        public int correctValue;
        public int minimumValue;
        public int maximumValue;
        public string image; 
    }

    [System.Serializable]
    public class level3Quiz
    {
        public question[] chapter3Questions;
    }
    public TextAsset textJSON;

    public Button increaseButton;
    public Button decreaseButton;
    public TextMeshProUGUI valueText;
    private int currentValue;
    public TextMeshProUGUI instructionText;
    public TextMeshProUGUI resultText;
    public Image photoPlaceholder;

    private int minValue;
    private int maxValue;
    public Button submitButton;
    public Button nextButton;
    private bool hasAnswered;
    //private bool exceedLimit;

    public GameObject helpPanel;

    public Button helpButton;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        helpPanel.SetActive(false);
        hasAnswered = false;
        //exceedLimit = false;
        currentValue = 10;
        valueText.text = currentValue.ToString();
        increaseButton.onClick.AddListener(increaseValue);
        decreaseButton.onClick.AddListener(decreaseValue);
        minValue = 0; 
        maxValue = 20;

        // displaying the instructions 
         Debug.Log(textJSON.text);
        level3Quiz quizQuestions = JsonUtility.FromJson<level3Quiz>(textJSON.text);
       
        instructionText.text = quizQuestions.chapter3Questions[TTprogressTrackerLevel3.currentIndex].instructions;

        // display pictures
        //Debug.Log(quizQuestions.chapter3Questions[progressTrackerLevel3.currentIndex].image);
        photoPlaceholder.sprite = Resources.Load<Sprite>("level3Pictures/"+ quizQuestions.chapter3Questions[TTprogressTrackerLevel3.currentIndex].image);
        
        submitButton.gameObject.SetActive(false);
        submitButton.onClick.AddListener(checkAnswer);


        //helpButton.onClick.AddListener(showPanel);
    }

    // Update is called once per frame
    void Update()
    {
       
    }
    void FixedUpdate()
    {
        // if the user already answered 
        if (hasAnswered == true)
        {
           increaseButton.interactable = false;
           decreaseButton.interactable = false; 
        }
        else
        {
             valueText.text = currentValue.ToString();
        
        // check if the current value exceeds upper limit and lower limit 
        if( upperBoundLimit(20, Int32.Parse(valueText.text))== true)
        {
            increaseButton.interactable = false;
        }
        else if (lowerBoundLimit(0, Int32.Parse(valueText.text))== true)
        {
            decreaseButton.interactable = false;
        }
        else
        {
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
        //Debug.Log("Add value by 1");
        this.currentValue += 1;
        //Debug.Log("Current Value: " + this.currentValue.ToString());
        submitButton.gameObject.SetActive(true);

    }

    // decrease current value
    public void decreaseValue()
    {
        //Debug.Log("Reduce value by 1");
        this.currentValue -= 1;
        //Debug.Log("Current Value: " + this.currentValue.ToString());
        submitButton.gameObject.SetActive(true);
    }

    // check answer 
    public void checkAnswer()
    {
        hasAnswered = true;
        //increaseButton.interactable = false;
        //decreaseButton.interactable = false;
        int userAnswer = Int32.Parse(valueText.text);
        level3Quiz quizQuestions = JsonUtility.FromJson<level3Quiz>(textJSON.text);
        //resultText.text = "The correct answer is " + quizQuestions.chapter3Questions[TTprogressTrackerLevel3.currentIndex].correctValue;

        if(userAnswer == quizQuestions.chapter3Questions[TTprogressTrackerLevel3.currentIndex].correctValue)
        {
            
            valueText.color = new Color(255f/255f, 138f/255f, 255f/255f);
            //progressTrackerLevel3.currentScore += 1;
            TTprogressTrackerLevel3.progress += 1;
            TTprogressTrackerLevel3.currentIndex += 1;
           // Debug.Log("current index: " + TTprogressTrackerLevel3.currentIndex);
            //Debug.Log("current index: " + TTprogressTrackerLevel3.progress);
            resultText.text = "Correct Answer"; 

        }
        else
        {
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

    public int getCurrentValue()
    {
        return this.currentValue;
    }

    public void setCurrentValue(int val)
    {
        this.currentValue = val; 
    }
}
