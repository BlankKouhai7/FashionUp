using UnityEngine;
using UnityEngine.UI;

public class SettingsToggleHandler : MonoBehaviour
{
    public Toggle bgMusicToggle;

    public Image toggleImage;

    public Sprite offSprite;
    public Sprite onSprite;

    private AudioSource backgroundMusic;

    void Start()
{
    if (AudioManager.instance != null)
    {
        backgroundMusic = AudioManager.instance.GetAudioSource();
    }

    bgMusicToggle.onValueChanged.AddListener(OnToggleChanged);

    // Sync toggle with current music state
    if (backgroundMusic != null)
    {
        bgMusicToggle.isOn = backgroundMusic.isPlaying;
        UpdateToggleVisual(backgroundMusic.isPlaying);
    }
}

    private void OnToggleChanged(bool isOn)
    {
        if (backgroundMusic == null)
        {
            Debug.Log("AudioManager not found");
            return;
        }

        if (isOn)
        {
            if (!backgroundMusic.isPlaying)
            {
                backgroundMusic.Play();
            }
        }
        else
        {
            backgroundMusic.Stop();
        }

        UpdateToggleVisual(isOn);
    }

    void UpdateToggleVisual(bool isOn)
    {
        if (toggleImage != null)
        {
            toggleImage.sprite = isOn ? onSprite : offSprite;
        }
    }
}