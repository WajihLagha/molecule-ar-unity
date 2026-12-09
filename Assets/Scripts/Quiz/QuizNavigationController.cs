using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Handles scene navigation from QuizScene back to HomeScene.
/// </summary>
public sealed class QuizNavigationController : MonoBehaviour
{
    [SerializeField] private string homeSceneName = "HomeScene";

    public string HomeSceneName => homeSceneName;

    public void ReturnToHome()
    {
        if (string.IsNullOrWhiteSpace(homeSceneName))
        {
            Debug.LogError("[QuizNavigationController] Home scene name is empty.");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(homeSceneName))
        {
            Debug.LogError($"[QuizNavigationController] Scene '{homeSceneName}' cannot be loaded. Verify it is enabled in Build Settings.");
            return;
        }

        SceneManager.LoadScene(homeSceneName);
    }
}
