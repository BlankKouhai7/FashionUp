using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TTUpdateAnswerChapter5 : MonoBehaviour
{
    public GameObject submitButton;
    public GameObject mcqSection;
    public GameObject TorFSection;

    public void updateUserAnswer()
    {
        if (mcqSection != null && mcqSection.activeSelf == true)
        {
            foreach (Button option in mcqSection.GetComponentsInChildren<Button>(true))
            {
                if (option.gameObject.activeSelf) resetSprite(option);
            }
        }

        if (TorFSection != null && TorFSection.activeSelf == true)
        {
            foreach (Button option in TorFSection.GetComponentsInChildren<Button>(true))
            {
                if (option.gameObject.activeSelf) resetSprite(option);
            }
        }

        TTcheckAnswerChapter5.selectedButton = GetComponent<Button>();
        TTcheckAnswerChapter5.selectedButton.image.sprite = Resources.Load<Sprite>("selectedButton");
        TTcheckAnswerChapter5.userAnswer = GetComponentInChildren<TMP_Text>().text;

        Debug.Log("Selected TT answer: " + TTcheckAnswerChapter5.userAnswer);

        if (submitButton != null) submitButton.SetActive(true);
    }

    public void resetSprite(Button button)
    {
        if (button != null)
        {
            button.image.sprite = Resources.Load<Sprite>("normal_Button");
        }
    }
}
