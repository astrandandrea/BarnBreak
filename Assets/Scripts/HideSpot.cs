using UnityEngine;
using UnityEngine.Rendering; // för SortingGroup

public class HideSpot : MonoBehaviour
{
    [Header("Points")]
    public Transform hidePoint;   // inne i huset, på marknivå
    public Transform exitPoint;   // framför dörren, på marknivå

    [Header("Input")]
    public KeyCode enterKey1 = KeyCode.W;
    public KeyCode enterKey2 = KeyCode.UpArrow;
    public KeyCode exitKey1  = KeyCode.S;
    public KeyCode exitKey2  = KeyCode.DownArrow;

    [Header("UI Prompt (optional)")]
    public GameObject prompt;

    SheepPlayerController player;
    bool playerInTrigger;

    void OnTriggerEnter2D(Collider2D other)
    {
        var p = other.GetComponent<SheepPlayerController>();
        if (p != null)
        {
            player = p;
            playerInTrigger = true;
            if (prompt && !player.IsHidden) prompt.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        var p = other.GetComponent<SheepPlayerController>();
        if (p != null && p == player)
        {
            // Rensa bara om spelaren INTE är gömd
            if (!player.IsHidden)
            {
                playerInTrigger = false;
                if (prompt) prompt.SetActive(false);
                player = null;
            }
        }
    }

    void Update()
    {
        if (player == null) return;

        // --- Gå in (W / Up) ---
        if (playerInTrigger && !player.IsHidden
            && (Input.GetKeyDown(enterKey1) || Input.GetKeyDown(enterKey2)))
        {
            HidePlayer();
        }

        // --- Gå ut (S / Down) ---
        if (player.IsHidden && (Input.GetKeyDown(exitKey1) || Input.GetKeyDown(exitKey2)))
        {
            ExitPlayer();
        }
    }

    void HidePlayer()
    {
        if (hidePoint) player.transform.position = hidePoint.position;
        player.SetHidden(true);
        if (prompt) prompt.SetActive(false);

        // Lägg kycklingen bakom allt (Background)
        var sg = player.GetComponentInChildren<SortingGroup>();
        if (sg) sg.sortingLayerName = "Background";
    }

    void ExitPlayer()
    {
        player.SetHidden(false);
        if (exitPoint) player.transform.position = exitPoint.position;

        // Tillbaka framför miljön (Player)
        var sg = player.GetComponentInChildren<SortingGroup>();
        if (sg) sg.sortingLayerName = "Player";

        // Om vi inte står kvar i triggern efter utgång, städa prompt/ref
        if (!playerInTrigger)
        {
            if (prompt) prompt.SetActive(false);
            player = null;
        }
    }
}
