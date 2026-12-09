using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class LibraryAndHomeRedesignBuilder
{
    private const string LibraryDbPath = "Assets/Data/MoleculeLibraryDatabase.asset";
    private const string LibraryScenePath = "Assets/Scenes/LibraryScene.unity";
    private const string HomeScenePath = "Assets/Scenes/HomeScene.unity";

    [MenuItem("Tools/Build Library And Redesign HomeScene")]
    public static void BuildAll()
    {
        MoleculeLibraryDatabase db = BuildLibraryDatabase();
        BuildLibraryScene(db);
        RebuildHomeScene();
        AddLibrarySceneToBuildSettings();
        Debug.Log("[LibraryAndHomeRedesignBuilder] Built LibraryScene, redesigned HomeScene, and updated Build Settings.");
    }

    [MenuItem("Tools/Redesign Children HomeScene")]
    public static void RebuildHomeSceneMenu()
    {
        RebuildHomeScene();
        Debug.Log("[LibraryAndHomeRedesignBuilder] Rebuilt HomeScene with playful children's science UI.");
    }

    public static MoleculeLibraryDatabase BuildLibraryDatabase()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Data"))
            AssetDatabase.CreateFolder("Assets", "Data");

        if (AssetDatabase.LoadAssetAtPath<MoleculeLibraryDatabase>(LibraryDbPath) != null)
            AssetDatabase.DeleteAsset(LibraryDbPath);

        var db = ScriptableObject.CreateInstance<MoleculeLibraryDatabase>();
        AssetDatabase.CreateAsset(db, LibraryDbPath);

        Color teal = Hex("#20B9AE");
        Color navy = Hex("#172B4D");

        var list = new List<MoleculeEntry>();

        AddMolecule(db, list, "water", "Water", "H\u2082O",
            "Two hydrogen atoms bonded to one oxygen atom; essential for life.",
            "Water is a molecule made of two hydrogen atoms and one oxygen atom. It is essential for biological processes and covers most of Earth's surface.",
            "2 Hydrogen + 1 Oxygen (3 atoms total)",
            "• Molecular geometry: Bent (~104.5°)\n• Molar mass: ~18.02 g/mol\n• Polarity: Polar molecule\n• Bonding: Polar covalent O–H bonds",
            "• Oxygen has two lone pairs of electrons that give water its bent shape.\n• Hydrogen bonding between water molecules gives water a relatively high boiling point (100 °C at 1 atm).",
            teal);

        AddMolecule(db, list, "co2", "Carbon Dioxide", "CO\u2082",
            "A colorless gas used by plants during photosynthesis.",
            "Carbon dioxide is a colorless gas composed of one carbon atom double-bonded to two oxygen atoms. Plants use it during photosynthesis, and it is part of Earth's carbon cycle.",
            "1 Carbon + 2 Oxygen (3 atoms total)",
            "• Molecular geometry: Linear (180°)\n• Molar mass: ~44.01 g/mol\n• Polarity: Nonpolar overall\n• Bonding: Two C=O double covalent bonds",
            "• Although each C=O bond is polar, the symmetrical linear shape causes the bond dipoles to cancel.\n• Carbon in CO\u2082 has sp hybridization.",
            navy);

        AddMolecule(db, list, "methane", "Methane", "CH\u2084",
            "The simplest hydrocarbon and main component of natural gas.",
            "Methane is a simple hydrocarbon and a major component of natural gas. It is used as a fuel and is an important greenhouse gas in Earth's atmosphere.",
            "1 Carbon + 4 Hydrogen (5 atoms total)",
            "• Molecular geometry: Tetrahedral (109.5°)\n• Molar mass: ~16.04 g/mol\n• Polarity: Nonpolar\n• Bonding: Four single covalent C–H bonds",
            "• Carbon in methane has sp\u00b3 hybridization with no lone electron pairs.\n• Complete combustion of methane produces carbon dioxide (CO\u2082) and water (H\u2082O).",
            teal);

        AddMolecule(db, list, "ghb", "GHB", "C\u2084H\u2088O\u2083",
            "Gamma-hydroxybutyric acid; a 4-carbon organic compound.",
            "GHB (gamma-hydroxybutyric acid) is an organic chemical compound containing carbon, hydrogen, and oxygen atoms.",
            "4 Carbon + 8 Hydrogen + 3 Oxygen (15 atoms total)",
            "• Chemical class: Hydroxy carboxylic acid\n• Functional groups: Hydroxyl (–OH) and carboxylic acid (–COOH)\n• Molar mass: ~104.10 g/mol",
            "• Contains a 4-carbon chain with a hydroxyl group at the gamma position relative to the carboxylic acid group.\n• Carbon-to-oxygen atomic ratio is 4 : 3.",
            navy);

        db.SetMolecules(list);
        EditorUtility.SetDirty(db);
        AssetDatabase.SaveAssets();
        return db;
    }

    private static void AddMolecule(
        MoleculeLibraryDatabase db,
        List<MoleculeEntry> list,
        string id, string name, string formula,
        string shortDesc, string fullDesc, string comp, string props, string facts, Color accent)
    {
        var entry = ScriptableObject.CreateInstance<MoleculeEntry>();
        entry.name = $"Molecule_{id}";
        entry.Initialize(id, name, formula, shortDesc, fullDesc, comp, props, facts, accent);
        AssetDatabase.AddObjectToAsset(entry, db);
        list.Add(entry);
    }

    public static void BuildLibraryScene(MoleculeLibraryDatabase db)
    {
        Sprite cardSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/HomeCardRounded20.png");
        Sprite btnSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/HomeButtonRounded16.png");
        Sprite pillSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/HomePill12.png");

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Color bgLight = Hex("#F4F7FB");
        Color navy = Hex("#172B4D");
        Color turquoise = Hex("#20B9AE");
        Color muted = Hex("#5E6C84");
        Color border = Hex("#E2E8F0");

        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = bgLight;
        camGo.AddComponent<AudioListener>();

        var esGo = new GameObject("EventSystem");
        esGo.AddComponent<EventSystem>();
        var inputModule = esGo.AddComponent<InputSystemUIInputModule>();
        var defaultActions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(
            "Packages/com.unity.inputsystem/InputSystem/Runtime/Plugins/PlayerInput/DefaultInputActions.inputactions");
        if (defaultActions != null)
            inputModule.actionsAsset = defaultActions;

        var ctrlGo = new GameObject("LibraryController");
        var navCtrl = ctrlGo.AddComponent<SceneNavigationController>();
        var uiCtrl = ctrlGo.AddComponent<LibraryUIController>();

        var canvasGo = new GameObject("LibraryCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        var bgGo = CreateUI("Background", canvasGo.transform);
        Stretch(bgGo);
        var bgImg = bgGo.AddComponent<Image>();
        bgImg.color = bgLight;
        bgImg.raycastTarget = false;

        var safeGo = CreateUI("SafeAreaRoot", canvasGo.transform);
        var safeRect = Stretch(safeGo);

        // --- LIST PANEL ---
        var listPanel = CreateUI("ListPanel", safeGo.transform);
        Stretch(listPanel);
        var lpVlg = listPanel.AddComponent<VerticalLayoutGroup>();
        lpVlg.padding = new RectOffset(44, 44, 36, 36);
        lpVlg.spacing = 22f;
        lpVlg.childControlWidth = true;
        lpVlg.childControlHeight = true;
        lpVlg.childForceExpandWidth = true;
        lpVlg.childForceExpandHeight = false;

        var topBar = CreateUI("TopBar", listPanel.transform);
        AddLayout(topBar, 76f);
        var backHomeBtn = CreateButton("BackToHomeButton", topBar.transform, "\u2190 Home", pillSprite, Color.white, navy, 22f, new Vector2(168f, 70f), border);
        var bhRt = backHomeBtn.GetComponent<RectTransform>();
        bhRt.anchorMin = new Vector2(0f, 0.5f);
        bhRt.anchorMax = new Vector2(0f, 0.5f);
        bhRt.pivot = new Vector2(0f, 0.5f);

        CreateTMP("Title", listPanel.transform, "Molecule Library", 42f, FontStyles.Bold, navy, TextAlignmentOptions.Left, 52f);
        CreateTMP("Subtitle", listPanel.transform, "Explore the molecules around you.", 24f, FontStyles.Normal, muted, TextAlignmentOptions.Left, 34f);

        // Search Input Field
        var searchGo = CreateUI("SearchInput", listPanel.transform);
        AddLayout(searchGo, 88f);
        var searchImg = searchGo.AddComponent<Image>();
        searchImg.sprite = pillSprite;
        searchImg.type = Image.Type.Sliced;
        searchImg.color = Color.white;
        var sOut = searchGo.AddComponent<Outline>();
        sOut.effectColor = border;
        sOut.effectDistance = new Vector2(1.5f, -1.5f);

        var textArea = CreateUI("TextArea", searchGo.transform);
        var taRt = Stretch(textArea);
        taRt.offsetMin = new Vector2(28f, 12f);
        taRt.offsetMax = new Vector2(-28f, -12f);
        textArea.AddComponent<RectMask2D>();

        var placeholder = CreateTMP("Placeholder", textArea.transform, "Search by name or formula (e.g. Water, CO2)...", 22f, FontStyles.Normal, Hex("#8993A4"), TextAlignmentOptions.Left, 0f);
        Stretch(placeholder.gameObject);
        var inputTxt = CreateTMP("Text", textArea.transform, "", 23f, FontStyles.Normal, navy, TextAlignmentOptions.Left, 0f);
        Stretch(inputTxt.gameObject);

        var searchField = searchGo.AddComponent<TMP_InputField>();
        searchField.textViewport = taRt;
        searchField.textComponent = inputTxt;
        searchField.placeholder = placeholder;

        // Scrollable Cards Container
        var scrollGo = CreateUI("ListScrollView", listPanel.transform);
        scrollGo.AddComponent<LayoutElement>().flexibleHeight = 1f;
        var sr = scrollGo.AddComponent<ScrollRect>();
        sr.horizontal = false; sr.vertical = true;
        var vpGo = CreateUI("Viewport", scrollGo.transform);
        var vpRt = Stretch(vpGo);
        vpGo.AddComponent<RectMask2D>();
        vpGo.AddComponent<Image>().color = new Color(1f, 1f, 1f, 0.001f);

        var cardsContainer = CreateUI("CardsContainer", vpGo.transform);
        var ccRt = cardsContainer.GetComponent<RectTransform>();
        ccRt.anchorMin = new Vector2(0f, 1f);
        ccRt.anchorMax = new Vector2(1f, 1f);
        ccRt.pivot = new Vector2(0.5f, 1f);
        var ccVlg = cardsContainer.AddComponent<VerticalLayoutGroup>();
        ccVlg.spacing = 18f;
        ccVlg.childControlWidth = true;
        ccVlg.childControlHeight = true;
        ccVlg.childForceExpandWidth = true;
        ccVlg.childForceExpandHeight = false;
        cardsContainer.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        sr.viewport = vpRt;
        sr.content = ccRt;

        var emptyTxt = CreateTMP("EmptyState", listPanel.transform, "No molecules match your search.", 24f, FontStyles.Normal, muted, TextAlignmentOptions.Center, 44f);
        emptyTxt.gameObject.SetActive(false);

        // --- DETAIL PANEL ---
        var detailPanel = CreateUI("DetailPanel", safeGo.transform);
        Stretch(detailPanel);
        var dpVlg = detailPanel.AddComponent<VerticalLayoutGroup>();
        dpVlg.padding = new RectOffset(44, 44, 36, 36);
        dpVlg.spacing = 20f;
        dpVlg.childControlWidth = true;
        dpVlg.childControlHeight = true;
        dpVlg.childForceExpandWidth = true;
        dpVlg.childForceExpandHeight = false;

        var dTop = CreateUI("DetailTopBar", detailPanel.transform);
        AddLayout(dTop, 76f);
        var backListBtn = CreateButton("BackToListButton", dTop.transform, "\u2190 Library", pillSprite, Color.white, navy, 22f, new Vector2(180f, 70f), border);
        var blRt = backListBtn.GetComponent<RectTransform>();
        blRt.anchorMin = new Vector2(0f, 0.5f);
        blRt.anchorMax = new Vector2(0f, 0.5f);
        blRt.pivot = new Vector2(0f, 0.5f);

        var dScrollGo = CreateUI("DetailScrollView", detailPanel.transform);
        dScrollGo.AddComponent<LayoutElement>().flexibleHeight = 1f;
        var dSr = dScrollGo.AddComponent<ScrollRect>();
        dSr.horizontal = false; dSr.vertical = true;
        var dVpGo = CreateUI("Viewport", dScrollGo.transform);
        var dVpRt = Stretch(dVpGo);
        dVpGo.AddComponent<RectMask2D>();
        dVpGo.AddComponent<Image>().color = new Color(1f, 1f, 1f, 0.001f);

        var dContent = CreateUI("DetailContent", dVpGo.transform);
        var dcRt = dContent.GetComponent<RectTransform>();
        dcRt.anchorMin = new Vector2(0f, 1f);
        dcRt.anchorMax = new Vector2(1f, 1f);
        dcRt.pivot = new Vector2(0.5f, 1f);
        var dcVlg = dContent.AddComponent<VerticalLayoutGroup>();
        dcVlg.spacing = 20f;
        dcVlg.padding = new RectOffset(0, 0, 4, 24);
        dcVlg.childControlWidth = true;
        dcVlg.childControlHeight = true;
        dcVlg.childForceExpandWidth = true;
        dcVlg.childForceExpandHeight = false;
        dContent.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        dSr.viewport = dVpRt;
        dSr.content = dcRt;

        var dName = CreateTMP("MoleculeName", dContent.transform, "Water", 44f, FontStyles.Bold, navy, TextAlignmentOptions.Left, 54f);
        var dFormula = CreateTMP("MoleculeFormula", dContent.transform, "H\u2082O", 34f, FontStyles.Bold, turquoise, TextAlignmentOptions.Left, 44f);

        var dDesc = CreateDetailSection(dContent.transform, "DESCRIPTION", cardSprite, border, navy, muted);
        var dComp = CreateDetailSection(dContent.transform, "COMPOSITION", cardSprite, border, navy, muted);
        var dProps = CreateDetailSection(dContent.transform, "IMPORTANT PROPERTIES", cardSprite, border, navy, muted);
        var dFacts = CreateDetailSection(dContent.transform, "INTERESTING FACTS", cardSprite, border, navy, muted);

        uiCtrl.Configure(
            db, navCtrl, safeRect, listPanel, detailPanel,
            backHomeBtn, searchField, cardsContainer.transform, emptyTxt,
            backListBtn, dName, dFormula, dDesc, dComp, dProps, dFacts, dSr,
            cardSprite, pillSprite);

        detailPanel.SetActive(false);

        EditorSceneManager.SaveScene(scene, LibraryScenePath);
        AssetDatabase.SaveAssets();
    }

    private static TMP_Text CreateDetailSection(Transform parent, string heading, Sprite cardSprite, Color border, Color navy, Color bodyColor)
    {
        var card = CreateUI($"Section_{heading}", parent);
        var bg = card.AddComponent<Image>();
        bg.sprite = cardSprite;
        bg.type = Image.Type.Sliced;
        bg.color = Color.white;
        var outl = card.AddComponent<Outline>();
        outl.effectColor = border;
        outl.effectDistance = new Vector2(1.5f, -1.5f);

        var vlg = card.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(28, 28, 22, 22);
        vlg.spacing = 10f;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        CreateTMP("Heading", card.transform, heading, 16f, FontStyles.Bold, Hex("#20B9AE"), TextAlignmentOptions.Left, 24f);
        return CreateTMP("Body", card.transform, "", 23f, FontStyles.Normal, navy, TextAlignmentOptions.Left, 0f);
    }

    public static void RebuildHomeScene()
    {
        Sprite cardSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/HomeCardRounded20.png");
        Sprite btnSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/HomeButtonRounded16.png");
        Sprite circleSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/HomeCircle.png");
        Sprite pillSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/HomePill12.png");

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Color bgLight = Hex("#F7F9FF");
        Color turquoise = Hex("#35C6B2");
        Color yellow = Hex("#FFCB57");
        Color coral = Hex("#FF8A76");
        Color lavender = Hex("#8D83E8");
        Color skyBlue = Hex("#67A9F5");
        Color mainText = Hex("#24324B");
        Color secondaryText = Hex("#7B879C");
        Color border = Hex("#E5EAF5");

        Color turquoiseSoft = new Color(turquoise.r, turquoise.g, turquoise.b, 0.14f);
        Color skySoft = new Color(skyBlue.r, skyBlue.g, skyBlue.b, 0.14f);
        Color lavenderSoft = new Color(lavender.r, lavender.g, lavender.b, 0.14f);
        Color yellowSoft = new Color(yellow.r, yellow.g, yellow.b, 0.22f);

        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = bgLight;
        camGo.AddComponent<AudioListener>();

        var esGo = new GameObject("EventSystem");
        esGo.AddComponent<EventSystem>();
        var inputModule = esGo.AddComponent<InputSystemUIInputModule>();
        var defaultActions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(
            "Packages/com.unity.inputsystem/InputSystem/Runtime/Plugins/PlayerInput/DefaultInputActions.inputactions");
        if (defaultActions != null)
            inputModule.actionsAsset = defaultActions;

        var ctrlGo = new GameObject("HomeController");
        var navCtrl = ctrlGo.AddComponent<SceneNavigationController>();
        var homeCtrl = ctrlGo.AddComponent<HomeSceneController>();

        var canvasGo = new GameObject("HomeCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.0f; // Match Width prevents horizontal clipping on narrow portrait phones

        // Edge-to-edge background outside SafeAreaRoot
        var bgGo = CreateUI("Background", canvasGo.transform);
        Stretch(bgGo);
        var bgImg = bgGo.AddComponent<Image>();
        bgImg.color = bgLight;
        bgImg.raycastTarget = false;

        var safeGo = CreateUI("SafeAreaRoot", canvasGo.transform);
        var safeRect = Stretch(safeGo);

        // MainScrollView occupies all space above BottomNavigation (136px)
        var scrollGo = CreateUI("MainScrollView", safeGo.transform);
        var sRt = scrollGo.GetComponent<RectTransform>();
        sRt.anchorMin = Vector2.zero;
        sRt.anchorMax = Vector2.one;
        sRt.offsetMin = new Vector2(0f, 136f);
        sRt.offsetMax = Vector2.zero;
        var sr = scrollGo.AddComponent<ScrollRect>();
        sr.horizontal = false;
        sr.vertical = true;
        sr.movementType = ScrollRect.MovementType.Clamped;

        var vpGo = CreateUI("Viewport", scrollGo.transform);
        var vpRt = Stretch(vpGo);
        vpGo.AddComponent<RectMask2D>();
        vpGo.AddComponent<Image>().color = new Color(1f, 1f, 1f, 0.001f);

        var contentGo = CreateUI("Content", vpGo.transform);
        var cRt = contentGo.GetComponent<RectTransform>();
        cRt.anchorMin = new Vector2(0f, 1f);
        cRt.anchorMax = new Vector2(1f, 1f);
        cRt.pivot = new Vector2(0.5f, 1f);
        cRt.offsetMin = Vector2.zero;
        cRt.offsetMax = Vector2.zero;
        cRt.sizeDelta = Vector2.zero;

        var vlg = contentGo.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(36, 36, 28, 36);
        vlg.spacing = 24f;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;
        contentGo.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        sr.viewport = vpRt;
        sr.content = cRt;

        // 1. Header
        var headerGo = CreateUI("Header", contentGo.transform);
        var hHlg = headerGo.AddComponent<HorizontalLayoutGroup>();
        hHlg.spacing = 16f;
        hHlg.childAlignment = TextAnchor.MiddleLeft;
        hHlg.childControlWidth = true;
        hHlg.childControlHeight = true;
        hHlg.childForceExpandWidth = false;
        hHlg.childForceExpandHeight = false;

        var logoBadge = CreateUI("LogoBadge", headerGo.transform);
        AddLayout(logoBadge, 76f, 76f);
        var logoImg = logoBadge.AddComponent<Image>();
        logoImg.sprite = circleSprite;
        logoImg.color = turquoiseSoft;
        BuildMiniAtomCluster(logoBadge.transform, circleSprite, turquoise, yellow, lavender);

        var titleCol = CreateUI("TitleColumn", headerGo.transform);
        titleCol.AddComponent<LayoutElement>().flexibleWidth = 1f;
        var tVlg = titleCol.AddComponent<VerticalLayoutGroup>();
        tVlg.spacing = 4f;
        tVlg.childControlWidth = true;
        tVlg.childControlHeight = true;
        tVlg.childForceExpandWidth = true;
        tVlg.childForceExpandHeight = false;
        CreateTMP("AppTitle", titleCol.transform, "Molecule AR", 34f, FontStyles.Bold, mainText, TextAlignmentOptions.Left, 0f);
        CreateTMP("WelcomeSubtitle", titleCol.transform, "Hi, Young Scientist! Let's explore atoms.", 20f, FontStyles.Normal, secondaryText, TextAlignmentOptions.Left, 0f);

        var profGo = CreateUI("ProfileBadge", headerGo.transform);
        AddLayout(profGo, 60f, 60f);
        var profImg = profGo.AddComponent<Image>();
        profImg.sprite = circleSprite;
        profImg.color = Color.white;
        var pOut = profGo.AddComponent<Outline>();
        pOut.effectColor = skyBlue;
        pOut.effectDistance = new Vector2(2f, -2f);
        CreateTMP("Initials", profGo.transform, "HI", 19f, FontStyles.Bold, mainText, TextAlignmentOptions.Center, 60f);

        // 2. AR Scanner Hero Section
        var heroCard = CreateUI("MainARScannerCard", contentGo.transform);
        var heroImg = heroCard.AddComponent<Image>();
        heroImg.sprite = cardSprite;
        heroImg.type = Image.Type.Sliced;
        heroImg.color = Color.white;
        var heroOut = heroCard.AddComponent<Outline>();
        heroOut.effectColor = border;
        heroOut.effectDistance = new Vector2(1.5f, -1.5f);

        var heroVlg = heroCard.AddComponent<VerticalLayoutGroup>();
        heroVlg.padding = new RectOffset(28, 28, 26, 28);
        heroVlg.spacing = 16f;
        heroVlg.childControlWidth = true;
        heroVlg.childControlHeight = true;
        heroVlg.childForceExpandWidth = true;
        heroVlg.childForceExpandHeight = false;

        var illusGo = CreateUI("MolecularIllustration", heroCard.transform);
        AddLayout(illusGo, 190f);
        var illusBg = illusGo.AddComponent<Image>();
        illusBg.sprite = btnSprite;
        illusBg.type = Image.Type.Sliced;
        illusBg.color = skySoft;
        BuildPlayfulMoleculeIllustration(illusGo.transform, circleSprite, turquoise, yellow, coral, skyBlue, mainText);

        CreateTMP("ScannerHeading", heroCard.transform, "Scan & Explore in 3D!", 30f, FontStyles.Bold, mainText, TextAlignmentOptions.Left, 0f);
        CreateTMP("ScannerDescription", heroCard.transform, "Point your camera at a molecule card to spin, zoom, and hear fun science facts.", 20f, FontStyles.Normal, secondaryText, TextAlignmentOptions.Left, 0f);

        var startBtn = CreateButton("StartARScannerButton", heroCard.transform, "Start AR Scanner", btnSprite, turquoise, Color.white, 24f, new Vector2(0f, 84f), turquoise);
        AddLayout(startBtn.gameObject, 84f);

        // 3. Explore Section
        CreateTMP("ExploreSectionTitle", contentGo.transform, "Explore & Learn", 25f, FontStyles.Bold, mainText, TextAlignmentOptions.Left, 0f);

        var expRow = CreateUI("ExploreRow", contentGo.transform);
        var expHlg = expRow.AddComponent<HorizontalLayoutGroup>();
        expHlg.spacing = 18f;
        expHlg.childControlWidth = true;
        expHlg.childControlHeight = true;
        expHlg.childForceExpandWidth = true;
        expHlg.childForceExpandHeight = true;

        var libBtn = CreatePlayfulExploreCard("MoleculeLibraryCard", expRow.transform, "H<sub>2</sub>O", "Molecule Library", "Meet Water, CO<sub>2</sub>, Methane & GHB.", "Explore \u2192",
            cardSprite, pillSprite, skyBlue, skySoft, mainText, secondaryText, border);
        var quizBtn = CreatePlayfulExploreCard("ChemistryQuizCard", expRow.transform, "?", "Chemistry Quiz", "Play 30 fun science questions!", "Play \u2192",
            cardSprite, pillSprite, lavender, lavenderSoft, mainText, secondaryText, border);

        // 4. Learning Progress Section
        CreateTMP("ProgressSectionTitle", contentGo.transform, "Your Science Journey", 25f, FontStyles.Bold, mainText, TextAlignmentOptions.Left, 0f);

        var progCard = CreateUI("LearningProgressCard", contentGo.transform);
        var pCardImg = progCard.AddComponent<Image>();
        pCardImg.sprite = cardSprite;
        pCardImg.type = Image.Type.Sliced;
        pCardImg.color = Color.white;
        var pCardOut = progCard.AddComponent<Outline>();
        pCardOut.effectColor = border;
        pCardOut.effectDistance = new Vector2(1.5f, -1.5f);

        var pVlg = progCard.AddComponent<VerticalLayoutGroup>();
        pVlg.padding = new RectOffset(24, 24, 22, 22);
        pVlg.spacing = 16f;
        pVlg.childControlWidth = true;
        pVlg.childControlHeight = true;
        pVlg.childForceExpandWidth = true;
        pVlg.childForceExpandHeight = false;

        var mRow = CreateUI("MetricsRow", progCard.transform);
        var mHlg = mRow.AddComponent<HorizontalLayoutGroup>();
        mHlg.spacing = 10f;
        mHlg.childControlWidth = true;
        mHlg.childControlHeight = true;
        mHlg.childForceExpandWidth = true;
        mHlg.childForceExpandHeight = false;

        var qVal = CreateMetric("QuizzesCompleted", mRow.transform, "0", "Quizzes\nCompleted", turquoise, secondaryText);
        var bVal = CreateMetric("BestScore", mRow.transform, "--", "Best\nScore", lavender, secondaryText);
        var oVal = CreateMetric("OverallProgress", mRow.transform, "0%", "Overall\nProgress", coral, secondaryText);

        var trackGo = CreateUI("ProgressBarTrack", progCard.transform);
        AddLayout(trackGo, 14f);
        var trImg = trackGo.AddComponent<Image>();
        trImg.sprite = pillSprite;
        trImg.type = Image.Type.Sliced;
        trImg.color = yellowSoft;

        var fillGo = CreateUI("ProgressBarFill", trackGo.transform);
        Stretch(fillGo);
        var fillImg = fillGo.AddComponent<Image>();
        fillImg.sprite = pillSprite;
        fillImg.type = Image.Type.Filled;
        fillImg.fillMethod = Image.FillMethod.Horizontal;
        fillImg.fillAmount = 0f;
        fillImg.color = yellow;

        // 5. Bottom Navigation (fixed at bottom of SafeAreaRoot)
        var navBar = CreateUI("BottomNavigation", safeGo.transform);
        var nRt = navBar.GetComponent<RectTransform>();
        nRt.anchorMin = new Vector2(0f, 0f);
        nRt.anchorMax = new Vector2(1f, 0f);
        nRt.pivot = new Vector2(0.5f, 0f);
        nRt.sizeDelta = new Vector2(0f, 136f);
        nRt.anchoredPosition = Vector2.zero;
        navBar.AddComponent<Image>().color = Color.white;

        var div = CreateUI("Divider", navBar.transform);
        var dRt = div.GetComponent<RectTransform>();
        dRt.anchorMin = new Vector2(0f, 1f);
        dRt.anchorMax = new Vector2(1f, 1f);
        dRt.pivot = new Vector2(0.5f, 1f);
        dRt.sizeDelta = new Vector2(0f, 2f);
        div.AddComponent<Image>().color = border;

        var navItems = CreateUI("NavItems", navBar.transform);
        var niRt = Stretch(navItems);
        niRt.offsetMin = new Vector2(16f, 10f);
        niRt.offsetMax = new Vector2(-16f, -10f);
        var nHlg = navItems.AddComponent<HorizontalLayoutGroup>();
        nHlg.spacing = 8f;
        nHlg.childControlWidth = true;
        nHlg.childControlHeight = true;
        nHlg.childForceExpandWidth = true;
        nHlg.childForceExpandHeight = true;

        CreateNavBtn("NavHome", navItems.transform, "Home", true, false, pillSprite, circleSprite, turquoise, mainText, turquoiseSoft, secondaryText);
        var navScanBtn = CreateNavBtn("NavScanner", navItems.transform, "Scanner", false, true, pillSprite, circleSprite, skyBlue, mainText, turquoiseSoft, secondaryText);
        var navLibBtn = CreateNavBtn("NavLibrary", navItems.transform, "Library", false, true, pillSprite, circleSprite, yellow, mainText, turquoiseSoft, secondaryText);
        var navQuizBtn = CreateNavBtn("NavQuiz", navItems.transform, "Quiz", false, true, pillSprite, circleSprite, lavender, mainText, turquoiseSoft, secondaryText);

        var so = new SerializedObject(homeCtrl);
        so.FindProperty("navigationController").objectReferenceValue = navCtrl;
        so.FindProperty("startArScannerButton").objectReferenceValue = startBtn;
        so.FindProperty("navScannerButton").objectReferenceValue = navScanBtn;
        so.FindProperty("moleculeLibraryCardButton").objectReferenceValue = libBtn;
        so.FindProperty("navLibraryButton").objectReferenceValue = navLibBtn;
        so.FindProperty("chemistryQuizCardButton").objectReferenceValue = quizBtn;
        so.FindProperty("navQuizButton").objectReferenceValue = navQuizBtn;
        so.FindProperty("safeAreaRoot").objectReferenceValue = safeRect;
        so.FindProperty("scrollContentRect").objectReferenceValue = cRt;
        so.FindProperty("quizzesCompletedValueText").objectReferenceValue = qVal;
        so.FindProperty("bestScoreValueText").objectReferenceValue = bVal;
        so.FindProperty("overallProgressValueText").objectReferenceValue = oVal;
        so.FindProperty("overallProgressFillBar").objectReferenceValue = fillImg;
        so.ApplyModifiedPropertiesWithoutUndo();

        EditorSceneManager.SaveScene(scene, HomeScenePath);
        AssetDatabase.SaveAssets();
    }

    private static Button CreatePlayfulExploreCard(
        string name, Transform parent, string badgeText, string title, string desc, string ctaText,
        Sprite cardSprite, Sprite pillSprite, Color accent, Color accentSoft, Color mainText, Color secondaryText, Color border)
    {
        var go = CreateUI(name, parent);
        var bg = go.AddComponent<Image>();
        bg.sprite = cardSprite;
        bg.type = Image.Type.Sliced;
        bg.color = Color.white;
        var outl = go.AddComponent<Outline>();
        outl.effectColor = border;
        outl.effectDistance = new Vector2(1.5f, -1.5f);
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = bg;

        var vlg = go.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(22, 22, 22, 22);
        vlg.spacing = 10f;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        var pillWrap = CreateUI("BadgeRow", go.transform);
        AddLayout(pillWrap, 54f);
        var pill = CreateUI("Badge", pillWrap.transform);
        var pRt = pill.GetComponent<RectTransform>();
        pRt.anchorMin = new Vector2(0f, 0.5f);
        pRt.anchorMax = new Vector2(0f, 0.5f);
        pRt.pivot = new Vector2(0f, 0.5f);
        pRt.sizeDelta = new Vector2(96f, 50f);
        var pImg = pill.AddComponent<Image>();
        pImg.sprite = pillSprite;
        pImg.type = Image.Type.Sliced;
        pImg.color = accentSoft;
        var pTxt = CreateTMP("Text", pill.transform, badgeText, 22f, FontStyles.Bold, accent, TextAlignmentOptions.Center, 50f);
        Stretch(pTxt.gameObject);

        CreateTMP("Title", go.transform, title, 23f, FontStyles.Bold, mainText, TextAlignmentOptions.Left, 0f);
        CreateTMP("Description", go.transform, desc, 18f, FontStyles.Normal, secondaryText, TextAlignmentOptions.Left, 0f);
        CreateTMP("ActionHint", go.transform, ctaText, 19f, FontStyles.Bold, accent, TextAlignmentOptions.Left, 0f);
        return btn;
    }

    private static void BuildMiniAtomCluster(Transform parent, Sprite circle, Color teal, Color yellow, Color lavender)
    {
        CreateAtom(parent, "Center", Vector2.zero, 26f, teal, circle);
        CreateAtom(parent, "TopRight", new Vector2(16f, 14f), 14f, yellow, circle);
        CreateAtom(parent, "BottomLeft", new Vector2(-16f, -14f), 14f, lavender, circle);
    }

    private static void BuildPlayfulMoleculeIllustration(
        Transform parent, Sprite circleSprite, Color turquoise, Color yellow, Color coral, Color skyBlue, Color mainText)
    {
        // Friendly 3D-styled Water/Methane-inspired cluster with specular highlights
        Color bondColor = new Color(mainText.r, mainText.g, mainText.b, 0.22f);
        CreateBond(parent, new Vector2(-56f, 22f), new Vector2(110f, 10f), -22f, bondColor);
        CreateBond(parent, new Vector2(56f, 22f), new Vector2(110f, 10f), 22f, bondColor);
        CreateBond(parent, new Vector2(0f, -38f), new Vector2(10f, 82f), 0f, bondColor);

        CreateShadedAtom(parent, "CenterAtom", Vector2.zero, 72f, turquoise, circleSprite);
        CreateShadedAtom(parent, "LeftAtom", new Vector2(-106f, 40f), 46f, yellow, circleSprite);
        CreateShadedAtom(parent, "RightAtom", new Vector2(106f, 40f), 46f, coral, circleSprite);
        CreateShadedAtom(parent, "BottomAtom", new Vector2(0f, -66f), 40f, skyBlue, circleSprite);
    }

    private static void CreateShadedAtom(Transform parent, string name, Vector2 pos, float size, Color color, Sprite circle)
    {
        var go = CreateUI(name, parent);
        var rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(size, size);
        var img = go.AddComponent<Image>();
        img.sprite = circle;
        img.color = color;
        img.raycastTarget = false;

        var hi = CreateUI("Highlight", go.transform);
        var hRt = hi.GetComponent<RectTransform>();
        hRt.anchoredPosition = new Vector2(-size * 0.18f, size * 0.18f);
        hRt.sizeDelta = new Vector2(size * 0.26f, size * 0.26f);
        var hImg = hi.AddComponent<Image>();
        hImg.sprite = circle;
        hImg.color = new Color(1f, 1f, 1f, 0.45f);
        hImg.raycastTarget = false;
    }

    public static void AddLibrarySceneToBuildSettings()
    {
        var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        if (!list.Exists(s => s.path == LibraryScenePath))
        {
            list.Add(new EditorBuildSettingsScene(LibraryScenePath, true));
            EditorBuildSettings.scenes = list.ToArray();
        }
    }

    private static Button CreateExploreCard(string name, Transform parent, string badgeText, string title, string desc,
        Sprite cardSprite, Sprite pillSprite, Color badgeBg, Color navy, Color muted, Color border)
    {
        var go = CreateUI(name, parent);
        var bg = go.AddComponent<Image>();
        bg.sprite = cardSprite; bg.type = Image.Type.Sliced; bg.color = Color.white;
        var outl = go.AddComponent<Outline>();
        outl.effectColor = border; outl.effectDistance = new Vector2(1.5f, -1.5f);
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = bg;

        var vlg = go.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(26, 26, 24, 24);
        vlg.spacing = 12f;
        vlg.childControlWidth = true; vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true; vlg.childForceExpandHeight = false;

        var pillWrap = CreateUI("BadgeRow", go.transform);
        AddLayout(pillWrap, 46f);
        var pill = CreateUI("Badge", pillWrap.transform);
        var pRt = pill.GetComponent<RectTransform>();
        pRt.anchorMin = new Vector2(0f, 0.5f); pRt.anchorMax = new Vector2(0f, 0.5f);
        pRt.pivot = new Vector2(0f, 0.5f); pRt.sizeDelta = new Vector2(146f, 44f);
        var pImg = pill.AddComponent<Image>();
        pImg.sprite = pillSprite; pImg.type = Image.Type.Sliced; pImg.color = badgeBg;
        var pTxt = CreateTMP("Text", pill.transform, badgeText, 18f, FontStyles.Bold, navy, TextAlignmentOptions.Center, 44f);
        Stretch(pTxt.gameObject);

        CreateTMP("Title", go.transform, title, 25f, FontStyles.Bold, navy, TextAlignmentOptions.Left, 34f);
        CreateTMP("Description", go.transform, desc, 20f, FontStyles.Normal, muted, TextAlignmentOptions.Left, 76f);
        return btn;
    }

    private static void BuildCleanMoleculeIllustration(Transform parent, Sprite circleSprite, Color turquoise, Color lightAtom)
    {
        // Clean CO2-inspired linear + orbital molecular diagram on dark navy
        CreateBond(parent, new Vector2(-64f, 0f), new Vector2(118f, 8f), 0f, new Color(1f, 1f, 1f, 0.35f));
        CreateBond(parent, new Vector2(64f, 0f), new Vector2(118f, 8f), 0f, new Color(1f, 1f, 1f, 0.35f));
        CreateAtom(parent, "CarbonCenter", Vector2.zero, 68f, turquoise, circleSprite);
        CreateAtom(parent, "OxygenLeft", new Vector2(-120f, 0f), 46f, lightAtom, circleSprite);
        CreateAtom(parent, "OxygenRight", new Vector2(120f, 0f), 46f, lightAtom, circleSprite);
    }

    private static void CreateAtom(Transform parent, string name, Vector2 pos, float size, Color color, Sprite circle)
    {
        var go = CreateUI(name, parent);
        var rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos; rt.sizeDelta = new Vector2(size, size);
        var img = go.AddComponent<Image>();
        img.sprite = circle; img.color = color; img.raycastTarget = false;
    }

    private static void CreateBond(Transform parent, Vector2 pos, Vector2 size, float angleDeg, Color color)
    {
        var go = CreateUI("Bond", parent);
        var rt = go.GetComponent<RectTransform>();
        rt.anchoredPosition = pos; rt.sizeDelta = size;
        rt.localRotation = Quaternion.Euler(0f, 0f, angleDeg);
        var img = go.AddComponent<Image>();
        img.color = color; img.raycastTarget = false;
    }

    private static TMP_Text CreateMetric(string name, Transform parent, string val, string label, Color valColor, Color lblColor)
    {
        var col = CreateUI(name, parent);
        var vlg = col.AddComponent<VerticalLayoutGroup>();
        vlg.spacing = 4f; vlg.childAlignment = TextAnchor.MiddleCenter;
        vlg.childControlWidth = true; vlg.childControlHeight = true; vlg.childForceExpandWidth = true;
        var v = CreateTMP("Value", col.transform, val, 34f, FontStyles.Bold, valColor, TextAlignmentOptions.Center, 42f);
        CreateTMP("Label", col.transform, label, 18f, FontStyles.Normal, lblColor, TextAlignmentOptions.Center, 44f);
        return v;
    }

    private static Button CreateNavBtn(string name, Transform parent, string label, bool selected, bool interactive,
        Sprite pill, Sprite circle, Color turquoise, Color navy, Color activeBg, Color muted)
    {
        var go = CreateUI(name, parent);
        var bg = go.AddComponent<Image>();
        bg.sprite = pill; bg.type = Image.Type.Sliced;
        bg.color = selected ? activeBg : new Color(1f, 1f, 1f, 0f);

        Button btn = null;
        if (interactive)
        {
            btn = go.AddComponent<Button>();
            btn.targetGraphic = bg;
        }

        var vlg = go.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(6, 6, 12, 8);
        vlg.spacing = 6f;
        vlg.childAlignment = TextAnchor.MiddleCenter;
        vlg.childControlWidth = true; vlg.childControlHeight = true; vlg.childForceExpandWidth = true;

        var iw = CreateUI("IconWrap", go.transform);
        AddLayout(iw, 32f);
        var dot = CreateUI("Icon", iw.transform);
        dot.GetComponent<RectTransform>().sizeDelta = new Vector2(22f, 22f);
        var dImg = dot.AddComponent<Image>();
        dImg.sprite = circle; dImg.color = selected ? turquoise : navy; dImg.raycastTarget = false;

        CreateTMP("Label", go.transform, label, 20f, selected ? FontStyles.Bold : FontStyles.Normal, navy, TextAlignmentOptions.Center, 26f);
        return btn;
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
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero; rt.offsetMax = Vector2.zero;
        return rt;
    }

    private static LayoutElement AddLayout(GameObject go, float minHeight, float minWidth = -1f)
    {
        var le = go.AddComponent<LayoutElement>();
        le.minHeight = minHeight; le.preferredHeight = minHeight;
        if (minWidth > 0f) { le.minWidth = minWidth; le.preferredWidth = minWidth; }
        return le;
    }

    private static TMP_Text CreateTMP(string name, Transform parent, string text, float size, FontStyles style, Color color, TextAlignmentOptions align, float prefHeight)
    {
        var go = CreateUI(name, parent);
        if (prefHeight > 0f) AddLayout(go, prefHeight);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.text = text; tmp.fontSize = size; tmp.fontStyle = style;
        tmp.color = color; tmp.alignment = align;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.raycastTarget = false;
        return tmp;
    }

    private static Button CreateButton(string name, Transform parent, string text, Sprite sprite, Color bgColor, Color textColor, float fontSize, Vector2 size, Color outlineColor)
    {
        var go = CreateUI(name, parent);
        go.GetComponent<RectTransform>().sizeDelta = size;
        var img = go.AddComponent<Image>();
        img.sprite = sprite; img.type = Image.Type.Sliced; img.color = bgColor;
        var outl = go.AddComponent<Outline>();
        outl.effectColor = outlineColor; outl.effectDistance = new Vector2(1.5f, -1.5f);
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        var lbl = CreateTMP("Label", go.transform, text, fontSize, FontStyles.Bold, textColor, TextAlignmentOptions.Center, 0f);
        Stretch(lbl.gameObject);
        return btn;
    }

    private static Color Hex(string hex)
    {
        ColorUtility.TryParseHtmlString(hex, out Color c);
        return c;
    }
}
