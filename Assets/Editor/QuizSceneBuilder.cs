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

public static class QuizSceneBuilder
{
    private const string DatabasePath = "Assets/Data/QuizQuestionDatabase.asset";
    private const string QuizScenePath = "Assets/Scenes/QuizScene.unity";
    private const string HomeScenePath = "Assets/Scenes/HomeScene.unity";

    [MenuItem("Tools/Build Chemistry Quiz System")]
    public static void BuildAll()
    {
        QuizQuestionDatabase db = BuildDatabase();
        BuildQuizScene(db);
        ConnectHomeScene();
        AddQuizSceneToBuildSettings();
        Debug.Log("[QuizSceneBuilder] Completed QuizDatabase, QuizScene, HomeScene wiring, and Build Settings.");
    }

    public static QuizQuestionDatabase BuildDatabase()
    {
        if (!AssetDatabase.IsValidFolder("Assets/Data"))
            AssetDatabase.CreateFolder("Assets", "Data");

        if (AssetDatabase.LoadAssetAtPath<QuizQuestionDatabase>(DatabasePath) != null)
            AssetDatabase.DeleteAsset(DatabasePath);

        var db = ScriptableObject.CreateInstance<QuizQuestionDatabase>();
        AssetDatabase.CreateAsset(db, DatabasePath);

        var list = new List<QuizQuestion>();

        // --- EASY (5 Questions) ---
        AddQ(db, list, "E01", QuizDifficulty.Easy,
            "What is the chemical formula of water?",
            "H₂O", "CO₂", "CH₄", "O₂", 0,
            "Each water molecule consists of two hydrogen atoms bonded to one oxygen atom (H₂O).");

        AddQ(db, list, "E02", QuizDifficulty.Easy,
            "Which gas has the chemical formula CO₂?",
            "Methane", "Oxygen", "Carbon dioxide", "Nitrogen", 2,
            "CO₂ stands for carbon dioxide, a molecule made of one carbon atom and two oxygen atoms.");

        AddQ(db, list, "E03", QuizDifficulty.Easy,
            "Which molecule is the main component of natural gas?",
            "Water (H₂O)", "Methane (CH₄)", "Carbon dioxide (CO₂)", "GHB (C₄H₈O₃)", 1,
            "Methane (CH₄) is the simplest hydrocarbon and the primary component of natural gas.");

        AddQ(db, list, "E04", QuizDifficulty.Easy,
            "How many hydrogen atoms are in one molecule of methane (CH₄)?",
            "1", "2", "3", "4", 3,
            "The subscript 4 in CH₄ indicates four hydrogen atoms bonded to one carbon atom.");

        AddQ(db, list, "E05", QuizDifficulty.Easy,
            "Which three elements make up GHB (C₄H₈O₃)?",
            "Carbon, Hydrogen, and Nitrogen", "Carbon, Hydrogen, and Oxygen", "Carbon, Oxygen, and Sulfur", "Hydrogen, Oxygen, and Chlorine", 1,
            "The formula C₄H₈O₃ shows that GHB contains carbon (C), hydrogen (H), and oxygen (O) atoms.");

        // --- MEDIUM (10 Questions) ---
        AddQ(db, list, "M01", QuizDifficulty.Medium,
            "What is the total number of atoms in a single water (H₂O) molecule?",
            "2", "3", "4", "5", 1,
            "Water has 2 hydrogen atoms and 1 oxygen atom, giving 3 atoms in total.");

        AddQ(db, list, "M02", QuizDifficulty.Medium,
            "What is the molecular geometry of carbon dioxide (CO₂)?",
            "Bent", "Tetrahedral", "Linear", "Trigonal planar", 2,
            "CO₂ has two double bonds on opposite sides of the central carbon atom, giving it a linear shape (180°).");

        AddQ(db, list, "M03", QuizDifficulty.Medium,
            "What is the molecular geometry of methane (CH₄)?",
            "Linear", "Bent", "Tetrahedral", "Octahedral", 2,
            "The four C–H single bonds in methane arrange symmetrically at 109.5° angles in a tetrahedral shape.");

        AddQ(db, list, "M04", QuizDifficulty.Medium,
            "Why does a water (H₂O) molecule have a bent shape instead of a linear shape?",
            "Hydrogen atoms repel each other strongly", "Oxygen has two lone pairs of electrons", "Water contains double bonds", "Carbon is at the center", 1,
            "The two non-bonding (lone) electron pairs on oxygen push the two O–H bonds closer together (~104.5°).");

        AddQ(db, list, "M05", QuizDifficulty.Medium,
            "How many carbon atoms are present in one molecule of GHB (C₄H₈O₃)?",
            "2", "3", "4", "8", 2,
            "In C₄H₈O₃, the subscript after C indicates 4 carbon atoms.");

        AddQ(db, list, "M06", QuizDifficulty.Medium,
            "What type of bonds hold the carbon and oxygen atoms together in CO₂?",
            "Ionic bonds", "Single covalent bonds", "Double covalent bonds", "Metallic bonds", 2,
            "In O=C=O, the central carbon atom shares two pairs of electrons with each oxygen atom (double covalent bonds).");

        AddQ(db, list, "M07", QuizDifficulty.Medium,
            "Which of these four molecules is polar?",
            "Carbon dioxide (CO₂)", "Methane (CH₄)", "Water (H₂O)", "None of them", 2,
            "Water's bent geometry and polar O–H bonds create an uneven charge distribution, making it a polar molecule.");

        AddQ(db, list, "M08", QuizDifficulty.Medium,
            "How many total atoms are in one molecule of GHB (C₄H₈O₃)?",
            "12", "15", "16", "18", 1,
            "Adding the subscripts in C₄H₈O₃ gives 4 + 8 + 3 = 15 atoms.");

        AddQ(db, list, "M09", QuizDifficulty.Medium,
            "In photosynthesis, plants primarily absorb which molecule from the air alongside water?",
            "Methane (CH₄)", "Carbon dioxide (CO₂)", "GHB (C₄H₈O₃)", "Hydrogen gas (H₂)", 1,
            "Plants use carbon dioxide (CO₂) and water (H₂O) with light energy to produce glucose and oxygen.");

        AddQ(db, list, "M10", QuizDifficulty.Medium,
            "How many covalent bonds does carbon form in methane (CH₄)?",
            "2", "3", "4", "6", 2,
            "Carbon has four valence electrons and forms four single covalent bonds with hydrogen in CH₄.");

        // --- HARD (15 Questions) ---
        AddQ(db, list, "H01", QuizDifficulty.Hard,
            "What is the approximate H–O–H bond angle in a water molecule?",
            "90°", "104.5°", "120°", "180°", 1,
            "Lone-pair repulsion compresses the ideal tetrahedral angle from 109.5° down to about 104.5°.");

        AddQ(db, list, "H02", QuizDifficulty.Hard,
            "What is the approximate H–C–H bond angle in methane (CH₄)?",
            "104.5°", "109.5°", "120°", "180°", 1,
            "A symmetric tetrahedral molecule has bond angles of 109.5°.");

        AddQ(db, list, "H03", QuizDifficulty.Hard,
            "What is the hybridization of the central carbon atom in CO₂?",
            "sp", "sp²", "sp³", "sp³d", 0,
            "Carbon in CO₂ has two regions of electron density (two double bonds), corresponding to sp hybridization.");

        AddQ(db, list, "H04", QuizDifficulty.Hard,
            "What is the hybridization of the carbon atom in methane (CH₄)?",
            "sp", "sp²", "sp³", "dsp²", 2,
            "Carbon in CH₄ forms four single sigma bonds, corresponding to sp³ hybridization.");

        AddQ(db, list, "H05", QuizDifficulty.Hard,
            "Why is carbon dioxide (CO₂) nonpolar overall despite having polar C=O bonds?",
            "Carbon and oxygen have identical electronegativity", "Its linear symmetry causes the two bond dipoles to cancel", "It has no valence electrons", "It forms ionic lattices", 1,
            "The two equal C=O bond dipoles point in opposite directions (180°), canceling each other out.");

        AddQ(db, list, "H06", QuizDifficulty.Hard,
            "Which intermolecular force gives water its unusually high boiling point for its molar mass?",
            "London dispersion forces only", "Hydrogen bonding", "Metallic bonding", "Ionic attraction", 1,
            "Strong hydrogen bonds form between the partially positive H and lone pairs on O of neighboring water molecules.");

        AddQ(db, list, "H07", QuizDifficulty.Hard,
            "What is the approximate molar mass of water (H₂O)? (H ≈ 1 g/mol, O ≈ 16 g/mol)",
            "16 g/mol", "17 g/mol", "18 g/mol", "20 g/mol", 2,
            "Molar mass of H₂O = (2 × 1) + 16 = 18 g/mol.");

        AddQ(db, list, "H08", QuizDifficulty.Hard,
            "What is the approximate molar mass of carbon dioxide (CO₂)? (C ≈ 12 g/mol, O ≈ 16 g/mol)",
            "28 g/mol", "32 g/mol", "44 g/mol", "48 g/mol", 2,
            "Molar mass of CO₂ = 12 + (2 × 16) = 44 g/mol.");

        AddQ(db, list, "H09", QuizDifficulty.Hard,
            "What is the approximate molar mass of methane (CH₄)? (C ≈ 12 g/mol, H ≈ 1 g/mol)",
            "13 g/mol", "16 g/mol", "18 g/mol", "24 g/mol", 1,
            "Molar mass of CH₄ = 12 + (4 × 1) = 16 g/mol.");

        AddQ(db, list, "H10", QuizDifficulty.Hard,
            "Which two functional groups are present in gamma-hydroxybutyric acid (GHB, C₄H₈O₃)?",
            "Amine and ketone", "Hydroxyl (-OH) and carboxylic acid (-COOH)", "Aldehyde and ester", "Alkyne and ether", 1,
            "GHB is a hydroxy carboxylic acid containing a hydroxyl (-OH) group and a carboxylic acid (-COOH) group.");

        AddQ(db, list, "H11", QuizDifficulty.Hard,
            "What is the approximate molar mass of GHB (C₄H₈O₃)? (C ≈ 12, H ≈ 1, O ≈ 16 g/mol)",
            "88 g/mol", "96 g/mol", "104 g/mol", "116 g/mol", 2,
            "Molar mass of C₄H₈O₃ = (4 × 12) + (8 × 1) + (3 × 16) = 48 + 8 + 48 = 104 g/mol.");

        AddQ(db, list, "H12", QuizDifficulty.Hard,
            "In GHB (C₄H₈O₃), what is the ratio of carbon to oxygen atoms?",
            "1 : 1", "2 : 1", "4 : 3", "3 : 4", 2,
            "C₄H₈O₃ contains 4 carbon atoms and 3 oxygen atoms, a 4 : 3 ratio.");

        AddQ(db, list, "H13", QuizDifficulty.Hard,
            "Which atom in methane (CH₄) has no lone pairs of electrons?",
            "Only carbon", "Only hydrogen", "Both carbon and hydrogen", "Neither carbon nor hydrogen", 2,
            "All valence electrons in CH₄ are involved in C–H bonding; neither C nor H has lone pairs.");

        AddQ(db, list, "H14", QuizDifficulty.Hard,
            "Complete combustion of methane (CH₄) in excess oxygen produces which two molecules?",
            "CO₂ and H₂O", "CO and H₂", "C and H₂O", "CO₂ and O₃", 0,
            "CH₄ + 2 O₂ → CO₂ + 2 H₂O is the balanced equation for complete combustion of methane.");

        AddQ(db, list, "H15", QuizDifficulty.Hard,
            "Which of the four studied molecules has the highest molar mass?",
            "Water (H₂O)", "Methane (CH₄)", "Carbon dioxide (CO₂)", "GHB (C₄H₈O₃)", 3,
            "GHB (~104 g/mol) is heavier than CO₂ (~44 g/mol), H₂O (~18 g/mol), and CH₄ (~16 g/mol).");

        db.SetQuestions(list);
        EditorUtility.SetDirty(db);
        AssetDatabase.SaveAssets();
        return db;
    }

    private static void AddQ(
        QuizQuestionDatabase db,
        List<QuizQuestion> list,
        string id,
        QuizDifficulty diff,
        string text,
        string a, string b, string c, string d,
        int correctIdx,
        string explanation)
    {
        var q = ScriptableObject.CreateInstance<QuizQuestion>();
        q.name = $"Q_{id}";
        q.Initialize(id, diff, text, a, b, c, d, correctIdx, explanation);
        AssetDatabase.AddObjectToAsset(q, db);
        list.Add(q);
    }

    public static void BuildQuizScene(QuizQuestionDatabase db)
    {
        Sprite cardSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/HomeCardRounded20.png");
        Sprite btnSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/HomeButtonRounded16.png");
        Sprite pillSprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/UI/HomePill12.png");

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        Color bgDark = Hex("#101827");
        Color cardDark = Hex("#1B293B");
        Color turquoise = Hex("#20B9AE");
        Color secondaryText = Hex("#AAB6C5");
        Color optionDark = Hex("#25374F");
        Color shadowColor = new Color(0f, 0f, 0f, 0.30f);

        // Camera
        var camGo = new GameObject("Main Camera");
        camGo.tag = "MainCamera";
        var cam = camGo.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = bgDark;
        camGo.AddComponent<AudioListener>();

        // Single EventSystem
        var esGo = new GameObject("EventSystem");
        esGo.AddComponent<EventSystem>();
        var inputModule = esGo.AddComponent<InputSystemUIInputModule>();
        var defaultActions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(
            "Packages/com.unity.inputsystem/InputSystem/Runtime/Plugins/PlayerInput/DefaultInputActions.inputactions");
        if (defaultActions != null)
            inputModule.actionsAsset = defaultActions;

        // Controllers
        var ctrlGo = new GameObject("QuizController");
        var quizMgr = ctrlGo.AddComponent<QuizManager>();
        var navCtrl = ctrlGo.AddComponent<QuizNavigationController>();
        var uiCtrl = ctrlGo.AddComponent<QuizUIController>();
        quizMgr.SetDatabase(db);

        // Canvas
        var canvasGo = new GameObject("QuizCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        var bgGo = CreateUI("Background", canvasGo.transform);
        Stretch(bgGo);
        var bgImg = bgGo.AddComponent<Image>();
        bgImg.color = bgDark;
        bgImg.raycastTarget = false;

        var safeGo = CreateUI("SafeAreaRoot", canvasGo.transform);
        var safeRect = Stretch(safeGo);

        // ============================================================
        // 1. QUIZ HOME PANEL
        // ============================================================
        var homePanel = CreateUI("QuizHomePanel", safeGo.transform);
        Stretch(homePanel);
        var hpVlg = homePanel.AddComponent<VerticalLayoutGroup>();
        hpVlg.padding = new RectOffset(48, 48, 40, 48);
        hpVlg.spacing = 24f;
        hpVlg.childControlWidth = true;
        hpVlg.childControlHeight = true;
        hpVlg.childForceExpandWidth = true;
        hpVlg.childForceExpandHeight = false;

        var topRow = CreateUI("TopBar", homePanel.transform);
        AddLayout(topRow, 84f);
        var backBtn = CreateButton("BackToHomeButton", topRow.transform, "← Home", btnSprite, optionDark, Color.white, 24f, new Vector2(180f, 76f));
        var backRt = backBtn.GetComponent<RectTransform>();
        backRt.anchorMin = new Vector2(0f, 0.5f);
        backRt.anchorMax = new Vector2(0f, 0.5f);
        backRt.pivot = new Vector2(0f, 0.5f);
        backRt.anchoredPosition = Vector2.zero;

        CreateTMP("Title", homePanel.transform, "Chemistry Challenge", 46f, FontStyles.Bold, Color.white, TextAlignmentOptions.Left, 58f);
        CreateTMP("Subtitle", homePanel.transform, "Test your knowledge of molecules.", 26f, FontStyles.Normal, secondaryText, TextAlignmentOptions.Left, 40f);

        var easyTuple = CreateDifficultyCard("EasyCard", homePanel.transform, "Easy", "5 Questions", "Basic molecule names, formulas, and facts.", cardSprite, cardDark, turquoise, secondaryText, shadowColor);
        var medTuple = CreateDifficultyCard("MediumCard", homePanel.transform, "Medium", "10 Questions", "Atoms, molecular composition, bonds, and properties.", cardSprite, cardDark, turquoise, secondaryText, shadowColor);
        var hardTuple = CreateDifficultyCard("HardCard", homePanel.transform, "Hard", "15 Questions", "Molecular structures and deeper chemistry concepts.", cardSprite, cardDark, turquoise, secondaryText, shadowColor);

        var spacer1 = CreateUI("Spacer", homePanel.transform);
        spacer1.AddComponent<LayoutElement>().flexibleHeight = 1f;

        var startBtn = CreateButton("StartQuizButton", homePanel.transform, "Start Quiz", btnSprite, turquoise, Color.white, 30f, new Vector2(0f, 108f));
        AddLayout(startBtn.gameObject, 108f);

        // ============================================================
        // 2. QUESTION PANEL
        // ============================================================
        var qPanel = CreateUI("QuestionPanel", safeGo.transform);
        Stretch(qPanel);
        var qpVlg = qPanel.AddComponent<VerticalLayoutGroup>();
        qpVlg.padding = new RectOffset(48, 48, 36, 44);
        qpVlg.spacing = 22f;
        qpVlg.childControlWidth = true;
        qpVlg.childControlHeight = true;
        qpVlg.childForceExpandWidth = true;
        qpVlg.childForceExpandHeight = false;

        var qTop = CreateUI("QuestionTopBar", qPanel.transform);
        AddLayout(qTop, 76f);
        var qBackBtn = CreateButton("QuizBackButton", qTop.transform, "← Quit", btnSprite, optionDark, Color.white, 22f, new Vector2(160f, 70f));
        var qBackRt = qBackBtn.GetComponent<RectTransform>();
        qBackRt.anchorMin = new Vector2(0f, 0.5f);
        qBackRt.anchorMax = new Vector2(0f, 0.5f);
        qBackRt.pivot = new Vector2(0f, 0.5f);
        qBackRt.anchoredPosition = Vector2.zero;

        var diffBadgeGo = CreateUI("DifficultyBadge", qTop.transform);
        var dbRt = diffBadgeGo.GetComponent<RectTransform>();
        dbRt.anchorMin = new Vector2(1f, 0.5f);
        dbRt.anchorMax = new Vector2(1f, 0.5f);
        dbRt.pivot = new Vector2(1f, 0.5f);
        dbRt.sizeDelta = new Vector2(190f, 56f);
        var dbImg = diffBadgeGo.AddComponent<Image>();
        dbImg.sprite = pillSprite;
        dbImg.type = Image.Type.Sliced;
        dbImg.color = optionDark;
        var diffBadgeTxt = CreateTMP("Text", diffBadgeGo.transform, "EASY", 22f, FontStyles.Bold, turquoise, TextAlignmentOptions.Center, 56f);
        Stretch(diffBadgeTxt.gameObject);

        var qCounterTxt = CreateTMP("QuestionCounter", qPanel.transform, "Question 1 of 5", 26f, FontStyles.Bold, secondaryText, TextAlignmentOptions.Left, 36f);

        var pTrack = CreateUI("ProgressBarTrack", qPanel.transform);
        AddLayout(pTrack, 16f);
        var pTrackImg = pTrack.AddComponent<Image>();
        pTrackImg.sprite = pillSprite;
        pTrackImg.type = Image.Type.Sliced;
        pTrackImg.color = optionDark;

        var pFill = CreateUI("ProgressBarFill", pTrack.transform);
        Stretch(pFill);
        var pFillImg = pFill.AddComponent<Image>();
        pFillImg.sprite = pillSprite;
        pFillImg.type = Image.Type.Filled;
        pFillImg.fillMethod = Image.FillMethod.Horizontal;
        pFillImg.fillAmount = 0.2f;
        pFillImg.color = turquoise;

        var qCard = CreateCard("QuestionCard", qPanel.transform, cardSprite, cardDark, shadowColor, 240f);
        var qcVlg = qCard.AddComponent<VerticalLayoutGroup>();
        qcVlg.padding = new RectOffset(32, 32, 28, 28);
        qcVlg.childAlignment = TextAnchor.MiddleLeft;
        qcVlg.childControlWidth = true;
        qcVlg.childControlHeight = true;
        qcVlg.childForceExpandWidth = true;
        qcVlg.childForceExpandHeight = true;
        var qTxt = CreateTMP("QuestionText", qCard.transform, "Question text goes here.", 30f, FontStyles.Bold, Color.white, TextAlignmentOptions.Left, 180f);

        var optButtons = new Button[4];
        var optBgs = new Image[4];
        var optLabels = new TMP_Text[4];
        for (int i = 0; i < 4; i++)
        {
            var ob = CreateButton($"OptionButton_{i}", qPanel.transform, $"Option {i + 1}", btnSprite, optionDark, Color.white, 24f, new Vector2(0f, 112f));
            AddLayout(ob.gameObject, 112f);
            optButtons[i] = ob;
            optBgs[i] = ob.GetComponent<Image>();
            optLabels[i] = ob.GetComponentInChildren<TMP_Text>();
            optLabels[i].alignment = TextAlignmentOptions.Left;
            var lblRt = optLabels[i].GetComponent<RectTransform>();
            lblRt.offsetMin = new Vector2(28f, 10f);
            lblRt.offsetMax = new Vector2(-28f, -10f);
        }

        var fbCard = CreateCard("FeedbackCard", qPanel.transform, cardSprite, cardDark, shadowColor, 200f);
        var fbVlg = fbCard.AddComponent<VerticalLayoutGroup>();
        fbVlg.padding = new RectOffset(28, 28, 20, 20);
        fbVlg.spacing = 8f;
        fbVlg.childControlWidth = true;
        fbVlg.childControlHeight = true;
        fbVlg.childForceExpandWidth = true;
        fbVlg.childForceExpandHeight = false;
        var fbStatusTxt = CreateTMP("FeedbackStatus", fbCard.transform, "Correct!", 28f, FontStyles.Bold, turquoise, TextAlignmentOptions.Left, 36f);
        var explTxt = CreateTMP("ExplanationText", fbCard.transform, "Explanation", 22f, FontStyles.Normal, secondaryText, TextAlignmentOptions.Left, 116f);

        var nextBtn = CreateButton("NextQuestionButton", qPanel.transform, "Next Question", btnSprite, turquoise, Color.white, 28f, new Vector2(0f, 100f));
        AddLayout(nextBtn.gameObject, 100f);
        var nextLbl = nextBtn.GetComponentInChildren<TMP_Text>();

        // ============================================================
        // 3. RESULTS PANEL
        // ============================================================
        var resPanel = CreateUI("ResultsPanel", safeGo.transform);
        Stretch(resPanel);
        var rpVlg = resPanel.AddComponent<VerticalLayoutGroup>();
        rpVlg.padding = new RectOffset(48, 48, 64, 48);
        rpVlg.spacing = 28f;
        rpVlg.childControlWidth = true;
        rpVlg.childControlHeight = true;
        rpVlg.childForceExpandWidth = true;
        rpVlg.childForceExpandHeight = false;

        CreateTMP("ResultsTitle", resPanel.transform, "Quiz Complete", 46f, FontStyles.Bold, Color.white, TextAlignmentOptions.Center, 58f);

        var scoreCard = CreateCard("ResultsCard", resPanel.transform, cardSprite, cardDark, shadowColor, 420f);
        var scVlg = scoreCard.AddComponent<VerticalLayoutGroup>();
        scVlg.padding = new RectOffset(36, 36, 36, 36);
        scVlg.spacing = 24f;
        scVlg.childControlWidth = true;
        scVlg.childControlHeight = true;
        scVlg.childForceExpandWidth = true;
        scVlg.childForceExpandHeight = false;

        var pctTxt = CreateTMP("PercentageText", scoreCard.transform, "100%", 72f, FontStyles.Bold, turquoise, TextAlignmentOptions.Center, 88f);
        var finalScoreTxt = CreateTMP("FinalScoreText", scoreCard.transform, "5 / 5", 34f, FontStyles.Bold, Color.white, TextAlignmentOptions.Center, 44f);

        var countsRow = CreateUI("CountsRow", scoreCard.transform);
        AddLayout(countsRow, 110f);
        var crHlg = countsRow.AddComponent<HorizontalLayoutGroup>();
        crHlg.spacing = 24f;
        crHlg.childControlWidth = true;
        crHlg.childControlHeight = true;
        crHlg.childForceExpandWidth = true;
        crHlg.childForceExpandHeight = true;

        var corrCol = CreateUI("CorrectCol", countsRow.transform);
        var ccVlg = corrCol.AddComponent<VerticalLayoutGroup>();
        ccVlg.childControlWidth = true; ccVlg.childControlHeight = true; ccVlg.childForceExpandWidth = true;
        var corrVal = CreateTMP("Value", corrCol.transform, "0", 40f, FontStyles.Bold, Hex("#22B06F"), TextAlignmentOptions.Center, 52f);
        CreateTMP("Label", corrCol.transform, "Correct", 22f, FontStyles.Normal, secondaryText, TextAlignmentOptions.Center, 34f);

        var incCol = CreateUI("IncorrectCol", countsRow.transform);
        var icVlg = incCol.AddComponent<VerticalLayoutGroup>();
        icVlg.childControlWidth = true; icVlg.childControlHeight = true; icVlg.childForceExpandWidth = true;
        var incVal = CreateTMP("Value", incCol.transform, "0", 40f, FontStyles.Bold, Hex("#D84450"), TextAlignmentOptions.Center, 52f);
        CreateTMP("Label", incCol.transform, "Incorrect", 22f, FontStyles.Normal, secondaryText, TextAlignmentOptions.Center, 34f);

        var spacer2 = CreateUI("Spacer", resPanel.transform);
        spacer2.AddComponent<LayoutElement>().flexibleHeight = 1f;

        var reviewBtn = CreateButton("ReviewAnswersButton", resPanel.transform, "Review Answers", btnSprite, optionDark, Color.white, 28f, new Vector2(0f, 100f));
        AddLayout(reviewBtn.gameObject, 100f);
        var retryBtn = CreateButton("RetryButton", resPanel.transform, "Retry Quiz", btnSprite, turquoise, Color.white, 28f, new Vector2(0f, 100f));
        AddLayout(retryBtn.gameObject, 100f);
        var returnHomeBtn = CreateButton("ReturnToQuizHomeButton", resPanel.transform, "Return to Quiz Home", btnSprite, cardDark, secondaryText, 26f, new Vector2(0f, 96f));
        AddLayout(returnHomeBtn.gameObject, 96f);

        // ============================================================
        // 4. REVIEW PANEL
        // ============================================================
        var revPanel = CreateUI("ReviewPanel", safeGo.transform);
        Stretch(revPanel);
        var rvVlg = revPanel.AddComponent<VerticalLayoutGroup>();
        rvVlg.padding = new RectOffset(40, 40, 36, 36);
        rvVlg.spacing = 20f;
        rvVlg.childControlWidth = true;
        rvVlg.childControlHeight = true;
        rvVlg.childForceExpandWidth = true;
        rvVlg.childForceExpandHeight = false;

        CreateTMP("ReviewTitle", revPanel.transform, "Review Answers", 38f, FontStyles.Bold, Color.white, TextAlignmentOptions.Left, 48f);

        var scrollGo = CreateUI("ReviewScrollView", revPanel.transform);
        scrollGo.AddComponent<LayoutElement>().flexibleHeight = 1f;
        var sr = scrollGo.AddComponent<ScrollRect>();
        sr.horizontal = false; sr.vertical = true;
        var vpGo = CreateUI("Viewport", scrollGo.transform);
        var vpRt = Stretch(vpGo);
        vpGo.AddComponent<RectMask2D>();
        vpGo.AddComponent<Image>().color = new Color(1f, 1f, 1f, 0.001f);

        var revContent = CreateUI("ReviewListContent", vpGo.transform);
        var rcRt = revContent.GetComponent<RectTransform>();
        rcRt.anchorMin = new Vector2(0f, 1f);
        rcRt.anchorMax = new Vector2(1f, 1f);
        rcRt.pivot = new Vector2(0.5f, 1f);
        var rcVlg = revContent.AddComponent<VerticalLayoutGroup>();
        rcVlg.spacing = 18f;
        rcVlg.childControlWidth = true;
        rcVlg.childControlHeight = true;
        rcVlg.childForceExpandWidth = true;
        rcVlg.childForceExpandHeight = false;
        revContent.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        sr.viewport = vpRt;
        sr.content = rcRt;

        var backResBtn = CreateButton("BackToResultsButton", revPanel.transform, "Back to Results", btnSprite, turquoise, Color.white, 28f, new Vector2(0f, 100f));
        AddLayout(backResBtn.gameObject, 100f);

        // Wire QuizUIController
        var so = new SerializedObject(uiCtrl);
        so.FindProperty("quizManager").objectReferenceValue = quizMgr;
        so.FindProperty("navigationController").objectReferenceValue = navCtrl;
        so.FindProperty("safeAreaRoot").objectReferenceValue = safeRect;
        so.FindProperty("quizHomePanel").objectReferenceValue = homePanel;
        so.FindProperty("questionPanel").objectReferenceValue = qPanel;
        so.FindProperty("resultsPanel").objectReferenceValue = resPanel;
        so.FindProperty("reviewPanel").objectReferenceValue = revPanel;

        so.FindProperty("homeBackButton").objectReferenceValue = backBtn;
        so.FindProperty("easyCardButton").objectReferenceValue = easyTuple.btn;
        so.FindProperty("mediumCardButton").objectReferenceValue = medTuple.btn;
        so.FindProperty("hardCardButton").objectReferenceValue = hardTuple.btn;
        so.FindProperty("easyCardBackground").objectReferenceValue = easyTuple.bg;
        so.FindProperty("mediumCardBackground").objectReferenceValue = medTuple.bg;
        so.FindProperty("hardCardBackground").objectReferenceValue = hardTuple.bg;
        so.FindProperty("easyCardOutline").objectReferenceValue = easyTuple.outline;
        so.FindProperty("mediumCardOutline").objectReferenceValue = medTuple.outline;
        so.FindProperty("hardCardOutline").objectReferenceValue = hardTuple.outline;
        so.FindProperty("startQuizButton").objectReferenceValue = startBtn;

        so.FindProperty("questionBackButton").objectReferenceValue = qBackBtn;
        so.FindProperty("questionCounterText").objectReferenceValue = qCounterTxt;
        so.FindProperty("difficultyBadgeText").objectReferenceValue = diffBadgeTxt;
        so.FindProperty("progressFillBar").objectReferenceValue = pFillImg;
        so.FindProperty("questionText").objectReferenceValue = qTxt;

        var optBtnProp = so.FindProperty("optionButtons");
        var optBgProp = so.FindProperty("optionBackgrounds");
        var optLblProp = so.FindProperty("optionLabels");
        for (int i = 0; i < 4; i++)
        {
            optBtnProp.GetArrayElementAtIndex(i).objectReferenceValue = optButtons[i];
            optBgProp.GetArrayElementAtIndex(i).objectReferenceValue = optBgs[i];
            optLblProp.GetArrayElementAtIndex(i).objectReferenceValue = optLabels[i];
        }

        so.FindProperty("feedbackContainer").objectReferenceValue = fbCard;
        so.FindProperty("feedbackStatusText").objectReferenceValue = fbStatusTxt;
        so.FindProperty("explanationText").objectReferenceValue = explTxt;
        so.FindProperty("nextQuestionButton").objectReferenceValue = nextBtn;
        so.FindProperty("nextQuestionButtonLabel").objectReferenceValue = nextLbl;

        so.FindProperty("finalScoreText").objectReferenceValue = finalScoreTxt;
        so.FindProperty("percentageText").objectReferenceValue = pctTxt;
        so.FindProperty("correctCountText").objectReferenceValue = corrVal;
        so.FindProperty("incorrectCountText").objectReferenceValue = incVal;
        so.FindProperty("retryButton").objectReferenceValue = retryBtn;
        so.FindProperty("reviewAnswersButton").objectReferenceValue = reviewBtn;
        so.FindProperty("returnToQuizHomeButton").objectReferenceValue = returnHomeBtn;

        so.FindProperty("reviewListContent").objectReferenceValue = revContent.transform;
        so.FindProperty("backToResultsButton").objectReferenceValue = backResBtn;
        so.ApplyModifiedPropertiesWithoutUndo();

        qPanel.SetActive(false);
        resPanel.SetActive(false);
        revPanel.SetActive(false);

        EditorSceneManager.SaveScene(scene, QuizScenePath);
        AssetDatabase.SaveAssets();
    }

    public static void ConnectHomeScene()
    {
        Scene home = EditorSceneManager.OpenScene(HomeScenePath, OpenSceneMode.Single);
        var homeCtrl = Object.FindAnyObjectByType<HomeSceneController>();
        GameObject quizCardGo = GameObject.Find("ChemistryQuizCard");
        GameObject navQuizGo = GameObject.Find("NavQuiz");

        Button quizCardBtn = quizCardGo != null ? (quizCardGo.GetComponent<Button>() ?? quizCardGo.AddComponent<Button>()) : null;
        if (quizCardBtn != null)
            quizCardBtn.targetGraphic = quizCardGo.GetComponent<Image>();

        Button navQuizBtn = navQuizGo != null ? (navQuizGo.GetComponent<Button>() ?? navQuizGo.AddComponent<Button>()) : null;
        if (navQuizBtn != null)
        {
            navQuizBtn.targetGraphic = navQuizGo.GetComponent<Image>();
            var navy = Hex("#172B4D");
            var icon = navQuizGo.transform.Find("IconWrap/Icon")?.GetComponent<Image>();
            var lbl = navQuizGo.transform.Find("Label")?.GetComponent<TMP_Text>();
            if (icon != null) icon.color = navy;
            if (lbl != null) lbl.color = navy;
        }

        if (homeCtrl != null)
        {
            var so = new SerializedObject(homeCtrl);
            so.FindProperty("chemistryQuizCardButton").objectReferenceValue = quizCardBtn;
            so.FindProperty("navQuizButton").objectReferenceValue = navQuizBtn;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        EditorSceneManager.SaveScene(home);
    }

    public static void AddQuizSceneToBuildSettings()
    {
        var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        bool exists = list.Exists(s => s.path == QuizScenePath);
        if (!exists)
        {
            list.Add(new EditorBuildSettingsScene(QuizScenePath, true));
            EditorBuildSettings.scenes = list.ToArray();
        }
    }

    private static (Button btn, Image bg, Outline outline) CreateDifficultyCard(
        string name, Transform parent, string title, string countLabel, string desc,
        Sprite sprite, Color bgColor, Color accentColor, Color secondaryText, Color shadowColor)
    {
        var go = CreateCard(name, parent, sprite, bgColor, shadowColor, 200f);
        var outline = go.AddComponent<Outline>();
        outline.effectColor = accentColor;
        outline.effectDistance = new Vector2(2f, -2f);

        var btn = go.AddComponent<Button>();
        btn.targetGraphic = go.GetComponent<Image>();

        var vlg = go.AddComponent<VerticalLayoutGroup>();
        vlg.padding = new RectOffset(32, 32, 24, 24);
        vlg.spacing = 10f;
        vlg.childControlWidth = true;
        vlg.childControlHeight = true;
        vlg.childForceExpandWidth = true;
        vlg.childForceExpandHeight = false;

        var top = CreateUI("HeaderRow", go.transform);
        AddLayout(top, 42f);
        var hlg = top.AddComponent<HorizontalLayoutGroup>();
        hlg.childControlWidth = true;
        hlg.childControlHeight = true;
        hlg.childForceExpandWidth = true;

        CreateTMP("DifficultyTitle", top.transform, title, 32f, FontStyles.Bold, Color.white, TextAlignmentOptions.Left, 42f);
        CreateTMP("QuestionCount", top.transform, countLabel, 24f, FontStyles.Bold, accentColor, TextAlignmentOptions.Right, 42f);
        CreateTMP("Description", go.transform, desc, 23f, FontStyles.Normal, secondaryText, TextAlignmentOptions.Left, 68f);

        return (btn, go.GetComponent<Image>(), outline);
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

    private static LayoutElement AddLayout(GameObject go, float minHeight)
    {
        var le = go.AddComponent<LayoutElement>();
        le.minHeight = minHeight;
        le.preferredHeight = minHeight;
        return le;
    }

    private static GameObject CreateCard(string name, Transform parent, Sprite sprite, Color color, Color shadowColor, float minHeight)
    {
        var go = CreateUI(name, parent);
        AddLayout(go, minHeight);
        var img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.type = Image.Type.Sliced;
        img.color = color;
        var s = go.AddComponent<Shadow>();
        s.effectColor = shadowColor;
        s.effectDistance = new Vector2(0f, -6f);
        return go;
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

    private static Button CreateButton(string name, Transform parent, string text, Sprite sprite, Color color, Color textColor, float fontSize, Vector2 size)
    {
        var go = CreateUI(name, parent);
        go.GetComponent<RectTransform>().sizeDelta = size;
        var img = go.AddComponent<Image>();
        img.sprite = sprite;
        img.type = Image.Type.Sliced;
        img.color = color;
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.colors = new ColorBlock
        {
            normalColor = Color.white,
            highlightedColor = new Color(0.92f, 0.92f, 0.92f, 1f),
            pressedColor = new Color(0.80f, 0.80f, 0.80f, 1f),
            selectedColor = Color.white,
            disabledColor = new Color(0.75f, 0.75f, 0.75f, 0.55f),
            colorMultiplier = 1f,
            fadeDuration = 0.08f
        };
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
