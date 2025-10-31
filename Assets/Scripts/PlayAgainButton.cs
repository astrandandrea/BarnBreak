using UnityEngine;

public class PlayAgainButton : MonoBehaviour
{
    [Tooltip("Optional: sound or animation can be added later.")]
    public bool debugClick = true;

    private void OnMouseDown()
    {
        if (debugClick)
            Debug.Log("PlayAgainButton clicked!");

        // Find the GameOverController in the current scene (GameOver)
        var controller = FindObjectOfType<GameOverController>();
        if (controller != null)
        {
            controller.Retry();
        }
        else
        {
            Debug.LogWarning("PlayAgainButton: No GameOverController found in this scene.");
        }
    }
}
