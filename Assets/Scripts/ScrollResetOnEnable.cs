using UnityEngine;
using UnityEngine.UI;

public class ScrollResetOnEnableFix : MonoBehaviour
{
    public ScrollRect targetScrollRect;
    public float autoScrollSpeed = 0.05f;
    private bool isUserScrolling = false;

    void Awake()
    {
        if (targetScrollRect == null)
        {
            targetScrollRect = GetComponent<ScrollRect>();
        }
    }

    void OnEnable()
    {
        Debug.Log("Script enabled!");

        if (targetScrollRect == null)
        {
            Debug.LogError("ScrollRect is not assigned or found on this GameObject!");
            return;
        }

        Canvas.ForceUpdateCanvases();
        targetScrollRect.verticalNormalizedPosition = 1f;
        Debug.Log("Scroll position reset to: " + targetScrollRect.verticalNormalizedPosition);
    }

    void Update()
    {
        if (targetScrollRect == null)
            return;

#if UNITY_EDITOR || UNITY_STANDALONE
        if (Input.GetMouseButtonDown(0))
        {
            isUserScrolling = true;
            Debug.Log("User started scrolling");
        }

        if (Input.GetMouseButtonUp(0))
        {
            isUserScrolling = false;
            Debug.Log("User stopped scrolling");
        }
#endif

        if (Mathf.Abs(targetScrollRect.velocity.y) > 0.01f)
        {
            isUserScrolling = true;
        }

        if (!isUserScrolling && targetScrollRect.verticalNormalizedPosition > 0f)
        {
            targetScrollRect.verticalNormalizedPosition -= autoScrollSpeed * Time.deltaTime;
            Debug.Log("Auto-scrolling... Position: " + targetScrollRect.verticalNormalizedPosition);
        }
    }
}