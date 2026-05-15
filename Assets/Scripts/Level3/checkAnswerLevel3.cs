using TMPro;
using UnityEngine;

public class checkAnswerLevel3 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    //public static int userAnswer;
    public TextMeshProUGUI userAnswer;
    public TextMeshProUGUI result;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public bool checkMatch(int userAns, int realAns)
    {
        if(userAns == realAns){return true;}
        else{return false;}
    }
}
