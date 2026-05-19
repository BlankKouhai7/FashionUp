using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;

public class ScrollResetOnEnable : MonoBehaviour
{
    public ScrollRect scrollRect;
    public float autoScrollSpeed = 0.05f;
    private bool isUserScrolling = false;

    InputAction pressAction;

    private void Start()
    {
        scrollRect.verticalNormalizedPosition = 1f;
        isUserScrolling = false;

#if ENABLE_INPUT_SYSTEM
        EnhancedTouchSupport.Enable();
        // Find reference to "UI/Click" action (which includes LMB down and pressing on touchscreen actions)
        pressAction = InputSystem.actions.FindAction("UI/Click");
        pressAction.Enable();
#endif

    }

    void Update()
    {

#if ENABLE_LEGACY_INPUT_MANAGER

        // Detect if user touched/clicked the screen - includes tap or drag
#if UNITY_EDITOR || UNITY_STANDALONE
        if (Input.GetMouseButtonDown(0))
        {
            isUserScrolling = true;
        }
#elif UNITY_IOS || UNITY_ANDROID
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == UnityEngine.TouchPhase.Began)
        {
            isUserScrolling = true;
        }
#endif

#endif

#if ENABLE_INPUT_SYSTEM
        // Detect if user touched/clicked the screen - includes tap or drag
#if UNITY_EDITOR || UNITY_STANDALONE
        if (Mouse.current.leftButton.isPressed || Mouse.current.leftButton.wasPressedThisFrame)
        {
            isUserScrolling = true;
        }
#elif UNITY_IOS || UNITY_ANDROID
        if (UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches.Count > 0 && UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches[0].phase == UnityEngine.InputSystem.TouchPhase.Began)
        {
            isUserScrolling = true;
        }
#endif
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