// KillZoneSimple.cs  (put on all hazards)
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))]
public class KillZoneSimple : MonoBehaviour
{
    public string respawnId = "Respawn";

    void Reset() { GetComponent<Collider2D>().isTrigger = true; }

    void OnTriggerEnter2D(Collider2D other)  { TryLose(other.gameObject); }
    void OnCollisionEnter2D(Collision2D col) { TryLose(col.gameObject); }

    void TryLose(GameObject hit)
    {
        bool isPlayer = hit.CompareTag("Player") ||
                        hit.transform.root.CompareTag("Player") ||
                        hit.GetComponentInParent<SheepPlayerController>() != null;
        if (!isPlayer) return;

        // Store where to go back and where to spawn
        PlayerPrefs.SetString("RespawnScene", SceneManager.GetActiveScene().name);
        PlayerPrefs.SetString("LastExitID", respawnId);
        PlayerPrefs.Save();

        Debug.Log("[KillZoneSimple] Loading GameOver scene…");
        SceneManager.LoadScene("GameOver");
    }
}
