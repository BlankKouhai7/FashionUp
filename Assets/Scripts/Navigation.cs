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
        SceneManager.LoadScene("level1ModePage");
    }

    public void gotoModeLevel2Scene()
    {
        SceneManager.LoadScene("level2ModePage");
    }

    public void gotoModeLevel3Scene()
    {
        SceneManager.LoadScene("level3ModePage");
    }

    public void gotoAboutUsPage()
    {
        SceneManager.LoadScene("AboutUsPage");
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

    public void gotoModeLevel4Scene()
    {
        SceneManager.LoadScene("level4ModePage");
    }

    public void gotoModeLevel5Scene()
    {
        SceneManager.LoadScene("level5ModePage");
    }
     public void gotoModeLevel6Scene()
    {
        SceneManager.LoadScene("level6ModePage");
    }

    public void gotoInfoLevel1Scene()
    {
        SceneManager.LoadScene("Level1Info");
    }

     public void gotoInfoLevel2Scene()
    {
        SceneManager.LoadScene("Level2Info");
    }

    public void gotoInfoLevel3Scene()
    {
        SceneManager.LoadScene("Level3Info");
    }

     public void gotoInfoLevel4Scene()
    {
        SceneManager.LoadScene("Level4Info");
    }

     public void gotoInfoLevel5Scene()
    {
        SceneManager.LoadScene("Level5Info");
    }

     public void gotoInfoLevel6Scene()
    {
        SceneManager.LoadScene("Level6Info");
    }

    public void gotoLevel1Quiz()
    {
        SceneManager.LoadScene("level1Quiz");
    }

    public void gotoLevel2Quiz()
    {
        SceneManager.LoadScene("level2Quiz");
    }

    public void gotoLevel3Quiz()
    {
        SceneManager.LoadScene("level3Quiz");
    }

    public void gotoLevel4Quiz()
    {
        SceneManager.LoadScene("level4Quiz");
    }

    public void gotoLevel5Quiz()
    {
        SceneManager.LoadScene("level5Quiz");
    }

    public void gotoLevel6Quiz()
    {
        SceneManager.LoadScene("level6Quiz");
    }

    public void gotoLevel1TT()
    {
        SceneManager.LoadScene("TTLevel1");
    }

    public void gotoLevel2TT()
    {
        SceneManager.LoadScene("TTLevel2");
    }

    public void gotoLevel3TT()
    {
        SceneManager.LoadScene("TTLevel3");
    }

    public void gotoLevel4TT()
    {
        SceneManager.LoadScene("TTLevel4");
    }

    // public void gotoLevel5TT()
    // {
    //     SceneManager.LoadScene("TTLevel5");
    // }

    public void gotoLevel6TT()
    {
        SceneManager.LoadScene("TTLevel6");
    }
}
