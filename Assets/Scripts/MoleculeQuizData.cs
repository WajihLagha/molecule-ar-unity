using System;
using UnityEngine;

/// <summary>
/// Serializable data container for one AR molecule multiple-choice question.
/// </summary>
[Serializable]
public sealed class MoleculeQuizData
{
    [SerializeField] private string moleculeName = "Molecule";
    [TextArea(2, 4)]
    [SerializeField] private string question = "";
    [SerializeField] private string[] options = new string[4];
    [Range(0, 3)]
    [SerializeField] private int correctAnswerIndex;

    public string MoleculeName => moleculeName;
    public string Question => question;
    public string[] Options => options;
    public int CorrectAnswerIndex => correctAnswerIndex;

    public void Configure(string name, string questionText, string[] answerOptions, int correctIndex)
    {
        moleculeName = name;
        question = questionText;
        options = new string[4];
        if (answerOptions != null)
        {
            for (int i = 0; i < 4 && i < answerOptions.Length; i++)
            {
                options[i] = answerOptions[i];
            }
        }
        correctAnswerIndex = Mathf.Clamp(correctIndex, 0, 3);
    }
}
