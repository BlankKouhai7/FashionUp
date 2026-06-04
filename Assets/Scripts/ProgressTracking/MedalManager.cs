using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MedalManager : MonoBehaviour
{
    [Header("Rotating Medals")]
    public List<Image> rotatingMedals = new List<Image>();
    private List<Transform> medalTransforms = new List<Transform>();

    [Header("Medal Sprites")]
    public Sprite diamondMedalSprite;
    public Sprite goldMedalSprite;
    public Sprite silverMedalSprite;
    public Sprite bronzeMedalSprite;
    public Sprite rustyMedalSprite;

    [Range(0.0f, 1.0f)]
    public float rotationSpeed = 0.5f;

    // Made public so PlayMode tests can call it
    public void Start()
    {
        foreach (var medal in rotatingMedals)
            if (medal != null)
                medalTransforms.Add(medal.rectTransform);
    }

    // Made public so PlayMode tests can call it
    public void Update()
    {
        foreach (var t in medalTransforms)
            t.Rotate(new Vector3(0f, 0f, -rotationSpeed));
    }

    public void SetMedalByLevel(Image targetImage, string levelKey)
    {
        if (targetImage == null) return;

        if (!PlayerPrefs.HasKey(levelKey))
        {
            targetImage.sprite = null;
            targetImage.color  = new Color(1,1,1,0);
            return;
        }

        int score = PlayerPrefs.GetInt(levelKey, 0);
        SetMedalImage(targetImage, score);
    }

    public void SetMedalByTime(Image targetImage, string levelKey)
    {
        if (targetImage == null) return;

        if (!PlayerPrefs.HasKey(levelKey))
        {
            targetImage.sprite = null;
            targetImage.color  = new Color(1,1,1,0);
            return;
        }

        float timeInSeconds = PlayerPrefs.GetFloat(levelKey, 0f);
        SetMedalImageByTime(targetImage, timeInSeconds);
    }

    public void SetMedalImage(Image targetImage, int score)
    {
        if (targetImage == null) return;
        if (score < 0 || score > 10)
        {
            targetImage.sprite = null;
            targetImage.color  = new Color(1,1,1,0);
            return;
        }

        if      (score == 10) targetImage.sprite = diamondMedalSprite;
        else if (score >=  9) targetImage.sprite = goldMedalSprite;
        else if (score >=  7) targetImage.sprite = silverMedalSprite;
        else if (score >=  5) targetImage.sprite = bronzeMedalSprite;
        else                  targetImage.sprite = rustyMedalSprite;

        targetImage.color = Color.white;
    }

    public void SetMedalImageByTime(Image medalImage, float timeInSeconds)
    {
        if (medalImage == null) return;
        if (timeInSeconds < 0f)
        {
            medalImage.sprite = null;
            medalImage.color  = new Color(1,1,1,0);
            return;
        }

        if      (timeInSeconds <= 15f) medalImage.sprite = diamondMedalSprite;
        else if (timeInSeconds <= 20f) medalImage.sprite = goldMedalSprite;
        else if (timeInSeconds <= 25f) medalImage.sprite = silverMedalSprite;
        else if (timeInSeconds <= 30f) medalImage.sprite = bronzeMedalSprite;
        else                          medalImage.sprite = rustyMedalSprite;

        medalImage.color = Color.white;
    }

    public void SetMedalImageByTime_Level3(Image medalImage, float timeInSeconds)
    {
        if (medalImage == null) return;

        if      (timeInSeconds <= 80f) medalImage.sprite = diamondMedalSprite;
        else if (timeInSeconds <= 90f) medalImage.sprite = goldMedalSprite;
        else if (timeInSeconds <= 100f) medalImage.sprite = silverMedalSprite;
        else if (timeInSeconds <= 110f) medalImage.sprite = bronzeMedalSprite;
        else                           medalImage.sprite = rustyMedalSprite;

        medalImage.color = Color.white;
    }
}
