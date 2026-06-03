using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NUnit.Framework.Constraints;
using System.Linq.Expressions;


public class updateAnswer : MonoBehaviour
{
    // Initalizing UI sections. 
    public GameObject submitButton;
    public GameObject mcqSection;
    public GameObject TorFSection;

    // Selecting the user's choice
    public void updateUserAnswer()
    {
        // If the buttons for multiple-choice questions are active.
        if(mcqSection.activeSelf == true)
        {
            // Reset the buttons of all of the sprites.
            foreach(Button options in mcqSection.GetComponentsInChildren<Button>())
            {
                resetSprite(options);
            }
        }
        // If the buttons for true-or-false questions are active.
        else if(TorFSection.activeSelf == true)
        {
            // Reset the buttons of all of the sprites.
            foreach(Button options in TorFSection.GetComponentsInChildren<Button>())
            {
                resetSprite(options);
            }
        }
        // Highlight the button the user selects by pressing that button. 
        checkAnswer.selectedButton = GetComponent<Button>();
        checkAnswer.selectedButton.image.sprite = Resources.Load<Sprite>("SelectedFinal");
        checkAnswer.userAnswer = GetComponentInChildren<TMP_Text>().text;
        submitButton.SetActive(true);
    }
    
    // reset sprites when user decides on choosing another option 
    public void resetSprite(Button button)
    {
        button.GetComponent<Image>().sprite = Resources.Load<Sprite>("NormalButton");
    }
    
}
