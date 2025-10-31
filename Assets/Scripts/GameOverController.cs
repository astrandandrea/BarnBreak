using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverController : MonoBehaviour
{
    // Hook this up from your Play Again button (or call from PlayAgainButton.cs)
    public void Retry()
    {
        // Which level did we die in?
        string sceneName = PlayerPrefs.GetString("RespawnScene", "");
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogWarning("GameOverController: No RespawnScene stored; loading first scene.");
            SceneManager.LoadScene(0);
            return;
        }

        // Reload the level; your LevelSpawnPoint will read PlayerPrefs("LastExitID")
        SceneManager.LoadScene(sceneName);
    }
}
