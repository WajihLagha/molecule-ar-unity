using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles scene transitions for the Molecule AR application.
/// Keeps scene navigation decoupled from UI presentation.
/// </summary>
public sealed class SceneNavigationController : MonoBehaviour
{
    [SerializeField] private string homeSceneName = "HomeScene";
    [SerializeField] private string arSceneName = "SampleScene";
    [SerializeField] private string librarySceneName = "LibraryScene";
    [SerializeField] private string quizSceneName = "QuizScene";

    public string HomeSceneName => homeSceneName;
    public string ArSceneName => arSceneName;
    public string LibrarySceneName => librarySceneName;
    public string QuizSceneName => quizSceneName;

    /// <summary>
    /// Loads the configured Home scene.
    /// </summary>
    public void LoadHomeScene()
    {
        LoadSceneSafe(homeSceneName);
    }

    /// <summary>
    /// Loads the configured AR Scanner scene.
    /// </summary>
    public void LoadARScanner()
    {
        LoadSceneSafe(arSceneName);
    }

    /// <summary>
    /// Loads the configured Molecule Library scene.
    /// </summary>
    public void LoadLibraryScene()
    {
        LoadSceneSafe(librarySceneName);
    }

    /// <summary>
    /// Loads the configured Chemistry Quiz scene.
    /// </summary>
    public void LoadQuizScene()
    {
        LoadSceneSafe(quizSceneName);
    }

    /// <summary>
    /// Loads a scene by name or path if it is included in Build Settings.
    /// </summary>
    public void LoadSceneSafe(string sceneNameOrPath)
    {
        if (string.IsNullOrWhiteSpace(sceneNameOrPath))
        {
            Debug.LogError("[SceneNavigationController] Target scene name is empty.");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(sceneNameOrPath))
        {
            Debug.LogError($"[SceneNavigationController] Scene '{sceneNameOrPath}' cannot be loaded. Verify it is added and enabled in Build Settings.");
            return;
        }

        SceneManager.LoadScene(sceneNameOrPath);
    }
}
