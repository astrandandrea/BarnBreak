using UnityEngine;
using UnityEngine.Rendering;

public class HideSpot : MonoBehaviour
{
    [Header("Points")]
    public Transform hidePoint;
    public Transform exitPoint;

    [Header("Input")]
    public KeyCode enterKey1 = KeyCode.W;
    public KeyCode enterKey2 = KeyCode.UpArrow;
    public KeyCode exitKey1  = KeyCode.S;
    public KeyCode exitKey2  = KeyCode.DownArrow;

    [Header("UI Prompt (optional)")]
    public GameObject prompt;

    [Header("Lift effect")]
    public float liftHeight = 0.5f;   // How high the object lifts when player is near
    public float liftSpeed = 3f;      // How quickly it moves up/down

    private Vector3 startPos;
    private Vector3 targetPos;
    private bool lifted = false;

    SheepPlayerController player;
    bool playerInTrigger;

    void Start()
    {
        startPos = transform.position;
        targetPos = startPos;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        var p = other.GetComponent<SheepPlayerController>();
        if (p != null)
        {
            player = p;
            playerInTrigger = true;
            if (prompt && !player.IsHidden) prompt.SetActive(true);

            // lift the object a bit
            targetPos = startPos + Vector3.up * liftHeight;
            lifted = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        var p = other.GetComponent<SheepPlayerController>();
        if (p != null && p == player)
        {
            if (!player.IsHidden)
            {
                playerInTrigger = false;
                if (prompt) prompt.SetActive(false);
                player = null;

                // move back down
                targetPos = startPos;
                lifted = false;
            }
        }
    }

    void Update()
    {
        if (player == null)
        {
            // Make sure it smoothly returns to start if player disappears
            targetPos = startPos;
        }

        // Smooth movement (lerp)
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * liftSpeed);

        if (player == null) return;

        // --- Go in (W / Up) ---
        if (playerInTrigger && !player.IsHidden
            && (Input.GetKeyDown(enterKey1) || Input.GetKeyDown(enterKey2)))
        {
            HidePlayer();
        }

        // --- Go out (S / Down) ---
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

        // Drop down when hiding
        targetPos = startPos;
        lifted = false;

        // Behind everything
        var sg = player.GetComponentInChildren<SortingGroup>();
        if (sg) sg.sortingLayerName = "Background";
    }

    void ExitPlayer()
    {
        player.SetHidden(false);
        if (exitPoint) player.transform.position = exitPoint.position;

        // Lift again if still in trigger
        if (playerInTrigger)
        {
            targetPos = startPos + Vector3.up * liftHeight;
            lifted = true;
        }

        // Back in front
        var sg = player.GetComponentInChildren<SortingGroup>();
        if (sg) sg.sortingLayerName = "Player";

        if (!playerInTrigger)
        {
            if (prompt) prompt.SetActive(false);
            player = null;
        }
    }
}
