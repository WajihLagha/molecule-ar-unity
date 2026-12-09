using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Vuforia;
using UIImage = UnityEngine.UI.Image;

/// <summary>
/// Shows a small runtime scanning guide while none of the scene's Image Targets
/// is tracked. It listens to Vuforia observer status events and does not perform
/// any separate camera or image-recognition work.
/// </summary>
public sealed class MoleculeScanningGuideController : MonoBehaviour
{
    [SerializeField] private float showDelayAfterTargetLost = 0.18f;

    private ImageTargetBehaviour[] imageTargets;
    private GameObject guideRoot;
    private RectTransform scanLine;
    private Coroutine showGuideRoutine;
    private bool eventsBound;

    private static readonly Color PanelColor = new(0.015f, 0.055f, 0.09f, 0.88f);
    private static readonly Color MintColor = new(0.62f, 0.9f, 0.7f, 1f);
    private static readonly Color SoftTextColor = new(0.88f, 0.97f, 0.92f, 1f);

    private void Awake()
    {
        BuildGuideAtRuntime();
        FindImageTargets();
        SetGuideVisible(true);
    }

    private void OnEnable()
    {
        if (imageTargets == null)
            FindImageTargets();

        BindTargetEvents();
        RefreshGuideVisibility(false);
    }

    private void OnDisable()
    {
        UnbindTargetEvents();
        StopPendingShow();
    }

    private void Update()
    {
        if (guideRoot == null || !guideRoot.activeSelf || scanLine == null)
            return;

        float scanProgress = Mathf.PingPong(Time.unscaledTime * 0.75f, 1f);
        scanLine.anchoredPosition = Vector2.Lerp(
            new Vector2(0f, -72f),
            new Vector2(0f, 72f),
            scanProgress);
    }

    private void FindImageTargets()
    {
        imageTargets = FindObjectsByType<ImageTargetBehaviour>(FindObjectsInactive.Include);
    }

    private void BindTargetEvents()
    {
        if (eventsBound || imageTargets == null)
            return;

        foreach (ImageTargetBehaviour target in imageTargets)
        {
            if (target != null)
                target.OnTargetStatusChanged += HandleTargetStatusChanged;
        }

        eventsBound = true;
    }

    private void UnbindTargetEvents()
    {
        if (!eventsBound || imageTargets == null)
            return;

        foreach (ImageTargetBehaviour target in imageTargets)
        {
            if (target != null)
                target.OnTargetStatusChanged -= HandleTargetStatusChanged;
        }

        eventsBound = false;
    }

    private void HandleTargetStatusChanged(ObserverBehaviour _, TargetStatus __)
    {
        RefreshGuideVisibility(true);
    }

    private void RefreshGuideVisibility(bool delayWhenShowing)
    {
        if (HasTrackedTarget())
        {
            StopPendingShow();
            SetGuideVisible(false);
            return;
        }

        if (!delayWhenShowing || guideRoot == null || guideRoot.activeSelf)
        {
            SetGuideVisible(true);
            return;
        }

        if (showGuideRoutine == null)
            showGuideRoutine = StartCoroutine(ShowGuideAfterTargetSwitch());
    }

    private bool HasTrackedTarget()
    {
        if (imageTargets == null)
            return false;

        foreach (ImageTargetBehaviour target in imageTargets)
        {
            if (target == null)
                continue;

            Status status = target.TargetStatus.Status;
            if (status == Status.TRACKED || status == Status.EXTENDED_TRACKED)
                return true;
        }

        return false;
    }

    private IEnumerator ShowGuideAfterTargetSwitch()
    {
        yield return new WaitForSecondsRealtime(Mathf.Max(0f, showDelayAfterTargetLost));
        showGuideRoutine = null;

        if (!HasTrackedTarget())
            SetGuideVisible(true);
    }

    private void StopPendingShow()
    {
        if (showGuideRoutine == null)
            return;

        StopCoroutine(showGuideRoutine);
        showGuideRoutine = null;
    }

    private void SetGuideVisible(bool visible)
    {
        if (guideRoot != null && guideRoot.activeSelf != visible)
            guideRoot.SetActive(visible);
    }

    private void BuildGuideAtRuntime()
    {
        guideRoot = new GameObject(
            "MoleculeScanningGuide",
            typeof(RectTransform),
            typeof(Canvas),
            typeof(CanvasScaler),
            typeof(GraphicRaycaster));
        guideRoot.transform.SetParent(transform, false);

        Canvas canvas = guideRoot.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;

        CanvasScaler scaler = guideRoot.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        GameObject cardObject = new GameObject(
            "GuideCard",
            typeof(RectTransform),
            typeof(UIImage),
            typeof(Outline));
        cardObject.transform.SetParent(guideRoot.transform, false);
        RectTransform cardRect = cardObject.GetComponent<RectTransform>();
        cardRect.sizeDelta = new Vector2(720f, 360f);
        cardRect.anchorMin = new Vector2(0.5f, 0.5f);
        cardRect.anchorMax = new Vector2(0.5f, 0.5f);
        cardRect.anchoredPosition = new Vector2(0f, -270f);

        UIImage cardImage = cardObject.GetComponent<UIImage>();
        cardImage.sprite = GetRoundedSprite();
        cardImage.type = UIImage.Type.Sliced;
        cardImage.color = PanelColor;
        cardImage.raycastTarget = false;

        Outline cardOutline = cardObject.GetComponent<Outline>();
        cardOutline.effectColor = new Color(MintColor.r, MintColor.g, MintColor.b, 0.6f);
        cardOutline.effectDistance = new Vector2(2f, -2f);

        GameObject frameObject = new GameObject(
            "ScanningFrame",
            typeof(RectTransform),
            typeof(UIImage),
            typeof(Outline));
        frameObject.transform.SetParent(cardObject.transform, false);
        RectTransform frameRect = frameObject.GetComponent<RectTransform>();
        frameRect.sizeDelta = new Vector2(360f, 190f);
        frameRect.anchoredPosition = new Vector2(0f, 52f);

        UIImage frameImage = frameObject.GetComponent<UIImage>();
        frameImage.color = new Color(MintColor.r, MintColor.g, MintColor.b, 0.04f);
        frameImage.raycastTarget = false;

        Outline frameOutline = frameObject.GetComponent<Outline>();
        frameOutline.effectColor = new Color(MintColor.r, MintColor.g, MintColor.b, 0.85f);
        frameOutline.effectDistance = new Vector2(3f, -3f);

        GameObject lineObject = new GameObject("ScanLine", typeof(RectTransform), typeof(UIImage));
        lineObject.transform.SetParent(frameObject.transform, false);
        scanLine = lineObject.GetComponent<RectTransform>();
        scanLine.sizeDelta = new Vector2(310f, 4f);
        scanLine.anchoredPosition = new Vector2(0f, -72f);

        UIImage lineImage = lineObject.GetComponent<UIImage>();
        lineImage.color = new Color(MintColor.r, MintColor.g, MintColor.b, 0.9f);
        lineImage.raycastTarget = false;

        TMP_Text title = CreateText(
            cardObject.transform,
            "Instruction",
            "Point your camera at a molecule card.",
            30f,
            FontStyles.Bold,
            Color.white,
            new Vector2(680f, 54f),
            new Vector2(0f, -82f));
        title.alignment = TextAlignmentOptions.Center;
        title.raycastTarget = false;

        TMP_Text subtitle = CreateText(
            cardObject.transform,
            "Subtitle",
            "Keep the card visible inside the camera view.",
            20f,
            FontStyles.Normal,
            SoftTextColor,
            new Vector2(680f, 42f),
            new Vector2(0f, -132f));
        subtitle.alignment = TextAlignmentOptions.Center;
        subtitle.raycastTarget = false;
    }

    private static TMP_Text CreateText(
        Transform parent,
        string name,
        string value,
        float size,
        FontStyles style,
        Color color,
        Vector2 dimensions,
        Vector2 position)
    {
        GameObject textObject = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);

        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.sizeDelta = dimensions;
        rect.anchoredPosition = position;

        TextMeshProUGUI text = textObject.GetComponent<TextMeshProUGUI>();
        text.text = value;
        text.fontSize = size;
        text.fontStyle = style;
        text.color = color;
        text.alignment = TextAlignmentOptions.Center;
        text.verticalAlignment = VerticalAlignmentOptions.Middle;
        text.textWrappingMode = TextWrappingModes.Normal;
        text.overflowMode = TextOverflowModes.Ellipsis;
        return text;
    }

    private static Sprite roundedSprite;

    private static Sprite GetRoundedSprite()
    {
        if (roundedSprite != null)
            return roundedSprite;

        const int size = 32;
        const int radius = 7;
        Texture2D texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            name = "RuntimeScanningGuideSprite",
            filterMode = FilterMode.Bilinear,
            wrapMode = TextureWrapMode.Clamp
        };

        Color32[] pixels = new Color32[size * size];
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

        texture.SetPixels32(pixels);
        texture.Apply();
        roundedSprite = Sprite.Create(
            texture,
            new Rect(0f, 0f, size, size),
            new Vector2(0.5f, 0.5f),
            100f,
            0u,
            SpriteMeshType.FullRect,
            new Vector4(radius, radius, radius, radius));
        return roundedSprite;
    }
}
