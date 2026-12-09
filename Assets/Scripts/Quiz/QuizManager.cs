using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct QuizAnswerRecord
{
    public QuizQuestion Question;
    public int SelectedOptionIndex;
    public bool IsCorrect;
}

/// <summary>
/// Manages quiz session state, scoring, answer locking, and answer history.
/// </summary>
public sealed class QuizManager : MonoBehaviour
{
    [SerializeField] private QuizQuestionDatabase database;

    private readonly List<QuizQuestion> activeQuestions = new();
    private readonly List<QuizAnswerRecord> answerHistory = new();

    public QuizDifficulty CurrentDifficulty { get; private set; } = QuizDifficulty.Easy;
    public int CurrentIndex { get; private set; }
    public int TotalQuestions => activeQuestions.Count;
    public int CorrectCount { get; private set; }
    public int IncorrectCount { get; private set; }
    public bool HasAnsweredCurrent { get; private set; }
    public int SelectedAnswerIndex { get; private set; } = -1;
    public IReadOnlyList<QuizAnswerRecord> AnswerHistory => answerHistory;

    public QuizQuestion CurrentQuestion =>
        CurrentIndex >= 0 && CurrentIndex < activeQuestions.Count
            ? activeQuestions[CurrentIndex]
            : null;

    public float ScorePercentage =>
        TotalQuestions > 0 ? (float)CorrectCount / TotalQuestions * 100f : 0f;

    public void SetDatabase(QuizQuestionDatabase questionDatabase)
    {
        database = questionDatabase;
    }

    public static int GetTargetCountForDifficulty(QuizDifficulty difficulty)
    {
        return difficulty switch
        {
            QuizDifficulty.Easy => 5,
            QuizDifficulty.Medium => 10,
            QuizDifficulty.Hard => 15,
            _ => 5
        };
    }

    public bool StartQuiz(QuizDifficulty difficulty)
    {
        if (database == null)
        {
            Debug.LogError("[QuizManager] QuizQuestionDatabase is not assigned.");
            return false;
        }

        CurrentDifficulty = difficulty;
        int targetCount = GetTargetCountForDifficulty(difficulty);

        activeQuestions.Clear();
        activeQuestions.AddRange(database.GetQuestions(difficulty, targetCount));

        if (activeQuestions.Count == 0)
        {
            Debug.LogError($"[QuizManager] No questions found for difficulty {difficulty}.");
            return false;
        }

        ResetSessionCounters();
        return true;
    }

    public bool SubmitAnswer(int optionIndex)
    {
        if (HasAnsweredCurrent || CurrentQuestion == null)
            return false;

        if (optionIndex < 0 || optionIndex >= 4)
            return false;

        HasAnsweredCurrent = true;
        SelectedAnswerIndex = optionIndex;

        bool isCorrect = optionIndex == CurrentQuestion.CorrectAnswerIndex;
        if (isCorrect)
            CorrectCount++;
        else
            IncorrectCount++;

        answerHistory.Add(new QuizAnswerRecord
        {
            Question = CurrentQuestion,
            SelectedOptionIndex = optionIndex,
            IsCorrect = isCorrect
        });

        return true;
    }

    public bool AdvanceToNextQuestion()
    {
        if (!HasAnsweredCurrent)
            return false;

        if (CurrentIndex + 1 < activeQuestions.Count)
        {
            CurrentIndex++;
            HasAnsweredCurrent = false;
            SelectedAnswerIndex = -1;
            return true;
        }

        return false;
    }

    public bool RetryQuiz()
    {
        return StartQuiz(CurrentDifficulty);
    }

    public void ResetQuiz()
    {
        activeQuestions.Clear();
        ResetSessionCounters();
    }

    private void ResetSessionCounters()
    {
        CurrentIndex = 0;
        CorrectCount = 0;
        IncorrectCount = 0;
        HasAnsweredCurrent = false;
        SelectedAnswerIndex = -1;
        answerHistory.Clear();
    }
}
