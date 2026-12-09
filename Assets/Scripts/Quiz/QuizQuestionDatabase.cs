using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ScriptableObject holding the collection of QuizQuestion assets.
/// </summary>
[CreateAssetMenu(fileName = "QuizQuestionDatabase", menuName = "Molecule AR/Quiz Question Database")]
public sealed class QuizQuestionDatabase : ScriptableObject
{
    [SerializeField] private List<QuizQuestion> questions = new();

    public IReadOnlyList<QuizQuestion> AllQuestions => questions;

    public void SetQuestions(List<QuizQuestion> newQuestions)
    {
        questions = newQuestions ?? new List<QuizQuestion>();
    }

    public List<QuizQuestion> GetQuestions(QuizDifficulty difficulty, int maxCount)
    {
        var result = new List<QuizQuestion>();
        if (questions == null)
            return result;

        for (int i = 0; i < questions.Count; i++)
        {
            QuizQuestion q = questions[i];
            if (q != null && q.Difficulty == difficulty)
            {
                result.Add(q);
                if (maxCount > 0 && result.Count >= maxCount)
                    break;
            }
        }

        return result;
    }

    public int GetQuestionCount(QuizDifficulty difficulty)
    {
        if (questions == null)
            return 0;

        int count = 0;
        for (int i = 0; i < questions.Count; i++)
        {
            if (questions[i] != null && questions[i].Difficulty == difficulty)
                count++;
        }
        return count;
    }
}
