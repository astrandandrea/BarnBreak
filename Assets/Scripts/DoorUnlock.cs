using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DoorUnlock : MonoBehaviour
{
    [Header("Door visuals")]
    [Tooltip("Closed door GameObject (solid collider). Will be hidden when unlocked.")]
    public GameObject closedDoor;                 // e.g. nyDoor

    [Tooltip("SpriteRenderer on the OPEN door object. We'll enable that GO when unlocked.")]
    public SpriteRenderer openDoorRenderer;       // e.g. nyDoorOpen (disabled at start)

    [Header("Maze setup")]
    [Tooltip("Parent of everything in the maze room (maze art, walls, key, goal, spawn).")]
    public GameObject mazeRoot;                   // e.g. MazeRoom / maze1 parent

    [Tooltip("The key controller inside the maze.")]
    public MazeKeyController mazeKeyController;   // keyNew's script

    [Header("Teleport")]
    [Tooltip("Where to place the player inside the maze.")]
    public Transform mazePlayerSpawn;             // empty under mazeRoot

    [Header("Return")]
    [Tooltip("Where to place the player when leaving the maze (e.g., in front of the open door). Optional.")]
    public Transform doorReturnSpawn;             // empty under nyDoorOpen

    // --- runtime state ---
    private SheepPlayerController sheepController;
    private Rigidbody2D sheepRb;
    private RigidbodyConstraints2D prevConstraints;
    private Vector3 savedPlayerPos;
    private bool unlocked = false;

    private void Reset()
    {
        // Make sure the collider on this lock is a trigger
        var col = GetComponent<Collider2D>();
        if (col) col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (unlocked) return;

        // Is this the player?
        var sheep = other.GetComponent<SheepPlayerController>()
                   ?? other.GetComponentInParent<SheepPlayerController>();
        if (!sheep) return;

        sheepController = sheep;
        sheepRb = sheep.GetComponent<Rigidbody2D>();

        StartMazeMiniGame();
    }

    private void StartMazeMiniGame()
    {
        // Stop & freeze player
        if (sheepController)
            sheepController.enabled = false;

        if (sheepRb)
        {
            sheepRb.velocity = Vector2.zero;
            sheepRb.angularVelocity = 0f;
            prevConstraints = sheepRb.constraints;
            sheepRb.constraints = RigidbodyConstraints2D.FreezeAll;
        }

        // Save current position and teleport into the maze
        if (sheepController)
        {
            savedPlayerPos = sheepController.transform.position;
            if (mazePlayerSpawn)
                sheepController.transform.position = mazePlayerSpawn.position;
        }

        // Show maze & enable key control
        if (mazeRoot) mazeRoot.SetActive(true);

        if (mazeKeyController)
        {
            mazeKeyController.ResetToStart();
            mazeKeyController.SetActive(true);
        }
    }

    // Called by MazeKeyController when the key reaches the MazeGoal
    public void FinishUnlock()
    {
        if (unlocked) return;
        unlocked = true;

        // 1) Stop maze input & visuals
        if (mazeKeyController) mazeKeyController.SetActive(false);
        if (mazeRoot)          mazeRoot.SetActive(false);

        // 2) Teleport player back (prefer explicit return spawn if provided)
        if (sheepController)
        {
            var targetPos = doorReturnSpawn ? doorReturnSpawn.position : savedPlayerPos;
            sheepController.transform.position = targetPos;
        }

        // 3) Unfreeze & re-enable control (and unhide if your controller uses hiding)
        if (sheepRb)
        {
            sheepRb.constraints = prevConstraints;
            sheepRb.velocity = Vector2.zero;
            sheepRb.angularVelocity = 0f;
        }

        if (sheepController)
        {
            // If your SheepPlayerController has a Hide mechanic, ensure we’re visible/controllable.
            // (This is a no-op if SetHidden doesn't exist in your script.)
            try { sheepController.SetHidden(false); } catch { /* ignore if not implemented */ }

            sheepController.enabled = true;
        }

        // 4) Swap door visuals to opened
        if (closedDoor)       closedDoor.SetActive(false);                  // hide solid closed door
        if (openDoorRenderer) openDoorRenderer.gameObject.SetActive(true);  // show open door

        // 5) Disable the lock so it can't be triggered again
        gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        // Failsafe: if something disables the lock mid-maze, restore control.
        if (!unlocked && sheepController)
        {
            if (mazeKeyController) mazeKeyController.SetActive(false);
            if (mazeRoot)          mazeRoot.SetActive(false);

            if (sheepRb) sheepRb.constraints = prevConstraints;
            try { sheepController.SetHidden(false); } catch { }
            sheepController.enabled = true;
        }
    }
}
