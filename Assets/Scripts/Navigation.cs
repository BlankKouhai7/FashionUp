using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class Navigation : MonoBehaviour
{

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {   
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void gotoModePage(Button button)
    {
        Debug.Log(button.GetComponentInChildren<TextMeshProUGUI>().text);
        if(button.GetComponentInChildren<TextMeshProUGUI>().text == "1. Textile Fibres - The Building Blocks")
        {
            SceneManager.LoadScene("chapter1ModePage");
        }
        if(button.GetComponentInChildren<TextMeshProUGUI>().text == "2. Yarns: How Fibres become usable")
        {
            SceneManager.LoadScene("chapter2ModePage");
        }
        if(button.GetComponentInChildren<TextMeshProUGUI>().text == "3. Fabrics: How Yarns Form Surfaces ")
        {
            SceneManager.LoadScene("chapter3ModePage");
        }
        if(button.GetComponentInChildren<TextMeshProUGUI>().text == "4. Dyeing and Colouring: Adding Colour ")
        {
            SceneManager.LoadScene("chapter4ModePage");
        }
        if(button.GetComponentInChildren<TextMeshProUGUI>().text == "5. Finishes and Functional Textiles")
        {
            SceneManager.LoadScene("chapter5ModePage");
        }
        if(button.GetComponentInChildren<TextMeshProUGUI>().text == "6. Selecting Textiles for End Use")
        {
            SceneManager.LoadScene("chapter6ModePage");
        }
        //SceneManager.LoadScene("ModePage");
    }

    public void gotoAboutUsPage()
    {
        SceneManager.LoadScene("AboutUsPage");
    }

    public void gotoSettingsPage()
    {
        SceneManager.LoadScene("settingsPage");
    }

    public void gotoHomePage()
    {
        SceneManager.LoadScene("HomePage");
    }
    public void GoToWhatAreTextiles()
    {
        SceneManager.LoadScene("WhatAreTextiles");
    }
    public void GoToFibresToFabrics()
    {
        SceneManager.LoadScene("FibresToFabrics");
    }
    public void GoToUnderstandingMaterials()
    {
        SceneManager.LoadScene("UnderstandingMaterials");
    }
      public void GoToWhyTextiles()
    {
        SceneManager.LoadScene("WhyTextiles");
    }

    public void GoToBackgroundInformationSelection()
    {
        SceneManager.LoadScene("BgInfoPage"); // main bg page name
    }

}
