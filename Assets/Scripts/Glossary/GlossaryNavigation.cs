using UnityEngine;
using UnityEngine.SceneManagement;

public class PageNavigation : MonoBehaviour
{
    public void OpenWhatAreTextiles()
    {
        SceneManager.LoadScene("WhatAreTextiles");
    }

    public void OpenWhyTextiles()
    {
        SceneManager.LoadScene("WhyTextiles");
    }
}