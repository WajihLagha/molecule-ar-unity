using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

/// <summary>
/// Rotates and zooms one molecule model from mouse or touch input.
/// The component lives on an Image Target, but only moleculeRoot is transformed.
/// </summary>
public sealed class MoleculeRotationController : MonoBehaviour
{
    [SerializeField] private Transform moleculeRoot;
    [SerializeField] private float rotationSensitivity = 0.35f;
    [SerializeField] private float smoothness = 12f;

    [Header("Zoom")]
    [SerializeField] private float mouseZoomSensitivity = 0.001f;
    [SerializeField] private float pinchZoomSensitivity = 0.005f;
    [SerializeField] private float minScaleMultiplier = 0.5f;
    [SerializeField] private float maxScaleMultiplier = 2.5f;
    [SerializeField] private float zoomSmoothness = 12f;

    private Quaternion initialLocalRotation = Quaternion.identity;
    private Quaternion targetLocalRotation;
    private Vector3 initialLocalScale = Vector3.one;
    private float currentScaleMultiplier = 1f;
    private float targetScaleMultiplier = 1f;
    private Vector2 lastPointerPosition;
    private bool mouseDragging;
    private int activeFingerId = -1;
    private bool wasPinching;
    private float lastPinchDistance;

    private void Awake()
    {
        if (moleculeRoot == null && transform.childCount > 0)
        {
            moleculeRoot = transform.GetChild(0);
        }

        if (moleculeRoot != null)
        {
            initialLocalRotation = moleculeRoot.localRotation;
            targetLocalRotation = moleculeRoot.localRotation;
            initialLocalScale = moleculeRoot.localScale;
        }
    }

    /// <summary>
    /// Smoothly restores the molecule's initial local rotation and local scale.
    /// </summary>
    public void ResetInteraction()
    {
        if (moleculeRoot == null)
        {
            return;
        }

        mouseDragging = false;
        activeFingerId = -1;
        wasPinching = false;
        targetLocalRotation = initialLocalRotation;
        targetScaleMultiplier = 1f;
    }

    private void Update()
    {
        if (moleculeRoot == null)
        {
            return;
        }

        HandleMouseInput();
        HandleTouchInput();

        float interpolation = 1f - Mathf.Exp(-Mathf.Max(0f, smoothness) * Time.deltaTime);
        moleculeRoot.localRotation = Quaternion.Slerp(
            moleculeRoot.localRotation,
            targetLocalRotation,
            interpolation);

        if (!Mathf.Approximately(currentScaleMultiplier, targetScaleMultiplier))
        {
            float zoomInterpolation = 1f - Mathf.Exp(-Mathf.Max(0f, zoomSmoothness) * Time.deltaTime);
            currentScaleMultiplier = Mathf.Lerp(currentScaleMultiplier, targetScaleMultiplier, zoomInterpolation);
            if (Mathf.Abs(currentScaleMultiplier - targetScaleMultiplier) < 0.0001f)
            {
                currentScaleMultiplier = targetScaleMultiplier;
            }

            moleculeRoot.localScale = initialLocalScale * currentScaleMultiplier;
        }
    }

    private void HandleMouseInput()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null || activeFingerId >= 0 || wasPinching)
        {
            return;
        }

        float scrollY = mouse.scroll.ReadValue().y;
        if (Mathf.Abs(scrollY) > 0.001f && !IsPointerOverUI(-1))
        {
            ApplyZoom(scrollY * mouseZoomSensitivity);
        }

        if (mouse.leftButton.wasPressedThisFrame)
        {
            if (IsPointerOverUI(-1))
            {
                mouseDragging = false;
                return;
            }

            mouseDragging = true;
            lastPointerPosition = mouse.position.ReadValue();
        }

        if (mouse.leftButton.wasReleasedThisFrame)
        {
            mouseDragging = false;
        }

        if (!mouseDragging || !mouse.leftButton.isPressed)
        {
            return;
        }

        Vector2 currentPosition = mouse.position.ReadValue();
        ApplyDrag(currentPosition - lastPointerPosition);
        lastPointerPosition = currentPosition;
    }

    private void HandleTouchInput()
    {
        Touchscreen touchscreen = Touchscreen.current;
        if (touchscreen == null)
        {
            return;
        }

        var touches = touchscreen.touches;
        int activeCount = 0;
        int firstId = -1;
        Vector2 firstPos = Vector2.zero;
        int secondId = -1;
        Vector2 secondPos = Vector2.zero;

        for (int i = 0; i < touches.Count; i++)
        {
            TouchControl touch = touches[i];
            UnityEngine.InputSystem.TouchPhase phase = touch.phase.ReadValue();
            if (phase != UnityEngine.InputSystem.TouchPhase.Began &&
                phase != UnityEngine.InputSystem.TouchPhase.Moved &&
                phase != UnityEngine.InputSystem.TouchPhase.Stationary)
            {
                continue;
            }

            if (activeCount == 0)
            {
                firstId = touch.touchId.ReadValue();
                firstPos = touch.position.ReadValue();
            }
            else if (activeCount == 1)
            {
                secondId = touch.touchId.ReadValue();
                secondPos = touch.position.ReadValue();
            }

            activeCount++;
        }

        if (activeCount >= 2)
        {
            activeFingerId = -1;
            mouseDragging = false;

            float currentDistance = Vector2.Distance(firstPos, secondPos);
            if (!wasPinching)
            {
                if (IsPointerOverUI(firstId) || IsPointerOverUI(secondId))
                {
                    return;
                }

                wasPinching = true;
                lastPinchDistance = currentDistance;
                return;
            }

            ApplyZoom((currentDistance - lastPinchDistance) * pinchZoomSensitivity);
            lastPinchDistance = currentDistance;
            return;
        }

        if (wasPinching)
        {
            wasPinching = false;
            if (activeCount == 1 && !IsPointerOverUI(firstId))
            {
                activeFingerId = firstId;
                lastPointerPosition = firstPos;
            }
            return;
        }

        for (int i = 0; i < touches.Count; i++)
        {
            TouchControl touch = touches[i];
            int fingerId = touch.touchId.ReadValue();
            UnityEngine.InputSystem.TouchPhase phase = touch.phase.ReadValue();

            if (phase == UnityEngine.InputSystem.TouchPhase.Began && activeFingerId < 0)
            {
                if (IsPointerOverUI(fingerId))
                {
                    continue;
                }

                activeFingerId = fingerId;
                lastPointerPosition = touch.position.ReadValue();
                continue;
            }

            if (fingerId != activeFingerId)
            {
                continue;
            }

            if (phase == UnityEngine.InputSystem.TouchPhase.Moved)
            {
                Vector2 currentPosition = touch.position.ReadValue();
                ApplyDrag(currentPosition - lastPointerPosition);
                lastPointerPosition = currentPosition;
            }
            else if (phase == UnityEngine.InputSystem.TouchPhase.Ended || phase == UnityEngine.InputSystem.TouchPhase.Canceled)
            {
                activeFingerId = -1;
            }
        }
    }

    private void ApplyZoom(float zoomDelta)
    {
        float minMult = Mathf.Max(0.01f, minScaleMultiplier);
        float maxMult = Mathf.Max(minMult, maxScaleMultiplier);
        targetScaleMultiplier = Mathf.Clamp(targetScaleMultiplier + zoomDelta, minMult, maxMult);
    }

    private void ApplyDrag(Vector2 dragDelta)
    {
        float yaw = dragDelta.x * rotationSensitivity;
        float pitch = -dragDelta.y * rotationSensitivity;

        targetLocalRotation = Quaternion.AngleAxis(yaw, Vector3.up) * targetLocalRotation;
        targetLocalRotation = targetLocalRotation * Quaternion.AngleAxis(pitch, Vector3.right);
    }

    private static bool IsPointerOverUI(int pointerId)
    {
        EventSystem eventSystem = EventSystem.current;
        if (eventSystem == null)
        {
            return false;
        }

        return pointerId < 0
            ? eventSystem.IsPointerOverGameObject()
            : eventSystem.IsPointerOverGameObject(pointerId);
    }
}
