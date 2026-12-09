using UnityEngine;

public enum QuizDifficulty
{
    Easy = 0,
    Medium = 1,
    Hard = 2
}

/// <summary>
/// ScriptableObject representing a single multiple-choice chemistry question.
/// </summary>
[CreateAssetMenu(fileName = "QuizQuestion", menuName = "Molecule AR/Quiz Question")]
public sealed class QuizQuestion : ScriptableObject
{
    [SerializeField] private string id;
    [SerializeField] private QuizDifficulty difficulty;
    [TextArea(2, 4)]
    [SerializeField] private string questionText;
    [SerializeField] private string[] options = new string[4];
    [Range(0, 3)]
    [SerializeField] private int correctAnswerIndex;
    [TextArea(2, 4)]
    [SerializeField] private string explanation;
    [SerializeField] private Sprite moleculeIllustration;

    public string Id => id;
    public QuizDifficulty Difficulty => difficulty;
    public string QuestionText => questionText;
    public string[] Options => options;
    public int CorrectAnswerIndex => correctAnswerIndex;
    public string Explanation => explanation;
    public Sprite MoleculeIllustration => moleculeIllustration;

    public void Initialize(
        string questionId,
        QuizDifficulty questionDifficulty,
        string text,
        string optionA,
        string optionB,
        string optionC,
        string optionD,
        int correctIndex,
        string shortExplanation,
        Sprite illustration = null)
    {
        id = questionId;
        difficulty = questionDifficulty;
        questionText = text;
        options = new[] { optionA, optionB, optionC, optionD };
        correctAnswerIndex = Mathf.Clamp(correctIndex, 0, 3);
        explanation = shortExplanation;
        moleculeIllustration = illustration;
    }
}
