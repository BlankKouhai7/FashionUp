using UnityEngine;
using UnityEngine.SceneManagement;

public class Navigation : MonoBehaviour
{

    private string chapters;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void gotoModeScene()
    {
        SceneManager.LoadScene("ModePage");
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
