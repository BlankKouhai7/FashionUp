using UnityEngine;

public class showInstructionsPanel : MonoBehaviour
{
     public GameObject helpPanel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        helpPanel.SetActive(false);
    }

    void FixedUpdate()
    {
        // hides the panel when the user taps any parts of the screen AND the info panel is active
        if(helpPanel.activeSelf == true && detectInput())
        {
            hidePanel();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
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
}
