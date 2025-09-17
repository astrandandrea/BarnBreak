using UnityEngine;

public class HideSpot : MonoBehaviour
{
    [Header("Points")]
    public Transform hidePoint;    // där spelaren “placeras” när gömd
    public Transform exitPoint;    // var spelaren hamnar när den går ut

    [Header("Input")]
    public KeyCode enterKey1 = KeyCode.W;
    public KeyCode enterKey2 = KeyCode.UpArrow;
    public KeyCode exitKey1  = KeyCode.S;
    public KeyCode exitKey2  = KeyCode.DownArrow;

    [Header("UI Prompt (optional)")]
    public GameObject prompt; // text/ikon som kan visas vid dörren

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
            playerInTrigger = false;
            if (prompt) prompt.SetActive(false);
            player = null;
        }
    }

    void Update()
    {
        if (player == null) return;

        // gå in
        if (playerInTrigger && !player.IsHidden
            && (Input.GetKeyDown(enterKey1) || Input.GetKeyDown(enterKey2)))
        {
            if (hidePoint) player.transform.position = hidePoint.position;
            player.SetHidden(true);
            if (prompt) prompt.SetActive(false);
        }

        // gå ut
        if (player.IsHidden && (Input.GetKeyDown(exitKey1) || Input.GetKeyDown(exitKey2)))
        {
            player.SetHidden(false);
            if (exitPoint) player.transform.position = exitPoint.position;
        }
    }
}
