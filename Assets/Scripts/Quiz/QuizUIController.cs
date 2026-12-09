using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Controls all QuizScene UI panels: Difficulty Selection, Question & Feedback,
/// Results, and Review Answers, plus mobile safe-area adaptation.
/// </summary>
public sealed class QuizUIController : MonoBehaviour
{
    [Header("Core Controllers")]
    [SerializeField] private QuizManager quizManager;
    [SerializeField] private QuizNavigationController navigationController;
    [SerializeField] private RectTransform safeAreaRoot;

    [Header("Panels")]
    [SerializeField] private GameObject quizHomePanel;
    [SerializeField] private GameObject questionPanel;
    [SerializeField] private GameObject resultsPanel;
    [SerializeField] private GameObject reviewPanel;

    [Header("Quiz Home UI")]
    [SerializeField] private Button homeBackButton;
    [SerializeField] private Button easyCardButton;
    [SerializeField] private Button mediumCardButton;
    [SerializeField] private Button hardCardButton;
    [SerializeField] private Image easyCardBackground;
    [SerializeField] private Image mediumCardBackground;
    [SerializeField] private Image hardCardBackground;
    [SerializeField] private Outline easyCardOutline;
    [SerializeField] private Outline mediumCardOutline;
    [SerializeField] private Outline hardCardOutline;
    [SerializeField] private Button startQuizButton;

    [Header("Question UI")]
    [SerializeField] private Button questionBackButton;
    [SerializeField] private TMP_Text questionCounterText;
    [SerializeField] private TMP_Text difficultyBadgeText;
    [SerializeField] private Image progressFillBar;
    [SerializeField] private TMP_Text questionText;
    [SerializeField] private Button[] optionButtons = new Button[4];
    [SerializeField] private Image[] optionBackgrounds = new Image[4];
    [SerializeField] private TMP_Text[] optionLabels = new TMP_Text[4];
    [SerializeField] private GameObject feedbackContainer;
    [SerializeField] private TMP_Text feedbackStatusText;
    [SerializeField] private TMP_Text explanationText;
    [SerializeField] private Button nextQuestionButton;
    [SerializeField] private TMP_Text nextQuestionButtonLabel;

    [Header("Results UI")]
    [SerializeField] private TMP_Text finalScoreText;
    [SerializeField] private TMP_Text percentageText;
    [SerializeField] private TMP_Text correctCountText;
    [SerializeField] private TMP_Text incorrectCountText;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button reviewAnswersButton;
    [SerializeField] private Button returnToQuizHomeButton;

    [Header("Review UI")]
    [SerializeField] private Transform reviewListContent;
    [SerializeField] private Button backToResultsButton;

    private static readonly Color CardBgColor = new(0.106f, 0.161f, 0.231f, 1f);        // #1B293B
    private static readonly Color CardSelectedBg = new(0.125f, 0.220f, 0.302f, 1f);
    private static readonly Color TurquoiseColor = new(0.125f, 0.725f, 0.682f, 1f);     // #20B9AE
    private static readonly Color MutedOutline = new(0.22f, 0.30f, 0.42f, 0.6f);
    private static readonly Color OptionNormalColor = new(0.145f, 0.216f, 0.310f, 1f);
    private static readonly Color CorrectGreenColor = new(0.133f, 0.690f, 0.435f, 1f);
    private static readonly Color IncorrectRedColor = new(0.847f, 0.267f, 0.314f, 1f);
    private static readonly Color SecondaryTextColor = new(0.667f, 0.714f, 0.773f, 1f); // #AAB6C5

    private readonly List<GameObject> spawnedReviewItems = new();
    private QuizDifficulty selectedDifficulty = QuizDifficulty.Easy;
    private Rect lastSafeArea = Rect.zero;
    private Vector2Int lastScreenSize = Vector2Int.zero;

    private void Awake()
    {
        if (quizManager == null)
            quizManager = GetComponent<QuizManager>();
        if (navigationController == null)
            navigationController = GetComponent<QuizNavigationController>();

        BindButtons();
        ApplySafeArea();
        SelectDifficulty(QuizDifficulty.Easy);
        ShowPanel(quizHomePanel);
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

    public void SelectDifficulty(QuizDifficulty difficulty)
    {
        selectedDifficulty = difficulty;
        UpdateDifficultyCardVisual(easyCardBackground, easyCardOutline, difficulty == QuizDifficulty.Easy);
        UpdateDifficultyCardVisual(mediumCardBackground, mediumCardOutline, difficulty == QuizDifficulty.Medium);
        UpdateDifficultyCardVisual(hardCardBackground, hardCardOutline, difficulty == QuizDifficulty.Hard);
    }

    private static void UpdateDifficultyCardVisual(Image bg, Outline outline, bool selected)
    {
        if (bg != null)
            bg.color = selected ? CardSelectedBg : CardBgColor;
        if (outline != null)
        {
            outline.effectColor = selected ? TurquoiseColor : MutedOutline;
            outline.effectDistance = selected ? new Vector2(3f, -3f) : new Vector2(1.5f, -1.5f);
        }
    }

    private void StartSelectedQuiz()
    {
        if (quizManager == null || !quizManager.StartQuiz(selectedDifficulty))
            return;

        ShowPanel(questionPanel);
        RenderCurrentQuestion();
    }

    private void RenderCurrentQuestion()
    {
        QuizQuestion question = quizManager.CurrentQuestion;
        if (question == null)
            return;

        int index = quizManager.CurrentIndex;
        int total = quizManager.TotalQuestions;

        if (questionCounterText != null)
            questionCounterText.text = $"Question {index + 1} of {total}";

        if (difficultyBadgeText != null)
            difficultyBadgeText.text = quizManager.CurrentDifficulty.ToString().ToUpperInvariant();

        if (progressFillBar != null)
            progressFillBar.fillAmount = total > 0 ? (float)(index + 1) / total : 0f;

        if (questionText != null)
            questionText.text = question.QuestionText;

        string[] opts = question.Options;
        for (int i = 0; i < 4; i++)
        {
            if (optionButtons[i] != null)
                optionButtons[i].interactable = true;
            if (optionBackgrounds[i] != null)
                optionBackgrounds[i].color = OptionNormalColor;
            if (optionLabels[i] != null)
                optionLabels[i].text = (opts != null && i < opts.Length) ? opts[i] : string.Empty;
        }

        if (feedbackContainer != null)
            feedbackContainer.SetActive(false);

        if (nextQuestionButton != null)
            nextQuestionButton.gameObject.SetActive(false);
    }

    private void OnOptionClicked(int optionIndex)
    {
        if (quizManager == null || !quizManager.SubmitAnswer(optionIndex))
            return;

        QuizQuestion question = quizManager.CurrentQuestion;
        int correctIndex = question != null ? question.CorrectAnswerIndex : -1;
        bool isCorrect = optionIndex == correctIndex;

        for (int i = 0; i < 4; i++)
        {
            if (optionButtons[i] != null)
                optionButtons[i].interactable = false;

            if (optionBackgrounds[i] == null)
                continue;

            if (i == correctIndex)
                optionBackgrounds[i].color = CorrectGreenColor;
            else if (i == optionIndex && !isCorrect)
                optionBackgrounds[i].color = IncorrectRedColor;
            else
                optionBackgrounds[i].color = OptionNormalColor;
        }

        if (feedbackContainer != null)
            feedbackContainer.SetActive(true);

        if (feedbackStatusText != null)
        {
            feedbackStatusText.text = isCorrect ? "Correct!" : "Incorrect";
            feedbackStatusText.color = isCorrect ? CorrectGreenColor : IncorrectRedColor;
        }

        if (explanationText != null)
            explanationText.text = question != null ? question.Explanation : string.Empty;

        if (nextQuestionButton != null)
            nextQuestionButton.gameObject.SetActive(true);

        if (nextQuestionButtonLabel != null)
        {
            bool isLast = quizManager.CurrentIndex + 1 >= quizManager.TotalQuestions;
            nextQuestionButtonLabel.text = isLast ? "View Results" : "Next Question";
        }
    }

    private void OnNextQuestionClicked()
    {
        if (quizManager == null)
            return;

        if (quizManager.AdvanceToNextQuestion())
        {
            RenderCurrentQuestion();
        }
        else
        {
            ShowResults();
        }
    }

    private void ShowResults()
    {
        ShowPanel(resultsPanel);

        int correct = quizManager.CorrectCount;
        int incorrect = quizManager.IncorrectCount;
        int total = quizManager.TotalQuestions;
        int pct = Mathf.RoundToInt(quizManager.ScorePercentage);

        if (finalScoreText != null)
            finalScoreText.text = $"{correct} / {total}";
        if (percentageText != null)
            percentageText.text = $"{pct}%";
        if (correctCountText != null)
            correctCountText.text = correct.ToString();
        if (incorrectCountText != null)
            incorrectCountText.text = incorrect.ToString();
    }

    private void OnRetryClicked()
    {
        if (quizManager == null || !quizManager.RetryQuiz())
            return;

        ShowPanel(questionPanel);
        RenderCurrentQuestion();
    }

    private void OnReturnToQuizHomeClicked()
    {
        if (quizManager != null)
            quizManager.ResetQuiz();

        ShowPanel(quizHomePanel);
    }

    private void OnReviewAnswersClicked()
    {
        BuildReviewList();
        ShowPanel(reviewPanel);
    }

    private void BuildReviewList()
    {
        for (int i = 0; i < spawnedReviewItems.Count; i++)
        {
            if (spawnedReviewItems[i] != null)
                Destroy(spawnedReviewItems[i]);
        }
        spawnedReviewItems.Clear();

        if (reviewListContent == null || quizManager == null)
            return;

        IReadOnlyList<QuizAnswerRecord> history = quizManager.AnswerHistory;
        for (int i = 0; i < history.Count; i++)
        {
            QuizAnswerRecord record = history[i];
            if (record.Question == null)
                continue;

            var cardGo = new GameObject($"ReviewItem_{i + 1}", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup), typeof(Outline));
            cardGo.transform.SetParent(reviewListContent, false);
            spawnedReviewItems.Add(cardGo);

            var bg = cardGo.GetComponent<Image>();
            bg.color = CardBgColor;

            var outline = cardGo.GetComponent<Outline>();
            outline.effectColor = record.IsCorrect ? CorrectGreenColor : IncorrectRedColor;
            outline.effectDistance = new Vector2(2f, -2f);

            var vlg = cardGo.GetComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(24, 24, 20, 20);
            vlg.spacing = 10f;
            vlg.childControlWidth = true;
            vlg.childControlHeight = true;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;

            string[] opts = record.Question.Options;
            string selectedStr = (opts != null && record.SelectedOptionIndex >= 0 && record.SelectedOptionIndex < opts.Length)
                ? opts[record.SelectedOptionIndex] : "-";
            string correctStr = (opts != null && record.Question.CorrectAnswerIndex >= 0 && record.Question.CorrectAnswerIndex < opts.Length)
                ? opts[record.Question.CorrectAnswerIndex] : "-";

            CreateReviewLine(cardGo.transform, $"Q{i + 1}: {record.Question.QuestionText}", 24f, FontStyles.Bold, Color.white);
            CreateReviewLine(cardGo.transform, $"Your answer: {selectedStr}", 21f, FontStyles.Normal, record.IsCorrect ? CorrectGreenColor : IncorrectRedColor);
            if (!record.IsCorrect)
                CreateReviewLine(cardGo.transform, $"Correct answer: {correctStr}", 21f, FontStyles.Bold, CorrectGreenColor);
            CreateReviewLine(cardGo.transform, record.Question.Explanation, 20f, FontStyles.Normal, SecondaryTextColor);
        }
    }

    private static void CreateReviewLine(Transform parent, string text, float size, FontStyles style, Color color)
    {
        var go = new GameObject("Line", typeof(RectTransform), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);
        var tmp = go.GetComponent<TextMeshProUGUI>();
        tmp.text = text;
        tmp.fontSize = size;
        tmp.fontStyle = style;
        tmp.color = color;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.raycastTarget = false;
    }

    private void ShowPanel(GameObject activePanel)
    {
        if (quizHomePanel != null) quizHomePanel.SetActive(quizHomePanel == activePanel);
        if (questionPanel != null) questionPanel.SetActive(questionPanel == activePanel);
        if (resultsPanel != null) resultsPanel.SetActive(resultsPanel == activePanel);
        if (reviewPanel != null) reviewPanel.SetActive(reviewPanel == activePanel);
    }

    private void BindButtons()
    {
        if (homeBackButton != null && navigationController != null)
            homeBackButton.onClick.AddListener(navigationController.ReturnToHome);
        if (questionBackButton != null)
            questionBackButton.onClick.AddListener(OnReturnToQuizHomeClicked);

        if (easyCardButton != null)
            easyCardButton.onClick.AddListener(() => SelectDifficulty(QuizDifficulty.Easy));
        if (mediumCardButton != null)
            mediumCardButton.onClick.AddListener(() => SelectDifficulty(QuizDifficulty.Medium));
        if (hardCardButton != null)
            hardCardButton.onClick.AddListener(() => SelectDifficulty(QuizDifficulty.Hard));

        if (startQuizButton != null)
            startQuizButton.onClick.AddListener(StartSelectedQuiz);

        for (int i = 0; i < optionButtons.Length; i++)
        {
            int capturedIndex = i;
            if (optionButtons[i] != null)
                optionButtons[i].onClick.AddListener(() => OnOptionClicked(capturedIndex));
        }

        if (nextQuestionButton != null)
            nextQuestionButton.onClick.AddListener(OnNextQuestionClicked);
        if (retryButton != null)
            retryButton.onClick.AddListener(OnRetryClicked);
        if (reviewAnswersButton != null)
            reviewAnswersButton.onClick.AddListener(OnReviewAnswersClicked);
        if (returnToQuizHomeButton != null)
            returnToQuizHomeButton.onClick.AddListener(OnReturnToQuizHomeClicked);
        if (backToResultsButton != null)
            backToResultsButton.onClick.AddListener(() => ShowPanel(resultsPanel));
    }

    private void ApplySafeArea()
    {
        if (safeAreaRoot == null || Screen.width <= 0 || Screen.height <= 0)
            return;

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
