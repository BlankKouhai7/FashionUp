using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using NUnit.Framework.Constraints;
using System.Linq.Expressions;


public class updateAnswerChapter4 : MonoBehaviour
{

    
    public GameObject submitButton;
    public GameObject mcqSection;
    public GameObject TorFSection;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
    }
    // selecting the user's choice
    public void updateUserAnswer()
    {
        // change sprite 
        if(mcqSection.activeSelf == true)
        {
            foreach(Button options in mcqSection.GetComponentsInChildren<Button>())
            {
                resetSprite(options);
            }
        }
        else if(TorFSection.activeSelf == true)
        {
              foreach(Button options in TorFSection.GetComponentsInChildren<Button>())
            {
                resetSprite(options);
            }
        }
        checkAnswerChapter4.selectedButton = GetComponent<Button>();
        checkAnswerChapter4.selectedButton.image.sprite = Resources.Load<Sprite>("selectedButton");
        checkAnswerChapter4.userAnswer = GetComponentInChildren<TMP_Text>().text;
        Debug.Log(checkAnswerChapter4.userAnswer);
        Debug.Log(checkAnswerChapter4.selectedButton);
        submitButton.SetActive(true);
    }
    
    // reset sprites when user decides on choosing another option 
    public void resetSprite(Button button)
    {
        button.GetComponent<Image>().sprite = Resources.Load<Sprite>("normal_Button");
    }
    
}
