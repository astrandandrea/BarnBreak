using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    [Header("Next Scene")]
    public string nextSceneName = "Level_2";   // skriv exakt scen-namnet från Build Settings

    [Header("Input")]
    public KeyCode enterKey1 = KeyCode.W;
    public KeyCode enterKey2 = KeyCode.UpArrow;

    [Header("UI Prompt (optional)")]
    public GameObject prompt; // dra in din ikon här om du har en

    bool playerInTrigger = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        // Kolla om det är spelaren: antingen via tag eller din controller
        if (other.CompareTag("Player") || other.GetComponent<SheepPlayerController>() != null)
        {
            playerInTrigger = true;
            if (prompt) prompt.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.GetComponent<SheepPlayerController>() != null)
        {
            playerInTrigger = false;
            if (prompt) prompt.SetActive(false);
        }
    }

    void Update()
    {
        if (!playerInTrigger) return;

        if (Input.GetKeyDown(enterKey1) || Input.GetKeyDown(enterKey2))
        {
            // Ladda nästa scene
            if (!string.IsNullOrEmpty(nextSceneName))
            {
                if (prompt) prompt.SetActive(false);
                SceneManager.LoadScene(nextSceneName);
            }
            else
            {
                Debug.LogWarning("LevelExit: nextSceneName är tomt – fyll i scen-namnet i Inspector.");
            }
        }
    }
}
