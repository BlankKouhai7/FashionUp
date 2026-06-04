using System;
using UnityEngine;
using UnityEngine.UI;

public class ResultManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public static string addFeedbackStandardQuiz(int score)
    {
        string feedbackSummary = score switch
        {
            
            10 => "Perfect! You have earned the Platinum Grad Hat. \nYour knowledge is polished and ready to lead.", 
            >= 9 => "Well done! You have earned the Gold T-shirt. \nYour textile knowledge is shining.", 
            >= 7 => "Great work! You have earned the Silver Cap. \nYour textile thinking is taking shape with style.", 
            >= 5 => "Nice try! You have earned the Bronze Bag. \nYou have a strong foundation in textile knowledge.",
            _ => "Good effort! You have earned the Yarn icon. \nKeep spinning your textile knowledge."
        };
        return feedbackSummary;
    }

    public static string addFeedbackTimeTrial(float time)
    {
         if (time <= 15f) return "Blazing fast! The Platinum Grad Hat is yours. \nSharp, confident and textile-smart.";
        else if (time <= 20f) return "Great job! You have earned the Gold T-shirt. \nA fast and well-structured performance.";
        else if (time <= 25f) return "Solid speed! You have earned the Silver Cap. \nYour textile skills are coming together.";
        else if (time <= 30f) return "Just in time! You have earned the Bronze Bag. \nA steady step forward in Fashion Up.";
        else return "You stayed with it! The Yarn icon is yours. \nEvery thread of knowledge counts.";
    }

    public static Sprite getMedalStandardQuiz(int score)
    {
        Sprite medal = Resources.Load<Sprite>("Medals/Rust");
        if(score == 10)
        {
            medal = Resources.Load<Sprite>("Medals/Diamond");
        }
        else if(score >= 9)
        {
            medal = Resources.Load<Sprite>("Medals/Gold");
        }
        else if(score >= 7)
        {
            medal = Resources.Load<Sprite>("Medals/Silver");
        }
        else if(score >= 5)
        {
            medal = Resources.Load<Sprite>("Medals/Bronze");
        }
        return medal;
    }

    public static Sprite getMedalTimeTrial(float time)
    {
        Sprite medal = Resources.Load<Sprite>("Medals/Rust");

           if(time <= 15f)
        {
           medal = Resources.Load<Sprite>("Medals/Diamond");  
           //feedback.text = 
        }
        else if(time <= 20f)
        {
            medal = Resources.Load<Sprite>("Medals/Gold");
        }
        else if(time <= 25f)
        {
            medal = Resources.Load<Sprite>("Medals/Silver");
        }
        else if(timerTT.currentTime <= 30f)
        {
            medal = Resources.Load<Sprite>("Medals/Bronze");
        }
       return medal;
    }
}
