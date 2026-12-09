using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Vuforia;
using UIImage = UnityEngine.UI.Image;

public sealed class WaterInfoPanelController : MonoBehaviour
{
    [SerializeField] private bool showPanelForTesting = false;
    [SerializeField] private string panelName = "WaterInfoPanel";
    [SerializeField] private string panelTitle = "Water";
    [SerializeField] private string panelFormula = "H₂O";
    [SerializeField] private string panelComposition = "2 Hydrogen + 1 Oxygen";
    [TextArea(2, 4)]
    [SerializeField] private string panelDescription = "Water is a molecule made of two hydrogen atoms and one oxygen atom. It is essential for life.";
    [SerializeField] private string moreInfoText = "Molecular geometry: Bent\nChemical formula: H₂O\nImportance: Essential for biological processes.";
    [SerializeField] private ObserverBehaviour targetObserver;
    [SerializeField] private GameObject panelRoot;
    [SerializeField] private GameObject moreInfoContent;
    [SerializeField] private TMP_Text moreInfoButtonLabel;
    [SerializeField] private AudioSource waterAudioSource;
    [SerializeField] private MoleculeRotationController rotationController;

    private GameObject canvasObject;
    private Camera cachedCamera;
    private RectTransform scrollContentRect;
    private bool lastTracked;
    private bool listenersBound;
    private bool targetStatusListenerBound;

    private void Awake()
    {
        cachedCamera = Camera.main;
        if (targetObserver == null)
            targetObserver = GetComponent<ObserverBehaviour>();
        if (rotationController == null)
            rotationController = GetComponent<MoleculeRotationController>();

        if (panelRoot == null)
            BuildPanelAtRuntime();

        if (panelRoot != null)
            panelRoot.SetActive(showPanelForTesting);
        if (moreInfoContent != null)
            moreInfoContent.SetActive(false);
        SetMoreInfoLabel(false);
    }

    private void OnEnable()
    {
        if (targetObserver == null)
            targetObserver = GetComponent<ObserverBehaviour>();
        if (rotationController == null)
            rotationController = GetComponent<MoleculeRotationController>();

        if (targetObserver != null && !targetStatusListenerBound)
        {
            targetObserver.OnTargetStatusChanged += HandleTargetStatusChanged;
            targetStatusListenerBound = true;
            if (!showPanelForTesting)
                ApplyTrackingVisibility(targetObserver.TargetStatus.Status);
        }
    }

    private void OnDisable()
    {
        if (targetObserver != null && targetStatusListenerBound)
            targetObserver.OnTargetStatusChanged -= HandleTargetStatusChanged;

        targetStatusListenerBound = false;
    }

    private void Update()
    {
        if (targetObserver == null || panelRoot == null)
            return;

        if (showPanelForTesting)
        {
            if (!panelRoot.activeSelf)
                panelRoot.SetActive(true);
        }
    }

    private void LateUpdate()
    {
        if (panelRoot == null || !panelRoot.activeSelf || canvasObject == null)
            return;

        if (cachedCamera == null)
            cachedCamera = Camera.main;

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

    private void HandleTargetStatusChanged(ObserverBehaviour _, TargetStatus targetStatus)
    {
        if (!showPanelForTesting)
            ApplyTrackingVisibility(targetStatus.Status);
    }

    private void ApplyTrackingVisibility(Status status)
    {
        bool tracked = status == Status.TRACKED || status == Status.EXTENDED_TRACKED;
        if (tracked == lastTracked && panelRoot != null && panelRoot.activeSelf == tracked)
            return;

        lastTracked = tracked;
        if (panelRoot != null)
            panelRoot.SetActive(tracked);

        if (!tracked && moreInfoContent != null)
        {
            moreInfoContent.SetActive(false);
            SetMoreInfoLabel(false);
        }
    }

    public void ReplayAudio()
    {
        if (waterAudioSource != null)
            waterAudioSource.Play();
    }

    public void ToggleMoreInfo()
    {
        if (moreInfoContent == null)
            return;

        bool show = !moreInfoContent.activeSelf;
        moreInfoContent.SetActive(show);
        SetMoreInfoLabel(show);

        if (scrollContentRect != null)
            LayoutRebuilder.ForceRebuildLayoutImmediate(scrollContentRect);
    }

    public void ResetView()
    {
        if (rotationController == null)
            rotationController = GetComponent<MoleculeRotationController>();

        if (rotationController != null)
            rotationController.ResetInteraction();
    }

    private void SetMoreInfoLabel(bool expanded)
    {
        if (moreInfoButtonLabel != null)
            moreInfoButtonLabel.text = expanded ? "Hide Information" : "More Information";
    }

    private void BuildPanelAtRuntime()
    {
        const float width = 480f;
        const float height = 540f;
        canvasObject = new GameObject(panelName, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(transform, false);
        // Keep the panel clearly beside the molecule. The panel is about 0.288 world
        // units wide at this scale, so this offset leaves a visible gap from the model.
        canvasObject.transform.localPosition = new Vector3(0.28f, 0.055f, 0.012f);
        canvasObject.transform.localRotation = Quaternion.identity;
        canvasObject.transform.localScale = Vector3.one * 0.0006f;

        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = cachedCamera;
        canvas.sortingOrder = 10;
        canvasObject.GetComponent<CanvasScaler>().dynamicPixelsPerUnit = 10f;
        canvasObject.GetComponent<RectTransform>().sizeDelta = new Vector2(width, height);

        var backgroundObject = new GameObject("Background", typeof(RectTransform), typeof(UIImage), typeof(Outline));
        backgroundObject.transform.SetParent(canvasObject.transform, false);
        var backgroundRect = backgroundObject.GetComponent<RectTransform>();
        backgroundRect.sizeDelta = new Vector2(width, height);
        var background = backgroundObject.GetComponent<UIImage>();
        background.sprite = GetRoundedSprite();
        background.type = UIImage.Type.Sliced;
        background.color = new Color(0.015f, 0.055f, 0.09f, 0.96f);
        var outline = backgroundObject.GetComponent<Outline>();
        outline.effectColor = new Color(0.1f, 0.75f, 0.78f, 0.35f);
        outline.effectDistance = new Vector2(2f, -2f);
        panelRoot = backgroundObject;

        // Top accent bar
        CreateImage("AccentBar", backgroundObject.transform, new Vector2(width - 28f, 6f), new Vector2(0f, height * 0.5f - 14f), new Color(0.12f, 0.82f, 0.76f, 1f), false);

        // 1. Header (fixed at top)
        var headerGo = new GameObject("Header", typeof(RectTransform), typeof(VerticalLayoutGroup));
        headerGo.transform.SetParent(backgroundObject.transform, false);
        var headerRect = headerGo.GetComponent<RectTransform>();
        headerRect.anchorMin = new Vector2(0f, 1f);
        headerRect.anchorMax = new Vector2(1f, 1f);
        headerRect.pivot = new Vector2(0.5f, 1f);
        headerRect.anchoredPosition = new Vector2(0f, -20f);
        headerRect.sizeDelta = new Vector2(-40f, 92f);
        var headerVlg = headerGo.GetComponent<VerticalLayoutGroup>();
        headerVlg.spacing = 2f;
        headerVlg.childControlWidth = true;
        headerVlg.childControlHeight = true;
        headerVlg.childForceExpandWidth = true;
        headerVlg.childForceExpandHeight = false;

        CreateFlowText(headerGo.transform, "Eyebrow", "MOLECULE PROFILE", 11f, FontStyles.Bold, new Color(0.4f, 0.9f, 0.82f), 0f);
        CreateFlowText(headerGo.transform, "Title", panelTitle, 24f, FontStyles.Bold, Color.white, 0f);
        CreateFlowText(headerGo.transform, "Formula", panelFormula, 26f, FontStyles.Bold, new Color(0.35f, 0.9f, 1f), 0f);

        // 2. Scrollable Content (between Header and Footer)
        var scrollGo = new GameObject("ScrollView", typeof(RectTransform), typeof(ScrollRect));
        scrollGo.transform.SetParent(backgroundObject.transform, false);
        var scrollRectTf = scrollGo.GetComponent<RectTransform>();
        scrollRectTf.anchorMin = Vector2.zero;
        scrollRectTf.anchorMax = Vector2.one;
        scrollRectTf.offsetMin = new Vector2(18f, 114f);
        scrollRectTf.offsetMax = new Vector2(-18f, -116f);

        var scrollRect = scrollGo.GetComponent<ScrollRect>();
        scrollRect.horizontal = false;
        scrollRect.vertical = true;
        scrollRect.movementType = ScrollRect.MovementType.Clamped;
        scrollRect.scrollSensitivity = 20f;

        var viewportGo = new GameObject("Viewport", typeof(RectTransform), typeof(RectMask2D), typeof(UIImage));
        viewportGo.transform.SetParent(scrollGo.transform, false);
        var viewportRect = viewportGo.GetComponent<RectTransform>();
        viewportRect.anchorMin = Vector2.zero;
        viewportRect.anchorMax = Vector2.one;
        viewportRect.offsetMin = Vector2.zero;
        viewportRect.offsetMax = Vector2.zero;
        var vpImg = viewportGo.GetComponent<UIImage>();
        vpImg.color = new Color(1f, 1f, 1f, 0.001f);
        vpImg.raycastTarget = true;

        var contentGo = new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup), typeof(ContentSizeFitter));
        contentGo.transform.SetParent(viewportGo.transform, false);
        scrollContentRect = contentGo.GetComponent<RectTransform>();
        scrollContentRect.anchorMin = new Vector2(0f, 1f);
        scrollContentRect.anchorMax = new Vector2(1f, 1f);
        scrollContentRect.pivot = new Vector2(0.5f, 1f);
        scrollContentRect.offsetMin = Vector2.zero;
        scrollContentRect.offsetMax = Vector2.zero;

        var contentVlg = contentGo.GetComponent<VerticalLayoutGroup>();
        contentVlg.padding = new RectOffset(6, 6, 4, 12);
        contentVlg.spacing = 10f;
        contentVlg.childControlWidth = true;
        contentVlg.childControlHeight = true;
        contentVlg.childForceExpandWidth = true;
        contentVlg.childForceExpandHeight = false;

        var contentCsf = contentGo.GetComponent<ContentSizeFitter>();
        contentCsf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        scrollRect.viewport = viewportRect;
        scrollRect.content = scrollContentRect;

        CreateFlowText(contentGo.transform, "CompositionLabel", "COMPOSITION", 11f, FontStyles.Bold, new Color(0.4f, 0.9f, 0.82f), 0f);
        var compCard = CreateFlowCard("CompositionCard", contentGo.transform, new Color(0.06f, 0.2f, 0.24f, 0.9f));
        CreateFlowText(compCard.transform, "Composition", panelComposition, 16f, FontStyles.Normal, new Color(0.9f, 0.98f, 0.98f), 2f);

        CreateFlowText(contentGo.transform, "DescriptionLabel", "ABOUT THIS MOLECULE", 11f, FontStyles.Bold, new Color(0.4f, 0.9f, 0.82f), 0f);
        CreateFlowText(contentGo.transform, "Description", panelDescription, 16f, FontStyles.Normal, new Color(0.9f, 0.94f, 0.96f), 4f);

        var moreCard = CreateFlowCard("MoreInfoCard", contentGo.transform, new Color(0.04f, 0.15f, 0.2f, 0.96f));
        CreateFlowText(moreCard.transform, "MoreInfoContent", moreInfoText, 15f, FontStyles.Normal, new Color(0.78f, 0.94f, 1f), 4f);
        moreInfoContent = moreCard.gameObject;
        moreInfoContent.SetActive(false);

        // 3. Footer Action Buttons (fixed at bottom)
        var footerGo = new GameObject("Footer", typeof(RectTransform));
        footerGo.transform.SetParent(backgroundObject.transform, false);
        var footerRect = footerGo.GetComponent<RectTransform>();
        footerRect.anchorMin = new Vector2(0f, 0f);
        footerRect.anchorMax = new Vector2(1f, 0f);
        footerRect.pivot = new Vector2(0.5f, 0f);
        footerRect.anchoredPosition = new Vector2(0f, 12f);
        footerRect.sizeDelta = new Vector2(-40f, 96f);

        var replay = CreateButton(footerGo.transform, "ReplayAudioButton", "Replay Audio", new Vector2(206f, 44f), new Vector2(-110f, 24f), new Color(0.06f, 0.48f, 0.48f, 1f));
        var more = CreateButton(footerGo.transform, "MoreInformationButton", "More Information", new Vector2(206f, 44f), new Vector2(110f, 24f), new Color(0.08f, 0.25f, 0.36f, 1f));
        CreateButton(footerGo.transform, "ResetViewButton", "Reset View", new Vector2(426f, 40f), new Vector2(0f, -24f), new Color(0.1f, 0.34f, 0.44f, 1f));
        moreInfoButtonLabel = more.GetComponentInChildren<TMP_Text>();
        BindButtonListeners(canvasObject.transform);

        LayoutRebuilder.ForceRebuildLayoutImmediate(scrollContentRect);
    }

    private void BindButtonListeners(Transform canvasTransform)
    {
        if (listenersBound || !Application.isPlaying)
            return;

        var replay = canvasTransform.Find("Background/Footer/ReplayAudioButton")?.GetComponent<Button>();
        var more = canvasTransform.Find("Background/Footer/MoreInformationButton")?.GetComponent<Button>();
        var reset = canvasTransform.Find("Background/Footer/ResetViewButton")?.GetComponent<Button>();
        if (replay != null)
            replay.onClick.AddListener(ReplayAudio);
        if (more != null)
            more.onClick.AddListener(ToggleMoreInfo);
        if (reset != null)
            reset.onClick.AddListener(ResetView);
        listenersBound = true;
    }

    private TMP_Text CreateFlowText(Transform parent, string name, string value, float size, FontStyles style, Color color, float lineSpacing)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var label = go.GetComponent<TextMeshProUGUI>();
        label.text = value;
        label.fontSize = size;
        label.fontStyle = style;
        label.color = color;
        label.alignment = TextAlignmentOptions.TopLeft;
        label.horizontalAlignment = HorizontalAlignmentOptions.Left;
        label.verticalAlignment = VerticalAlignmentOptions.Top;
        label.textWrappingMode = TextWrappingModes.Normal;
        label.overflowMode = TextOverflowModes.Overflow;
        label.lineSpacing = lineSpacing;
        label.raycastTarget = false;
        return label;
    }

    private UIImage CreateFlowCard(string name, Transform parent, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(UIImage), typeof(VerticalLayoutGroup));
        go.transform.SetParent(parent, false);
        var image = go.GetComponent<UIImage>();
        image.sprite = GetRoundedSprite();
        image.type = UIImage.Type.Sliced;
        image.color = color;
        image.raycastTarget = false;

        var vlg = go.GetComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(12, 12, 10, 10);
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;
        return image;
    }

    private TMP_Text CreateText(Transform parent, string name, string value, float size, FontStyles style, Color color, Vector2 dimensions, Vector2 position)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.sizeDelta = dimensions;
        rect.anchoredPosition = position;
        var label = go.GetComponent<TextMeshProUGUI>();
        label.text = value;
        label.fontSize = size;
        label.fontStyle = style;
        label.color = color;
        label.alignment = TextAlignmentOptions.TopLeft;
        label.horizontalAlignment = HorizontalAlignmentOptions.Left;
        label.verticalAlignment = VerticalAlignmentOptions.Top;
        label.textWrappingMode = TextWrappingModes.Normal;
        label.overflowMode = TextOverflowModes.Ellipsis;
        return label;
    }

    private static void AlignLeft(TMP_Text label)
    {
        if (label == null)
            return;

        var rect = (RectTransform)label.transform;
        float leftInset = 12f;
        rect.anchorMin = new Vector2(0f, 0.5f);
        rect.anchorMax = new Vector2(0f, 0.5f);
        rect.pivot = new Vector2(0f, 0.5f);
        rect.anchoredPosition = new Vector2(leftInset, rect.anchoredPosition.y);
        rect.sizeDelta = new Vector2(Mathf.Max(0f, rect.sizeDelta.x - leftInset), rect.sizeDelta.y);
        label.alignment = TextAlignmentOptions.TopLeft;
        label.horizontalAlignment = HorizontalAlignmentOptions.Left;
        label.verticalAlignment = VerticalAlignmentOptions.Top;
        label.textWrappingMode = TextWrappingModes.Normal;
    }

    private UIImage CreateImage(string name, Transform parent, Vector2 dimensions, Vector2 position, Color color, bool rounded)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(UIImage));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.sizeDelta = dimensions;
        rect.anchoredPosition = position;
        var image = go.GetComponent<UIImage>();
        image.color = color;
        if (rounded)
        {
            image.sprite = GetRoundedSprite();
            image.type = UIImage.Type.Sliced;
        }
        return image;
    }

    private UIImage CreateCard(string name, Transform parent, Vector2 dimensions, Vector2 position, Color color)
    {
        return CreateImage(name, parent, dimensions, position, color, true);
    }

    private Button CreateButton(Transform parent, string name, string value, Vector2 dimensions, Vector2 position, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(UIImage), typeof(Button), typeof(Outline));
        go.transform.SetParent(parent, false);
        var rect = go.GetComponent<RectTransform>();
        rect.sizeDelta = dimensions;
        rect.anchoredPosition = position;
        var image = go.GetComponent<UIImage>();
        image.sprite = GetRoundedSprite();
        image.type = UIImage.Type.Sliced;
        image.color = color;
        var button = go.GetComponent<Button>();
        button.colors = new ColorBlock
        {
            normalColor = color,
            highlightedColor = Color.Lerp(color, Color.white, 0.18f),
            pressedColor = Color.Lerp(color, Color.black, 0.18f),
            selectedColor = Color.Lerp(color, Color.white, 0.12f),
            disabledColor = new Color(color.r, color.g, color.b, 0.45f),
            colorMultiplier = 1f,
            fadeDuration = 0.08f
        };
        var outline = go.GetComponent<Outline>();
        outline.effectColor = new Color(0.3f, 0.9f, 0.9f, 0.25f);
        outline.effectDistance = new Vector2(1f, -1f);
        var label = CreateText(go.transform, "Label", value, 17, FontStyles.Bold, Color.white, dimensions - new Vector2(16f, 8f), Vector2.zero);
        label.alignment = TextAlignmentOptions.Center;
        label.horizontalAlignment = HorizontalAlignmentOptions.Center;
        label.verticalAlignment = VerticalAlignmentOptions.Middle;
        return button;
    }

    private static Sprite roundedSprite;

    private static Sprite GetRoundedSprite()
    {
        if (roundedSprite != null)
            return roundedSprite;

        const int size = 32;
        const int radius = 7;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.name = "RuntimeRoundedPanelSprite";
        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;
        var pixels = new Color32[size * size];
        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                var cx = Mathf.Clamp(x, radius, size - radius - 1);
                var cy = Mathf.Clamp(y, radius, size - radius - 1);
                var dx = x - cx;
                var dy = y - cy;
                pixels[y * size + x] = dx * dx + dy * dy <= radius * radius ? new Color32(255, 255, 255, 255) : new Color32(255, 255, 255, 0);
            }
        }
        texture.SetPixels32(pixels);
        texture.Apply();
        roundedSprite = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f, 0u, SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius));
        return roundedSprite;
    }
}
