using System.Collections.Generic;
using System.IO;
using UnityEditor.Android;

/// <summary>
/// Deduplicates keys in generated gradle.properties before Vuforia's
/// IPostGenerateGradleAndroidProject callback parses it into a Dictionary.
/// </summary>
public sealed class DeduplicateGradleProperties : IPostGenerateGradleAndroidProject
{
    public int callbackOrder => -100;

    public void OnPostGenerateGradleAndroidProject(string path)
    {
        string gradlePropsPath = Path.Combine(path, "gradle.properties");
        if (!File.Exists(gradlePropsPath))
        {
            return;
        }

        string[] lines = File.ReadAllLines(gradlePropsPath);
        var seenKeys = new HashSet<string>();
        var output = new List<string>(lines.Length);

        foreach (string line in lines)
        {
            string trimmed = line.Trim();
            if (string.IsNullOrEmpty(trimmed) || trimmed.StartsWith("#"))
            {
                output.Add(line);
                continue;
            }

            int eqIndex = trimmed.IndexOf('=');
            if (eqIndex > 0)
            {
                string key = trimmed.Substring(0, eqIndex).Trim();
                if (!seenKeys.Add(key))
                {
                    continue;
                }
            }

            output.Add(line);
        }

        File.WriteAllLines(gradlePropsPath, output);
    }
}
