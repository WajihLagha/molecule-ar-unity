using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Vuforia;

public static class ArMoleculeQuizSetup
{
    private const string SampleScenePath = "Assets/Scenes/SampleScene.unity";

    [MenuItem("Tools/Add AR Quiz To ImageTargets")]
    public static void ConfigureAllTargets()
    {
        Scene scene = EditorSceneManager.GetActiveScene();
        if (scene.path != SampleScenePath)
        {
            scene = EditorSceneManager.OpenScene(SampleScenePath, OpenSceneMode.Single);
        }

        ImageTargetBehaviour[] targets = Object.FindObjectsByType<ImageTargetBehaviour>(FindObjectsInactive.Include);
        int configured = 0;

        foreach (ImageTargetBehaviour target in targets)
        {
            if (target == null)
                continue;

            switch (target.TargetName)
            {
                case "water_scaled":
                    ConfigureTarget(target, "Water",
                        "How many hydrogen atoms are in one water molecule?",
                        new[] { "1", "2", "3", "4" }, 1,
                        new Vector3(-0.275f, 0.06f, 0.012f));
                    configured++;
                    break;

                case "co2_scaled":
                    ConfigureTarget(target, "Carbon Dioxide",
                        "Which element is present in carbon dioxide besides oxygen?",
                        new[] { "Nitrogen", "Hydrogen", "Carbon", "Sulfur" }, 2,
                        new Vector3(-0.275f, 0.06f, 0.012f));
                    configured++;
                    break;

                case "ch4_scaled":
                    ConfigureTarget(target, "Methane",
                        "How many hydrogen atoms are bonded to one carbon atom in methane?",
                        new[] { "2", "3", "4", "5" }, 2,
                        new Vector3(-0.275f, 0.06f, 0.012f));
                    configured++;
                    break;

                case "card_ghb":
                    ConfigureTarget(target, "GHB",
                        "What is the molecular formula of GHB?",
                        new[] { "C2H6O", "C4H8O3", "C6H12O6", "CH4O" }, 1,
                        new Vector3(-0.295f, 0.06f, 0.012f));
                    configured++;
                    break;
            }
        }

        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log($"[ArMoleculeQuizSetup] Configured MoleculeQuizController on {configured} ImageTarget(s) and saved {SampleScenePath}.");
    }

    private static void ConfigureTarget(
        ImageTargetBehaviour target,
        string moleculeName,
        string question,
        string[] options,
        int correctIndex,
        Vector3 localPos)
    {
        var controller = target.GetComponent<MoleculeQuizController>()
            ?? target.gameObject.AddComponent<MoleculeQuizController>();

        var so = new SerializedObject(controller);
        SerializedProperty dataProp = so.FindProperty("quizData");
        dataProp.FindPropertyRelative("moleculeName").stringValue = moleculeName;
        dataProp.FindPropertyRelative("question").stringValue = question;
        SerializedProperty optsProp = dataProp.FindPropertyRelative("options");
        optsProp.arraySize = 4;
        for (int i = 0; i < 4; i++)
        {
            optsProp.GetArrayElementAtIndex(i).stringValue = options[i];
        }
        dataProp.FindPropertyRelative("correctAnswerIndex").intValue = correctIndex;

        so.FindProperty("targetObserver").objectReferenceValue = target;
        so.FindProperty("panelLocalPosition").vector3Value = localPos;
        so.FindProperty("panelScale").floatValue = 0.00058f;
        so.FindProperty("showPanelForTesting").boolValue = false;
        so.ApplyModifiedPropertiesWithoutUndo();
    }
}
