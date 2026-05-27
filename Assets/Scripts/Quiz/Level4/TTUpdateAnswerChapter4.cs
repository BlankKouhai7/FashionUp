using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TTUpdateAnswerChapter4 : MonoBehaviour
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

        TTcheckAnswerChapter4.selectedButton = GetComponent<Button>();
        TTcheckAnswerChapter4.selectedButton.image.sprite = Resources.Load<Sprite>("selectedButton");
        TTcheckAnswerChapter4.userAnswer = GetComponentInChildren<TMP_Text>().text;

        Debug.Log("Selected TT answer: " + TTcheckAnswerChapter4.userAnswer);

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
