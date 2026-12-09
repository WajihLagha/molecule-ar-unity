using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class HomeSceneBuilder
{
    [MenuItem("Tools/Build Molecule AR HomeScene")]
    public static void BuildHomeScene()
    {
        const string uiDir = "Assets/UI";
        if (!AssetDatabase.IsValidFolder(uiDir))
            AssetDatabase.CreateFolder("Assets", "UI");

        Sprite cardSprite = CreateRoundedSpriteAsset($"{uiDir}/HomeCardRounded20.png", 64, 20);
        Sprite buttonSprite = CreateRoundedSpriteAsset($"{uiDir}/HomeButtonRounded16.png", 64, 16);
        Sprite circleSprite = CreateRoundedSpriteAsset($"{uiDir}/HomeCircle.png", 64, 31);
        Sprite pillSprite = CreateRoundedSpriteAsset($"{uiDir}/HomePill12.png", 32, 10);

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Color bgLight = Hex("#F4F7FB");
        Color navy = Hex("#172B4D");
        Color turquoise = Hex("#20B9AE");
        Color turquoiseSoft = Hex("#E6F8F6");
        Color mutedText = Hex("#5E6C84");
        Color placeholderText = Hex("#8993A4");
        Color dividerColor = Hex("#E2E8F0");
        Color shadowColor = new Color(0.09f, 0.17f, 0.30f, 0.08f);

        // 1. Main Camera
        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = bgLight;
        camGo.AddComponent<AudioListener>();

        // 2. EventSystem (single EventSystem, Input System UI)
        var esGo = new GameObject("EventSystem");
        esGo.AddComponent<EventSystem>();
        var inputModule = esGo.AddComponent<InputSystemUIInputModule>();
        var defaultActions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(
            "Packages/com.unity.inputsystem/InputSystem/Runtime/Plugins/PlayerInput/DefaultInputActions.inputactions");
        if (defaultActions != null)
            inputModule.actionsAsset = defaultActions;

        // 3. Controllers
        var ctrlGo = new GameObject("HomeController");
        var navCtrl = ctrlGo.AddComponent<SceneNavigationController>();
        var homeCtrl = ctrlGo.AddComponent<HomeSceneController>();

        // 4. Canvas
        var canvasGo = new GameObject("HomeCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 0;

        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        // Background
        var bgGo = CreateUI("Background", canvasGo.transform);
        Stretch(bgGo);
        var bgImg = bgGo.AddComponent<Image>();
        bgImg.color = bgLight;
        bgImg.raycastTarget = false;

        // SafeAreaRoot
        var safeGo = CreateUI("SafeAreaRoot", canvasGo.transform);
        var safeRect = Stretch(safeGo);

        // ScrollView above BottomNavigation
        var scrollGo = CreateUI("MainScrollView", safeGo.transform);
        var scrollRectTf = scrollGo.GetComponent<RectTransform>();
        scrollRectTf.anchorMin = Vector2.zero;
        scrollRectTf.anchorMax = Vector2.one;
        scrollRectTf.offsetMin = new Vector2(0f, 160f);
        scrollRectTf.offsetMax = Vector2.zero;
        var scrollRect = scrollGo.AddComponent<ScrollRect>();
        scrollRect.horizontal = false;
        scrollRect.vertical = true;
        scrollRect.movementType = ScrollRect.MovementType.Elastic;

        var viewportGo = CreateUI("Viewport", scrollGo.transform);
        var viewportRect = Stretch(viewportGo);
        viewportGo.AddComponent<RectMask2D>();
        var vpImg = viewportGo.AddComponent<Image>();
        vpImg.color = new Color(1f, 1f, 1f, 0.001f);

        var contentGo = CreateUI("Content", viewportGo.transform);
        var contentRect = contentGo.GetComponent<RectTransform>();
        contentRect.anchorMin = new Vector2(0f, 1f);
        contentRect.anchorMax = new Vector2(1f, 1f);
        contentRect.pivot = new Vector2(0.5f, 1f);
        contentRect.offsetMin = Vector2.zero;
        contentRect.offsetMax = Vector2.zero;

        var vlg = contentGo.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(48, 48, 36, 44);
        vlg.spacing = 28f;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        var csf = contentGo.AddComponent<ContentSizeFitter>();
        csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        scrollRect.viewport = viewportRect;
        scrollRect.content = contentRect;

        // --- SECTION 1: HEADER ---
        var headerGo = CreateUI("Header", contentGo.transform);
        AddLayout(headerGo, 112f);
        var headerHlg = headerGo.AddComponent<HorizontalLayoutGroup>();
        headerHlg.spacing = 20f;
        headerHlg.childAlignment = TextAnchor.MiddleLeft;
        headerHlg.childControlWidth = true;
        headerHlg.childControlHeight = true;
        headerHlg.childForceExpandWidth = false;
        headerHlg.childForceExpandHeight = false;

        // Logo Badge
        var logoBadge = CreateUI("LogoBadge", headerGo.transform);
        AddLayout(logoBadge, 88f, 88f);
        var logoBg = logoBadge.AddComponent<Image>();
        logoBg.sprite = buttonSprite;
        logoBg.type = Image.Type.Sliced;
        logoBg.color = navy;
        AddMoleculeGlyph(logoBadge.transform, circleSprite, turquoise, Color.white, 0.55f);

        // Title + Welcome
        var titleCol = CreateUI("TitleColumn", headerGo.transform);
        var titleLe = titleCol.AddComponent<LayoutElement>();
        titleLe.flexibleWidth = 1f;
        var titleVlg = titleCol.AddComponent<VerticalLayoutGroup>();
        titleVlg.spacing = 4f;
        titleVlg.childControlWidth = true;
        titleVlg.childControlHeight = true;
        titleVlg.childForceExpandWidth = true;
        titleVlg.childForceExpandHeight = false;

        CreateTMP("AppTitle", titleCol.transform, "Molecule AR", 38f, FontStyles.Bold, navy, TextAlignmentOptions.Left, 46f);
        CreateTMP("WelcomeSubtitle", titleCol.transform, "Discover the world of molecules.", 24f, FontStyles.Normal, mutedText, TextAlignmentOptions.Left, 34f);

        // Profile/Settings Icon (visual only)
        var profileGo = CreateUI("ProfileIcon", headerGo.transform);
        AddLayout(profileGo, 78f, 78f);
        var profileImg = profileGo.AddComponent<Image>();
        profileImg.sprite = circleSprite;
        profileImg.color = Color.white;
        AddShadow(profileGo, shadowColor, new Vector2(0f, -4f));
        var profileInner = CreateUI("AvatarDot", profileGo.transform);
        var pRect = profileInner.GetComponent<RectTransform>();
        pRect.sizeDelta = new Vector2(26f, 26f);
        pRect.anchoredPosition = new Vector2(0f, 8f);
        var pImg = profileInner.AddComponent<Image>();
        pImg.sprite = circleSprite;
        pImg.color = navy;
        var profileShoulders = CreateUI("AvatarBody", profileGo.transform);
        var psRect = profileShoulders.GetComponent<RectTransform>();
        psRect.sizeDelta = new Vector2(42f, 18f);
        psRect.anchoredPosition = new Vector2(0f, -15f);
        var psImg = profileShoulders.AddComponent<Image>();
        psImg.sprite = pillSprite;
        psImg.type = Image.Type.Sliced;
        psImg.color = navy;

        // --- SECTION 2: MAIN AR SCANNER CARD ---
        var scannerCard = CreateCard("MainARScannerCard", contentGo.transform, cardSprite, shadowColor, 548f);
        var scVlg = scannerCard.AddComponent<VerticalLayoutGroup>();
        scVlg.padding = new RectOffset(36, 36, 34, 34);
        scVlg.spacing = 20f;
        scVlg.childAlignment = TextAnchor.UpperCenter;
        scVlg.childControlWidth = true;
        scVlg.childControlHeight = true;
        scVlg.childForceExpandWidth = true;
        scVlg.childForceExpandHeight = false;

        var illusGo = CreateUI("MolecularIllustration", scannerCard.transform);
        AddLayout(illusGo, 210f);
        var illusBg = illusGo.AddComponent<Image>();
        illusBg.sprite = buttonSprite;
        illusBg.type = Image.Type.Sliced;
        illusBg.color = turquoiseSoft;
        BuildHeroMoleculeIllustration(illusGo.transform, circleSprite, navy, turquoise);

        CreateTMP("ScannerHeading", scannerCard.transform, "Explore in Augmented Reality", 34f, FontStyles.Bold, navy, TextAlignmentOptions.Left, 44f);
        CreateTMP("ScannerDescription", scannerCard.transform, "Point your camera at molecule cards to inspect interactive 3D structures, bonds, and audio guides.", 23f, FontStyles.Normal, mutedText, TextAlignmentOptions.Left, 66f);

        var startBtnGo = CreateUI("StartARScannerButton", scannerCard.transform);
        AddLayout(startBtnGo, 98f);
        var startBtnImg = startBtnGo.AddComponent<Image>();
        startBtnImg.sprite = buttonSprite;
        startBtnImg.type = Image.Type.Sliced;
        startBtnImg.color = turquoise;
        var startBtn = startBtnGo.AddComponent<Button>();
        startBtn.targetGraphic = startBtnImg;
        ConfigureButtonColors(startBtn, turquoise);
        var startLbl = CreateTMP("Label", startBtnGo.transform, "Start AR Scanner", 28f, FontStyles.Bold, Color.white, TextAlignmentOptions.Center, 98f);
        Stretch(startLbl.gameObject);

        // --- SECTION 3: EXPLORE SECTION ---
        CreateTMP("ExploreSectionTitle", contentGo.transform, "Explore", 28f, FontStyles.Bold, navy, TextAlignmentOptions.Left, 38f);

        var exploreRow = CreateUI("ExploreRow", contentGo.transform);
        AddLayout(exploreRow, 286f);
        var expHlg = exploreRow.AddComponent<HorizontalLayoutGroup>();
        expHlg.spacing = 24f;
        expHlg.childControlWidth = true;
        expHlg.childControlHeight = true;
        expHlg.childForceExpandWidth = true;
        expHlg.childForceExpandHeight = true;

        var libCard = CreateCard("MoleculeLibraryCard", exploreRow.transform, cardSprite, shadowColor, 286f);
        var libVlg = libCard.AddComponent<VerticalLayoutGroup>();
        libVlg.padding = new RectOffset(28, 28, 28, 28);
        libVlg.spacing = 14f;
        libVlg.childControlWidth = true;
        libVlg.childControlHeight = true;
        libVlg.childForceExpandWidth = true;
        libVlg.childForceExpandHeight = false;

        var libIconWrap = CreateUI("IconRow", libCard.transform);
        AddLayout(libIconWrap, 72f);
        var libIconBadge = CreateUI("AtomIcon", libIconWrap.transform);
        var libRect = libIconBadge.GetComponent<RectTransform>();
        libRect.anchorMin = new Vector2(0f, 0.5f);
        libRect.anchorMax = new Vector2(0f, 0.5f);
        libRect.pivot = new Vector2(0f, 0.5f);
        libRect.sizeDelta = new Vector2(72f, 72f);
        var libBadgeImg = libIconBadge.AddComponent<Image>();
        libBadgeImg.sprite = circleSprite;
        libBadgeImg.color = turquoiseSoft;
        AddMoleculeGlyph(libIconBadge.transform, circleSprite, turquoise, navy, 0.48f);

        CreateTMP("Title", libCard.transform, "Molecule Library", 25f, FontStyles.Bold, navy, TextAlignmentOptions.Left, 34f);
        CreateTMP("Description", libCard.transform, "Discover molecular structures and properties.", 21f, FontStyles.Normal, mutedText, TextAlignmentOptions.Left, 80f);

        var quizCard = CreateCard("ChemistryQuizCard", exploreRow.transform, cardSprite, shadowColor, 286f);
        var quizVlg = quizCard.AddComponent<VerticalLayoutGroup>();
        quizVlg.padding = new RectOffset(28, 28, 28, 28);
        quizVlg.spacing = 14f;
        quizVlg.childControlWidth = true;
        quizVlg.childControlHeight = true;
        quizVlg.childForceExpandWidth = true;
        quizVlg.childForceExpandHeight = false;

        var quizIconWrap = CreateUI("IconRow", quizCard.transform);
        AddLayout(quizIconWrap, 72f);
        var quizIconBadge = CreateUI("QuizIcon", quizIconWrap.transform);
        var qRect = quizIconBadge.GetComponent<RectTransform>();
        qRect.anchorMin = new Vector2(0f, 0.5f);
        qRect.anchorMax = new Vector2(0f, 0.5f);
        qRect.pivot = new Vector2(0f, 0.5f);
        qRect.sizeDelta = new Vector2(72f, 72f);
        var qBadgeImg = quizIconBadge.AddComponent<Image>();
        qBadgeImg.sprite = circleSprite;
        qBadgeImg.color = Hex("#EBF0F7");
        var qMark = CreateTMP("Glyph", quizIconBadge.transform, "?", 34f, FontStyles.Bold, navy, TextAlignmentOptions.Center, 72f);
        Stretch(qMark.gameObject);

        CreateTMP("Title", quizCard.transform, "Chemistry Quiz", 25f, FontStyles.Bold, navy, TextAlignmentOptions.Left, 34f);
        CreateTMP("Description", quizCard.transform, "Test your chemistry knowledge.", 21f, FontStyles.Normal, mutedText, TextAlignmentOptions.Left, 80f);

        // --- SECTION 4: LEARNING PROGRESS ---
        CreateTMP("ProgressSectionTitle", contentGo.transform, "Learning Progress", 28f, FontStyles.Bold, navy, TextAlignmentOptions.Left, 38f);

        var progCard = CreateCard("LearningProgressCard", contentGo.transform, cardSprite, shadowColor, 238f);
        var progVlg = progCard.AddComponent<VerticalLayoutGroup>();
        progVlg.padding = new RectOffset(32, 32, 28, 28);
        progVlg.spacing = 22f;
        progVlg.childControlWidth = true;
        progVlg.childControlHeight = true;
        progVlg.childForceExpandWidth = true;
        progVlg.childForceExpandHeight = false;

        var metricsRow = CreateUI("MetricsRow", progCard.transform);
        AddLayout(metricsRow, 110f);
        var mHlg = metricsRow.AddComponent<HorizontalLayoutGroup>();
        mHlg.spacing = 16f;
        mHlg.childControlWidth = true;
        mHlg.childControlHeight = true;
        mHlg.childForceExpandWidth = true;
        mHlg.childForceExpandHeight = true;

        var qVal = CreateMetricColumn("QuizzesCompleted", metricsRow.transform, "0", "Quizzes\nCompleted", navy, mutedText);
        var bVal = CreateMetricColumn("BestScore", metricsRow.transform, "--", "Best\nScore", navy, mutedText);
        var oVal = CreateMetricColumn("OverallProgress", metricsRow.transform, "0%", "Overall\nProgress", turquoise, mutedText);

        var trackGo = CreateUI("ProgressBarTrack", progCard.transform);
        AddLayout(trackGo, 18f);
        var trackImg = trackGo.AddComponent<Image>();
        trackImg.sprite = pillSprite;
        trackImg.type = Image.Type.Sliced;
        trackImg.color = Hex("#E6ECF5");

        var fillGo = CreateUI("ProgressBarFill", trackGo.transform);
        Stretch(fillGo);
        var fillImg = fillGo.AddComponent<Image>();
        fillImg.sprite = pillSprite;
        fillImg.type = Image.Type.Filled;
        fillImg.fillMethod = Image.FillMethod.Horizontal;
        fillImg.fillAmount = 0f;
        fillImg.color = turquoise;

        // --- SECTION 5: BOTTOM NAVIGATION ---
        var navBarGo = CreateUI("BottomNavigation", safeGo.transform);
        var navRect = navBarGo.GetComponent<RectTransform>();
        navRect.anchorMin = new Vector2(0f, 0f);
        navRect.anchorMax = new Vector2(1f, 0f);
        navRect.pivot = new Vector2(0.5f, 0f);
        navRect.sizeDelta = new Vector2(0f, 156f);
        navRect.anchoredPosition = Vector2.zero;
        var navBg = navBarGo.AddComponent<Image>();
        navBg.color = Color.white;
        AddShadow(navBarGo, shadowColor, new Vector2(0f, 4f));

        var navDiv = CreateUI("TopDivider", navBarGo.transform);
        var divRect = navDiv.GetComponent<RectTransform>();
        divRect.anchorMin = new Vector2(0f, 1f);
        divRect.anchorMax = new Vector2(1f, 1f);
        divRect.pivot = new Vector2(0.5f, 1f);
        divRect.sizeDelta = new Vector2(0f, 2f);
        navDiv.AddComponent<Image>().color = dividerColor;

        var navItemsRow = CreateUI("NavItems", navBarGo.transform);
        var nirRect = Stretch(navItemsRow);
        nirRect.offsetMin = new Vector2(20f, 14f);
        nirRect.offsetMax = new Vector2(-20f, -14f);
        var navHlg = navItemsRow.AddComponent<HorizontalLayoutGroup>();
        navHlg.spacing = 12f;
        navHlg.childControlWidth = true;
        navHlg.childControlHeight = true;
        navHlg.childForceExpandWidth = true;
        navHlg.childForceExpandHeight = true;

        CreateNavItem("NavHome", navItemsRow.transform, "Home", true, false, pillSprite, circleSprite, turquoise, navy, turquoiseSoft, placeholderText);
        var navScannerBtn = CreateNavItem("NavScanner", navItemsRow.transform, "Scanner", false, true, pillSprite, circleSprite, turquoise, navy, turquoiseSoft, mutedText);
        CreateNavItem("NavLibrary", navItemsRow.transform, "Library", false, false, pillSprite, circleSprite, turquoise, navy, turquoiseSoft, placeholderText);
        CreateNavItem("NavQuiz", navItemsRow.transform, "Quiz", false, false, pillSprite, circleSprite, turquoise, navy, turquoiseSoft, placeholderText);

        var so = new SerializedObject(homeCtrl);
        so.FindProperty("navigationController").objectReferenceValue = navCtrl;
        so.FindProperty("startArScannerButton").objectReferenceValue = startBtn;
        so.FindProperty("navScannerButton").objectReferenceValue = navScannerBtn;
        so.FindProperty("safeAreaRoot").objectReferenceValue = safeRect;
        so.FindProperty("quizzesCompletedValueText").objectReferenceValue = qVal;
        so.FindProperty("bestScoreValueText").objectReferenceValue = bVal;
        so.FindProperty("overallProgressValueText").objectReferenceValue = oVal;
        so.FindProperty("overallProgressFillBar").objectReferenceValue = fillImg;
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/HomeScene.unity");
        AssetDatabase.SaveAssets();
        Debug.Log("[HomeSceneBuilder] Built and saved Assets/Scenes/HomeScene.unity");
    }

    [MenuItem("Tools/Add Home Button To SampleScene")]
    public static void AddHomeButtonToSampleScene()
    {
        Scene activeScene = EditorSceneManager.GetActiveScene();
        if (activeScene.path != "Assets/Scenes/SampleScene.unity")
        {
            activeScene = EditorSceneManager.OpenScene("Assets/Scenes/SampleScene.unity", OpenSceneMode.Single);
        }

        GameObject existing = GameObject.Find("HomeNavigationCanvas");
        if (existing != null)
        {
            Object.DestroyImmediate(existing);
        }

        const string uiDir = "Assets/UI";
        if (!AssetDatabase.IsValidFolder(uiDir))
            AssetDatabase.CreateFolder("Assets", "UI");

        Sprite buttonSprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{uiDir}/HomeButtonRounded16.png")
            ?? CreateRoundedSpriteAsset($"{uiDir}/HomeButtonRounded16.png", 64, 16);
        Sprite homeIconSprite = CreateHomeIconSpriteAsset($"{uiDir}/HomeIcon.png", 64);

        Color navyOverlay = new Color(0.090f, 0.169f, 0.302f, 0.92f); // #172B4D
        Color turquoiseAccent = new Color(0.125f, 0.725f, 0.682f, 0.85f); // #20B9AE
        Color shadowColor = new Color(0.05f, 0.10f, 0.18f, 0.25f);

        var canvasGo = new GameObject("HomeNavigationCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 30;

        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        var navCtrl = canvasGo.AddComponent<SceneNavigationController>();
        var homeBtnCtrl = canvasGo.AddComponent<ArHomeButtonController>();

        var safeGo = CreateUI("SafeAreaRoot", canvasGo.transform);
        var safeRect = Stretch(safeGo);

        var btnGo = CreateUI("HomeButton", safeGo.transform);
        var btnRect = btnGo.GetComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(0f, 1f);
        btnRect.anchorMax = new Vector2(0f, 1f);
        btnRect.pivot = new Vector2(0f, 1f);
        btnRect.anchoredPosition = new Vector2(36f, -32f);
        btnRect.sizeDelta = new Vector2(104f, 104f);

        var btnImg = btnGo.AddComponent<Image>();
        btnImg.sprite = buttonSprite;
        btnImg.type = Image.Type.Sliced;
        btnImg.color = navyOverlay;

        var outline = btnGo.AddComponent<Outline>();
        outline.effectColor = turquoiseAccent;
        outline.effectDistance = new Vector2(2f, -2f);

        AddShadow(btnGo, shadowColor, new Vector2(0f, -4f));

        var btn = btnGo.AddComponent<Button>();
        btn.targetGraphic = btnImg;
        ConfigureButtonColors(btn, navyOverlay);

        var iconGo = CreateUI("HomeIcon", btnGo.transform);
        var iconRect = iconGo.GetComponent<RectTransform>();
        iconRect.anchorMin = new Vector2(0.5f, 0.5f);
        iconRect.anchorMax = new Vector2(0.5f, 0.5f);
        iconRect.pivot = new Vector2(0.5f, 0.5f);
        iconRect.sizeDelta = new Vector2(52f, 52f);
        iconRect.anchoredPosition = Vector2.zero;
        var iconImg = iconGo.AddComponent<Image>();
        iconImg.sprite = homeIconSprite;
        iconImg.color = Color.white;
        iconImg.preserveAspect = true;
        iconImg.raycastTarget = false;

        var so = new SerializedObject(homeBtnCtrl);
        so.FindProperty("navigationController").objectReferenceValue = navCtrl;
        so.FindProperty("homeButton").objectReferenceValue = btn;
        so.FindProperty("safeAreaRoot").objectReferenceValue = safeRect;
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.SaveScene(activeScene);
        AssetDatabase.SaveAssets();
        Debug.Log("[HomeSceneBuilder] Added HomeNavigationCanvas to " + activeScene.path);
    }

    private static Sprite CreateHomeIconSpriteAsset(string assetPath, int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        var pixels = new Color32[size * size];

        for (int y = 0; y < size; y++)
        {
            float ny = (y + 0.5f) / size; // 0 bottom -> 1 top
            for (int x = 0; x < size; x++)
            {
                float nx = (x + 0.5f) / size; // 0 left -> 1 right
                float dx = Mathf.Abs(nx - 0.5f);

                bool inRoof = ny >= 0.46f && ny <= 0.86f && dx <= (0.86f - ny) * 1.05f;
                bool inBody = ny >= 0.14f && ny <= 0.50f && dx <= 0.30f;
                bool inDoor = ny >= 0.14f && ny <= 0.34f && dx <= 0.09f;

                bool filled = (inRoof || inBody) && !inDoor;
                pixels[y * size + x] = filled ? new Color32(255, 255, 255, 255) : new Color32(255, 255, 255, 0);
            }
        }

        tex.SetPixels32(pixels);
        tex.Apply();

        File.WriteAllBytes(assetPath, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);

        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
        var importer = (TextureImporter)AssetImporter.GetAtPath(assetPath);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.filterMode = FilterMode.Bilinear;
        importer.SaveAndReimport();

        return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
    }

    private static GameObject CreateUI(string name, Transform parent)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go;
    }

    private static RectTransform Stretch(GameObject go)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        return rt;
    }

    private static LayoutElement AddLayout(GameObject go, float minHeight, float minWidth = -1f)
    {
        var le = go.AddComponent<LayoutElement>();
        le.minHeight = minHeight;
        le.preferredHeight = minHeight;
        if (minWidth > 0f)
        {
            le.minWidth = minWidth;
            le.preferredWidth = minWidth;
        }
        return le;
    }

    private static GameObject CreateCard(string name, Transform parent, Sprite sprite, Color shadowColor, float minHeight)
    {
        var go = CreateUI(name, parent);
        AddLayout(go, minHeight);
        var img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.type = Image.Type.Sliced;
        img.color = Color.white;
        AddShadow(go, shadowColor, new Vector2(0f, -6f));
        return go;
    }

    private static void AddShadow(GameObject go, Color color, Vector2 distance)
    {
        var s = go.AddComponent<Shadow>();
        s.effectColor = color;
        s.effectDistance = distance;
    }

    private static TMP_Text CreateTMP(string name, Transform parent, string text, float size, FontStyles style, Color color, TextAlignmentOptions align, float prefHeight)
    {
        var go = CreateUI(name, parent);
        if (prefHeight > 0f)
            AddLayout(go, prefHeight);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.fontStyle = style;
        tmp.color = color;
        tmp.alignment = align;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.overflowMode = TextOverflowModes.Ellipsis;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static TMP_Text CreateMetricColumn(string name, Transform parent, string initialVal, string label, Color valColor, Color lblColor)
    {
        var col = CreateUI(name, parent);
        var vlg = col.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 6f;
        vlg.childAlignment = TextAnchor.MiddleCenter;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        var valTmp = CreateTMP("Value", col.transform, initialVal, 34f, FontStyles.Bold, valColor, TextAlignmentOptions.Center, 42f);
        CreateTMP("Label", col.transform, label, 20f, FontStyles.Normal, lblColor, TextAlignmentOptions.Center, 54f);
        return valTmp;
    }

    private static Button CreateNavItem(string name, Transform parent, string label, bool selected, bool interactive, Sprite pill, Sprite circle, Color turquoise, Color navy, Color activeBg, Color muted)
    {
        var go = CreateUI(name, parent);
        var bg = go.AddComponent<Image>();
        bg.sprite = pill;
        bg.type = Image.Type.Sliced;
        bg.color = selected ? activeBg : new Color(1f, 1f, 1f, 0f);

        Button btn = null;
        if (interactive)
        {
            btn = go.AddComponent<Button>();
            btn.targetGraphic = bg;
            ConfigureButtonColors(btn, new Color(0.92f, 0.96f, 0.98f, 1f));
        }

        var vlg = go.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(8, 8, 14, 10);
        vlg.spacing = 8f;
        vlg.childAlignment = TextAnchor.MiddleCenter;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        var iconWrap = CreateUI("IconWrap", go.transform);
        AddLayout(iconWrap, 38f);
        var dot = CreateUI("Icon", iconWrap.transform);
        dot.GetComponent<RectTransform>().sizeDelta = new Vector2(28f, 28f);
        var dotImg = dot.AddComponent<Image>();
        dotImg.sprite = circle;
        dotImg.color = selected ? turquoise : (interactive ? navy : muted);
        dotImg.raycastTarget = false;

        CreateTMP("Label", go.transform, label, 21f, selected ? FontStyles.Bold : FontStyles.Normal, selected ? navy : (interactive ? navy : muted), TextAlignmentOptions.Center, 28f);
        return btn;
    }

    private static void BuildHeroMoleculeIllustration(Transform parent, Sprite circleSprite, Color navy, Color turquoise)
    {
        CreateBond(parent, new Vector2(-42f, 12f), new Vector2(105f, 10f), 26f, new Color(0.09f, 0.17f, 0.30f, 0.28f));
        CreateBond(parent, new Vector2(46f, 18f), new Vector2(105f, 10f), -28f, new Color(0.09f, 0.17f, 0.30f, 0.28f));
        CreateBond(parent, new Vector2(2f, -40f), new Vector2(10f, 86f), 0f, new Color(0.09f, 0.17f, 0.30f, 0.28f));

        CreateAtom(parent, "CenterAtom", Vector2.zero, 76f, navy, circleSprite);
        CreateAtom(parent, "AtomLeft", new Vector2(-88f, 34f), 46f, turquoise, circleSprite);
        CreateAtom(parent, "AtomRight", new Vector2(92f, 40f), 50f, turquoise, circleSprite);
        CreateAtom(parent, "AtomBottom", new Vector2(2f, -72f), 40f, Hex("#52D1C6"), circleSprite);
    }

    private static void AddMoleculeGlyph(Transform parent, Sprite circleSprite, Color primary, Color secondary, float scale)
    {
        var holder = CreateUI("GlyphHolder", parent);
        holder.GetComponent<RectTransform>().localScale = Vector3.one * scale;
        CreateBond(holder.transform, new Vector2(-18f, 8f), new Vector2(44f, 6f), 28f, secondary);
        CreateBond(holder.transform, new Vector2(18f, 8f), new Vector2(44f, 6f), -28f, secondary);
        CreateAtom(holder.transform, "C", Vector2.zero, 30f, primary, circleSprite);
        CreateAtom(holder.transform, "L", new Vector2(-34f, 18f), 20f, secondary, circleSprite);
        CreateAtom(holder.transform, "R", new Vector2(34f, 18f), 20f, secondary, circleSprite);
    }

    private static void CreateAtom(Transform parent, string name, Vector2 pos, float size, Color color, Sprite circle)
    {
        var go = CreateUI(name, parent);
        var rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(size, size);
        var img = go.AddComponent<Image>();
        img.sprite = circle;
        img.color = color;
        img.raycastTarget = false;
    }

    private static void CreateBond(Transform parent, Vector2 pos, Vector2 size, float angleDeg, Color color)
    {
        var go = CreateUI("Bond", parent);
        var rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
        rt.localRotation = Quaternion.Euler(0f, 0f, angleDeg);
        var img = go.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = false;
    }

    private static void ConfigureButtonColors(Button btn, Color baseColor)
    {
        btn.colors = new ColorBlock
        {
            normalColor = baseColor,
            highlightedColor = Color.Lerp(baseColor, Color.white, 0.14f),
            pressedColor = Color.Lerp(baseColor, Color.black, 0.16f),
            selectedColor = baseColor,
            disabledColor = new Color(baseColor.r, baseColor.g, baseColor.b, 0.45f),
            colorMultiplier = 1f,
            fadeDuration = 0.08f
        };
    }

    private static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color c);
        return c;
    }

    private static Sprite CreateRoundedSpriteAsset(string assetPath, int size, int radius)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float cx = Mathf.Clamp(x, radius, size - radius - 1);
                float cy = Mathf.Clamp(y, radius, size - radius - 1);
                float dist = Vector2.Distance(new Vector2(x, y), new Vector2(cx, cy));
                float alpha = Mathf.Clamp01(radius + 0.5f - dist);
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(alpha * 255f));
            }
        }
        tex.SetPixels32(pixels);
        tex.Apply();

        File.WriteAllBytes(assetPath, tex.EncodeToPNG());
        Object.DestroyImmediate(tex);

        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
        var importer = (TextureImporter)AssetImporter.GetAtPath(assetPath);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spriteBorder = new Vector4(radius, radius, radius, radius);
        importer.filterMode = FilterMode.Bilinear;
        importer.SaveAndReimport();

        return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
    }
}
