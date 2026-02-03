using UnityEngine;
using UnityEngine.InputSystem;

// Updated SwipeManager to use the new Input System
public class SwipeManager : MonoBehaviour
{
    public static bool tap, swipeLeft, swipeRight, swipeUp, swipeDown;

    private Vector2 startTouch;
    private bool isDragging;

    void Update()
    {
        tap = swipeLeft = swipeRight = swipeUp = swipeDown = false;

        if (Pointer.current == null)
            return;

        // Touch / mouse down
        if (Pointer.current.press.wasPressedThisFrame)
        {
            tap = true;
            isDragging = true;
            startTouch = Pointer.current.position.ReadValue();
        }

        // Touch / mouse up
        if (Pointer.current.press.wasReleasedThisFrame)
        {
            isDragging = false;
        }

        if (!isDragging)
            return;

        Vector2 currentPos = Pointer.current.position.ReadValue();
        Vector2 swipeDelta = currentPos - startTouch;

        if (swipeDelta.magnitude > 100)
        {
            float x = swipeDelta.x;
            float y = swipeDelta.y;

            if (Mathf.Abs(x) > Mathf.Abs(y))
            {
                if (x < 0) swipeLeft = true;
                else swipeRight = true;
            }
            else
            {
                if (y < 0) swipeDown = true;
                else swipeUp = true;
            }

            isDragging = false;
        }
    }
}
