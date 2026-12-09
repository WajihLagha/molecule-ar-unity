using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Controls the HomeScene mobile UI: safe-area adaptation, button bindings,
/// and initial empty-state learning progress presentation.
/// </summary>
public sealed class HomeSceneController : MonoBehaviour
{
    [Header("Navigation")]
    [SerializeField] private SceneNavigationController navigationController;
    [SerializeField] private Button startArScannerButton;
    [SerializeField] private Button navScannerButton;
    [SerializeField] private Button moleculeLibraryCardButton;
    [SerializeField] private Button navLibraryButton;
    [SerializeField] private Button chemistryQuizCardButton;
    [SerializeField] private Button navQuizButton;

    [Header("Safe Area")]
    [SerializeField] private RectTransform safeAreaRoot;
    [SerializeField] private RectTransform scrollContentRect;

    [Header("Learning Progress")]
    [SerializeField] private TMP_Text quizzesCompletedValueText;
    [SerializeField] private TMP_Text bestScoreValueText;
    [SerializeField] private TMP_Text overallProgressValueText;
    [SerializeField] private Image overallProgressFillBar;

    private Rect lastSafeArea = Rect.zero;
    private Vector2Int lastScreenSize = Vector2Int.zero;

    private void Awake()
    {
        if (navigationController == null)
        {
            navigationController = GetComponent<SceneNavigationController>();
        }

        BindButtons();
        SetLearningProgress(0, "--", 0f);
        ApplySafeArea();
    }

    private void OnDestroy()
    {
        UnbindButtons();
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

    /// <summary>
    /// Updates the learning progress card values. Ready for future persistent storage integration.
    /// </summary>
    public void SetLearningProgress(int quizzesCompleted, string bestScoreText, float overallProgress01)
    {
        float clampedProgress = Mathf.Clamp01(overallProgress01);

        if (quizzesCompletedValueText != null)
        {
            quizzesCompletedValueText.text = quizzesCompleted.ToString();
        }

        if (bestScoreValueText != null)
        {
            bestScoreValueText.text = string.IsNullOrEmpty(bestScoreText) ? "--" : bestScoreText;
        }

        if (overallProgressValueText != null)
        {
            overallProgressValueText.text = $"{Mathf.RoundToInt(clampedProgress * 100f)}%";
        }

        if (overallProgressFillBar != null)
        {
            overallProgressFillBar.fillAmount = clampedProgress;
        }
    }

    private void BindButtons()
    {
        if (navigationController == null)
        {
            return;
        }

        if (startArScannerButton != null)
        {
            startArScannerButton.onClick.AddListener(navigationController.LoadARScanner);
        }

        if (navScannerButton != null)
        {
            navScannerButton.onClick.AddListener(navigationController.LoadARScanner);
        }

        if (moleculeLibraryCardButton != null)
        {
            moleculeLibraryCardButton.onClick.AddListener(navigationController.LoadLibraryScene);
        }

        if (navLibraryButton != null)
        {
            navLibraryButton.onClick.AddListener(navigationController.LoadLibraryScene);
        }

        if (chemistryQuizCardButton != null)
        {
            chemistryQuizCardButton.onClick.AddListener(navigationController.LoadQuizScene);
        }

        if (navQuizButton != null)
        {
            navQuizButton.onClick.AddListener(navigationController.LoadQuizScene);
        }
    }

    private void UnbindButtons()
    {
        if (navigationController == null)
        {
            return;
        }

        if (startArScannerButton != null)
        {
            startArScannerButton.onClick.RemoveListener(navigationController.LoadARScanner);
        }

        if (navScannerButton != null)
        {
            navScannerButton.onClick.RemoveListener(navigationController.LoadARScanner);
        }

        if (moleculeLibraryCardButton != null)
        {
            moleculeLibraryCardButton.onClick.RemoveListener(navigationController.LoadLibraryScene);
        }

        if (navLibraryButton != null)
        {
            navLibraryButton.onClick.RemoveListener(navigationController.LoadLibraryScene);
        }

        if (chemistryQuizCardButton != null)
        {
            chemistryQuizCardButton.onClick.RemoveListener(navigationController.LoadQuizScene);
        }

        if (navQuizButton != null)
        {
            navQuizButton.onClick.RemoveListener(navigationController.LoadQuizScene);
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

        if (scrollContentRect != null)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(scrollContentRect);
        }
    }
}
