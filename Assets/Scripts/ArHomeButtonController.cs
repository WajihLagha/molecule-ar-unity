using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Adapts the AR overlay safe area and wires the floating Home button
/// to SceneNavigationController.LoadHomeScene().
/// </summary>
public sealed class ArHomeButtonController : MonoBehaviour
{
    [SerializeField] private SceneNavigationController navigationController;
    [SerializeField] private Button homeButton;
    [SerializeField] private RectTransform safeAreaRoot;

    private Rect lastSafeArea = Rect.zero;
    private Vector2Int lastScreenSize = Vector2Int.zero;

    private void Awake()
    {
        if (navigationController == null)
        {
            navigationController = GetComponent<SceneNavigationController>();
        }

        if (homeButton != null && navigationController != null)
        {
            homeButton.onClick.AddListener(navigationController.LoadHomeScene);
        }

        ApplySafeArea();
    }

    private void OnDestroy()
    {
        if (homeButton != null && navigationController != null)
        {
            homeButton.onClick.RemoveListener(navigationController.LoadHomeScene);
        }
    }

    private void Update()
    {
        if (safeAreaRoot != null &&
            (Screen.safeArea != lastSafeArea ||
             Screen.width != lastScreenSize.x ||
             Screen.height != lastScreenSize.y))
        {
            ApplySafeArea();
        }
    }

    private void ApplySafeArea()
    {
        if (safeAreaRoot == null || Screen.width <= 0 || Screen.height <= 0)
        {
            return;
        }

        Rect safeArea = Screen.safeArea;
        lastSafeArea = safeArea;
        lastScreenSize = new Vector2Int(Screen.width, Screen.height);

        Vector2 anchorMin = safeArea.position;
        Vector2 anchorMax = safeArea.position + safeArea.size;
        anchorMin.x /= Screen.width;
        anchorMin.y /= Screen.height;
        anchorMax.x /= Screen.width;
        anchorMax.y /= Screen.height;

        safeAreaRoot.anchorMin = anchorMin;
        safeAreaRoot.anchorMax = anchorMax;
        safeAreaRoot.offsetMin = Vector2.zero;
        safeAreaRoot.offsetMax = Vector2.zero;
    }
}
