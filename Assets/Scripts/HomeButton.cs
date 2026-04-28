using UnityEngine;
using UnityEngine.SceneManagement;

public class HomeButton : MonoBehaviour
{
    public void ReturnHome()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
