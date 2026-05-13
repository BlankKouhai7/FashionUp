using UnityEngine;
using UnityEngine.SceneManagement;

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

    public void gotoModeLevel1Scene()
    {
        SceneManager.LoadScene("chapter1ModePage");
    }

    public void gotoModeLevel2Scene()
    {
        SceneManager.LoadScene("chapter2ModePage");
    }

    public void gotoModeLevel3Scene()
    {
        SceneManager.LoadScene("chapter3ModePage");
    }

    public void gotoAboutUsPage()
    {
        SceneManager.LoadScene("InfoPage");
    }

    public void gotoHomePage()
    {
        SceneManager.LoadScene("HomePage");
    }

    public void gotoSettingsPage()
    {
        SceneManager.LoadScene("settingsPage");
    }

    public void gotoBgInfoPage()
    {
        SceneManager.LoadScene("BgInfoPage");
    }

    public void gotoScoreboard()
    {
        SceneManager.LoadScene("Scoreboard");
    }
}
