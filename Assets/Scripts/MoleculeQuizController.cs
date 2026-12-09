using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Vuforia;
using UIImage = UnityEngine.UI.Image;

/// <summary>
/// Displays a target-relative World-Space AR quiz panel beside a molecule ImageTarget,
/// tracks Vuforia observer visibility, locks answers after selection, and preserves state
/// across tracking loss/re-detection until Try Again is clicked.
/// </summary>
public sealed class MoleculeQuizController : MonoBehaviour
{
    private const string CorrectFeedbackMessage = "Congratulations! You got it right. Great job!";
    private const string IncorrectFeedbackMessage = "Good try! Better luck next time. Keep learning!";

    [Header("Quiz Content")]
    [SerializeField] private MoleculeQuizData quizData = new();

    [Header("Tracking & Layout")]
    [SerializeField] private ObserverBehaviour targetObserver;
    [SerializeField] private Vector3 panelLocalPosition = new(-0.275f, 0.06f, 0.012f);
    [SerializeField] private float panelScale = 0.00058f;
    [SerializeField] private bool showPanelForTesting = false;

    private static readonly Color PanelBgColor = new(0.063f, 0.094f, 0.153f, 0.96f);       // #101827
    private static readonly Color TurquoiseColor = new(0.125f, 0.725f, 0.682f, 1f);     // #20B9AE
    private static readonly Color OptionNormalColor = new(0.106f, 0.161f, 0.231f, 1f);  // #1B293B
    private static readonly Color CorrectGreenColor = new(0.118f, 0.725f, 0.502f, 1f);  // #1EB980
    private static readonly Color IncorrectRedColor = new(0.847f, 0.267f, 0.314f, 1f);  // #D84450
    private static readonly Color FeedbackBgColor = new(0.086f, 0.133f, 0.212f, 0.98f);
    private static readonly Color SecondaryTextColor = new(0.667f, 0.714f, 0.773f, 1f); // #AAB6C5

    private GameObject canvasObject;
    private GameObject panelRoot;
    private GameObject feedbackPanel;
    private TMP_Text feedbackText;
    private readonly Button[] optionButtons = new Button[4];
    private readonly UIImage[] optionBackgrounds = new UIImage[4];
    private readonly Outline[] optionOutlines = new Outline[4];

    private Camera cachedCamera;
    private bool observerBound;
    private bool hasAnswered;
    private int selectedOptionIndex = -1;

    private static Sprite roundedSprite;

    public MoleculeQuizData QuizData => quizData;

    private void Awake()
    {
        if (targetObserver == null)
        {
            targetObserver = GetComponent<ObserverBehaviour>();
        }

        cachedCamera = Camera.main;
        BuildQuizPanelAtRuntime();
        SetPanelVisible(showPanelForTesting);
    }

    private void OnEnable()
    {
        if (targetObserver == null)
        {
            targetObserver = GetComponent<ObserverBehaviour>();
        }

        if (targetObserver != null && !observerBound)
        {
            targetObserver.OnTargetStatusChanged += HandleTargetStatusChanged;
            observerBound = true;

            if (!showPanelForTesting)
            {
                ApplyTrackingVisibility(targetObserver.TargetStatus.Status);
            }
        }
    }

    private void OnDisable()
    {
        if (targetObserver != null && observerBound)
        {
            targetObserver.OnTargetStatusChanged -= HandleTargetStatusChanged;
        }

        observerBound = false;
    }

    private void LateUpdate()
    {
        if (panelRoot == null || !panelRoot.activeSelf || canvasObject == null)
        {
            return;
        }

        if (cachedCamera == null)
        {
            cachedCamera = Camera.main;
        }

        if (cachedCamera != null)
        {
            Transform ct = canvasObject.transform;
            Vector3 toPanel = ct.position - cachedCamera.transform.position;
            if (toPanel.sqrMagnitude > 0.0001f)
            {
                ct.rotation = Quaternion.LookRotation(toPanel, cachedCamera.transform.up);
            }
        }
    }

    /// <summary>
    /// Unlocks all four options and resets the question for another attempt.
    /// </summary>
    public void ResetQuiz()
    {
        hasAnswered = false;
        selectedOptionIndex = -1;

        for (int i = 0; i < 4; i++)
        {
            if (optionButtons[i] != null)
            {
                optionButtons[i].interactable = true;
            }

            if (optionBackgrounds[i] != null)
            {
                optionBackgrounds[i].color = OptionNormalColor;
            }

            if (optionOutlines[i] != null)
            {
                optionOutlines[i].effectColor = new Color(TurquoiseColor.r, TurquoiseColor.g, TurquoiseColor.b, 0.35f);
            }
        }

        if (feedbackPanel != null)
        {
            feedbackPanel.SetActive(false);
        }
    }

    private void HandleTargetStatusChanged(ObserverBehaviour _, TargetStatus status)
    {
        if (!showPanelForTesting)
        {
            ApplyTrackingVisibility(status.Status);
        }
    }

    private void ApplyTrackingVisibility(Status status)
    {
        bool isTracked = status == Status.TRACKED || status == Status.EXTENDED_TRACKED;
        SetPanelVisible(isTracked);
    }

    private void SetPanelVisible(bool visible)
    {
        if (panelRoot != null && panelRoot.activeSelf != visible)
        {
            panelRoot.SetActive(visible);
        }
    }

    private void OnOptionSelected(int optionIndex)
    {
        if (hasAnswered || optionIndex < 0 || optionIndex >= 4)
        {
            return;
        }

        hasAnswered = true;
        selectedOptionIndex = optionIndex;

        bool isCorrect = quizData != null && optionIndex == quizData.CorrectAnswerIndex;

        for (int i = 0; i < 4; i++)
        {
            if (optionButtons[i] != null)
            {
                optionButtons[i].interactable = false;
            }

            if (i == selectedOptionIndex)
            {
                Color highlight = isCorrect ? CorrectGreenColor : IncorrectRedColor;
                if (optionBackgrounds[i] != null)
                {
                    optionBackgrounds[i].color = highlight;
                }

                if (optionOutlines[i] != null)
                {
                    optionOutlines[i].effectColor = Color.white;
                }
            }
        }

        if (feedbackPanel != null)
        {
            feedbackPanel.SetActive(true);
        }

        if (feedbackText != null)
        {
            feedbackText.text = isCorrect ? CorrectFeedbackMessage : IncorrectFeedbackMessage;
            feedbackText.color = isCorrect ? TurquoiseColor : new Color(1f, 0.68f, 0.70f, 1f);
        }
    }

    private void BuildQuizPanelAtRuntime()
    {
        const float width = 460f;
        const float height = 560f;

        canvasObject = new GameObject(
            $"{(quizData != null ? quizData.MoleculeName : "Molecule")}QuizCanvas",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(transform, false);
        canvasObject.transform.localPosition = panelLocalPosition;
        canvasObject.transform.localRotation = Quaternion.identity;
        canvasObject.transform.localScale = Vector3.one * panelScale;

        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = cachedCamera;
        canvas.sortingOrder = 12;
        canvasObject.GetComponent<CanvasScaler>().dynamicPixelsPerUnit = 10f;
        canvasObject.GetComponent<RectTransform>().sizeDelta = new Vector2(width, height);

        var bgGo = new GameObject("Background", typeof(RectTransform), typeof(UIImage), typeof(Outline));
        bgGo.transform.SetParent(canvasObject.transform, false);
        bgGo.GetComponent<RectTransform>().sizeDelta = new Vector2(width, height);
        var bgImg = bgGo.GetComponent<UIImage>();
        bgImg.sprite = GetRoundedSprite();
        bgImg.type = UIImage.Type.Sliced;
        bgImg.color = PanelBgColor;

        var bgOutline = bgGo.GetComponent<Outline>();
        bgOutline.effectColor = new Color(TurquoiseColor.r, TurquoiseColor.g, TurquoiseColor.b, 0.55f);
        bgOutline.effectDistance = new Vector2(2f, -2f);
        panelRoot = bgGo;

        // Top accent bar
        var barGo = new GameObject("AccentBar", typeof(RectTransform), typeof(UIImage));
        barGo.transform.SetParent(bgGo.transform, false);
        var barRt = barGo.GetComponent<RectTransform>();
        barRt.sizeDelta = new Vector2(width - 28f, 7f);
        barRt.anchoredPosition = new Vector2(0f, height * 0.5f - 16f);
        var barImg = barGo.GetComponent<UIImage>();
        barImg.color = TurquoiseColor;
        barImg.raycastTarget = false;

        // Header eyebrow
        string molLabel = quizData != null && !string.IsNullOrEmpty(quizData.MoleculeName)
            ? $"AR QUIZ • {quizData.MoleculeName.ToUpperInvariant()}"
            : "AR QUIZ";
        CreateText(bgGo.transform, "Eyebrow", molLabel, 13f, FontStyles.Bold, TurquoiseColor,
            new Vector2(width - 48f, 24f), new Vector2(0f, height * 0.5f - 44f), TextAlignmentOptions.Left);

        // Question text
        string qStr = quizData != null ? quizData.Question : string.Empty;
        CreateText(bgGo.transform, "QuestionText", qStr, 22f, FontStyles.Bold, Color.white,
            new Vector2(width - 48f, 84f), new Vector2(0f, height * 0.5f - 104f), TextAlignmentOptions.TopLeft);

        // Four option buttons
        string[] opts = quizData != null ? quizData.Options : null;
        float startY = 82f;
        float stepY = -62f;
        for (int i = 0; i < 4; i++)
        {
            string optText = (opts != null && i < opts.Length && !string.IsNullOrEmpty(opts[i]))
                ? opts[i]
                : $"Option {i + 1}";

            int captured = i;
            Button btn = CreateButton(
                bgGo.transform,
                $"OptionButton_{i}",
                optText,
                new Vector2(width - 48f, 50f),
                new Vector2(0f, startY + i * stepY),
                OptionNormalColor,
                new Color(TurquoiseColor.r, TurquoiseColor.g, TurquoiseColor.b, 0.35f),
                19f,
                () => OnOptionSelected(captured));

            optionButtons[i] = btn;
            optionBackgrounds[i] = btn.GetComponent<UIImage>();
            optionOutlines[i] = btn.GetComponent<Outline>();
        }

        // Feedback panel (shown after answer selection)
        feedbackPanel = new GameObject("FeedbackPanel", typeof(RectTransform), typeof(UIImage), typeof(Outline));
        feedbackPanel.transform.SetParent(bgGo.transform, false);
        var fbRt = feedbackPanel.GetComponent<RectTransform>();
        fbRt.sizeDelta = new Vector2(width - 48f, 132f);
        fbRt.anchoredPosition = new Vector2(0f, -190f);
        var fbImg = feedbackPanel.GetComponent<UIImage>();
        fbImg.sprite = GetRoundedSprite();
        fbImg.type = UIImage.Type.Sliced;
        fbImg.color = FeedbackBgColor;
        var fbOut = feedbackPanel.GetComponent<Outline>();
        fbOut.effectColor = new Color(TurquoiseColor.r, TurquoiseColor.g, TurquoiseColor.b, 0.45f);
        fbOut.effectDistance = new Vector2(1.5f, -1.5f);

        feedbackText = CreateText(
            feedbackPanel.transform,
            "FeedbackMessage",
            string.Empty,
            18f,
            FontStyles.Bold,
            SecondaryTextColor,
            new Vector2(width - 76f, 54f),
            new Vector2(0f, 30f),
            TextAlignmentOptions.Center);

        CreateButton(
            feedbackPanel.transform,
            "TryAgainButton",
            "Try Again",
            new Vector2(180f, 44f),
            new Vector2(0f, -34f),
            TurquoiseColor,
            Color.white,
            18f,
            ResetQuiz);

        feedbackPanel.SetActive(false);
    }

    private static TMP_Text CreateText(
        Transform parent,
        string name,
        string value,
        float fontSize,
        FontStyles style,
        Color color,
        Vector2 size,
        Vector2 pos,
        TextAlignmentOptions align)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = size;
        rt.anchoredPosition = pos;
        var tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = value;
        tmp.fontSize = fontSize;
        tmp.fontStyle = style;
        tmp.color = color;
        tmp.alignment = align;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.overflowMode = TextOverflowModes.Ellipsis;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static Button CreateButton(
        Transform parent,
        string name,
        string labelText,
        Vector2 size,
        Vector2 pos,
        Color bgColor,
        Color outlineColor,
        float fontSize,
        UnityEngine.Events.UnityAction onClick)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(UIImage), typeof(Button), typeof(Outline));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = size;
        rt.anchoredPosition = pos;

        var img = go.GetComponent<UIImage>();
        img.sprite = GetRoundedSprite();
        img.type = UIImage.Type.Sliced;
        img.color = bgColor;

        var outline = go.GetComponent<Outline>();
        outline.effectColor = outlineColor;
        outline.effectDistance = new Vector2(1.5f, -1.5f);

        var btn = go.GetComponent<Button>();
        btn.targetGraphic = img;
        btn.colors = new ColorBlock
        {
            normalColor = Color.white,
            highlightedColor = new Color(0.92f, 0.96f, 0.98f, 1f),
            pressedColor = new Color(0.80f, 0.85f, 0.90f, 1f),
            selectedColor = Color.white,
            disabledColor = Color.white,
            colorMultiplier = 1f,
            fadeDuration = 0.08f
        };
        if (onClick != null)
        {
            btn.onClick.AddListener(onClick);
        }

        CreateText(go.transform, "Label", labelText, fontSize, FontStyles.Bold, Color.white,
            size - new Vector2(20f, 8f), Vector2.zero, TextAlignmentOptions.Center);

        return btn;
    }

    private static Sprite GetRoundedSprite()
    {
        if (roundedSprite != null)
        {
            return roundedSprite;
        }

        const int size = 32;
        const int radius = 7;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.name = "RuntimeArQuizRoundedSprite";
        tex.filterMode = FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                int cx = Mathf.Clamp(x, radius, size - radius - 1);
                int cy = Mathf.Clamp(y, radius, size - radius - 1);
                int dx = x - cx;
                int dy = y - cy;
                pixels[y * size + x] = dx * dx + dy * dy <= radius * radius
                    ? new Color32(255, 255, 255, 255)
                    : new Color32(255, 255, 255, 0);
            }
        }
        tex.SetPixels32(pixels);
        tex.Apply();
        roundedSprite = Sprite.Create(
            tex,
            new Rect(0f, 0f, size, size),
            new Vector2(0.5f, 0.5f),
            100f,
            0u,
            SpriteMeshType.FullRect,
            new Vector4(radius, radius, radius, radius));
        return roundedSprite;
    }
}
