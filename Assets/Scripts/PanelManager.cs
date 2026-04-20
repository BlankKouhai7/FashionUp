using UnityEngine;
using UnityEngine.SceneManagement;

public class PanelManager : MonoBehaviour
{
    // Call this to show a specific panel
    public void ShowPanel(GameObject panelToShow)
    {
        if (panelToShow != null)
        {
            panelToShow.SetActive(true);
        }
    }

    // Call this to hide a specific panel
    public void HidePanel(GameObject panelToHide)
    {
        if (panelToHide == null)
        {
            return;
        }
        panelToHide.SetActive(false);
    }
}
