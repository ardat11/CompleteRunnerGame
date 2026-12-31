using UnityEngine;

public class DynamicJoystick : MonoBehaviour
{
    [SerializeField] private GameObject joystickPrefab;
    [SerializeField] private GameObject joystickbg;
    [SerializeField] private RectTransform canvas;
    [SerializeField, Min(1)] private float joysize = 100;

    private Transform handle;
    private Transform background;
    private Vector2 origin;
    private bool dragging;
    private int fingerId;

    public float ReadHorizontal()
    {
        if (!TryPointer(out Vector2 screen) ||
            !RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas, screen, null, out var point))
        {
            ResetInput();
            return 0;
        }

        if (!dragging)
        {
            if (handle == null)
            {
                background = Instantiate(joystickbg, canvas, false).transform;
                handle = Instantiate(joystickPrefab, canvas, false).transform;
            }
            origin = point;
            background.localPosition = origin;
            background.gameObject.SetActive(true);
            handle.gameObject.SetActive(true);
            dragging = true;
        }

        float radius = Mathf.Max(1, joysize);
        Vector2 offset = Vector2.ClampMagnitude(point - origin, radius);
        handle.localPosition = origin + offset;
        return offset.x / radius;
    }

    private bool TryPointer(out Vector2 position)
    {
        position = default;
        if (Input.touchCount == 0)
        {
            if (!Input.GetMouseButton(0) || (dragging && fingerId != -1)) return false;
            fingerId = -1;
            position = Input.mousePosition;
            return true;
        }

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            if (dragging && touch.fingerId != fingerId) continue;
            if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled) continue;
            fingerId = touch.fingerId;
            position = touch.position;
            return true;
        }
        return false;
    }

    public void ResetInput()
    {
        if (!dragging) return;
        dragging = false;
        handle.gameObject.SetActive(false);
        background.gameObject.SetActive(false);
    }
}
