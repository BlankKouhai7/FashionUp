using UnityEngine;
using UnityEngine.UI;

public class ScrollResetOnEnable : MonoBehaviour
{
    public ScrollRect scrollRect;
    public float autoScrollSpeed = 0.05f;
    private bool isUserScrolling = false;

    void OnEnable()
    {
        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 1f;
        isUserScrolling = false;
    }

    void Update()
    {
        // Detect if user touched/clicked the screen - includes tap or drag
#if UNITY_EDITOR || UNITY_STANDALONE
        if (Input.GetMouseButtonDown(0))
        {
            isUserScrolling = true;
        }
#elif UNITY_IOS || UNITY_ANDROID
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            isUserScrolling = true;
        }
#endif

        // Still allow drag detection via velocity
        if (Mathf.Abs(scrollRect.velocity.y) > 0.01f)
        {
            isUserScrolling = true;
        }

        // Auto-scroll if not stopped and not at the bottom
        if (!isUserScrolling && scrollRect.verticalNormalizedPosition > 0f)
        {
            scrollRect.verticalNormalizedPosition -= autoScrollSpeed * Time.deltaTime;
        }
    }
}