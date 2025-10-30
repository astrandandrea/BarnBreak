using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider2D))]
public class DoorUnlock : MonoBehaviour
{
    [Header("Door visuals")]
    [Tooltip("Closed door GameObject (solid or visual). Will be hidden when unlocked.")]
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
    [Tooltip("Where to place the player when leaving the maze (optional). If null, returns to saved start position.")]
    public Transform doorReturnSpawn;             // empty near the open door (Transform only)

    // -------- Soft gate settings (no extra scripts needed) --------
    public enum Approach { LeftToRight, RightToLeft }

    [Header("Soft Gate (built-in)")]
    [Tooltip("Enable if you want the lock trigger itself to prevent crossing the threshold while the door is locked.")]
    public bool useSoftGate = true;

    [Tooltip("Direction the player approaches this door from.")]
    public Approach approachDirection = Approach.LeftToRight;

    [Tooltip("Small clearance so the player can stand right in front of the threshold (world units).")]
    public float gateMargin = 0.06f;

    // ---- State / references ----
    public bool IsUnlocked { get; private set; } = false;

    private SheepPlayerController sheepController;
    private Rigidbody2D sheepRb;
    private RigidbodyConstraints2D prevConstraints;
    private Vector3 savedPlayerPos;
    private bool unlocked = false;
    private float gateX; // x-position of the lock/threshold

    private void Reset()
    {
        // Ensure the lock's collider is a trigger so you can stand in front of it.
        var col = GetComponent<Collider2D>();
        if (col) col.isTrigger = true;
    }

    private void Awake()
    {
        gateX = transform.position.x; // use the lock's X as the threshold line
    }

    // ---------- TRIGGER: start maze ----------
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

    // ---------- SOFT GATE: keep player on the outside while locked ----------
    private void OnTriggerStay2D(Collider2D other)
    {
        if (!useSoftGate || IsUnlocked) return;

        var player = other.GetComponent<SheepPlayerController>()
                   ?? other.GetComponentInParent<SheepPlayerController>();
        if (player == null) return;

        // Clamp the player's X without using a solid collider.
        var t = other.transform;
        var p = t.position;
        var rb = other.attachedRigidbody;

        if (approachDirection == Approach.LeftToRight)
        {
            // player coming from the left → keep at x <= gateX - margin
            float limit = gateX - gateMargin;
            if (p.x > limit)
            {
                p.x = limit;
                t.position = p;
                if (rb) rb.velocity = new Vector2(Mathf.Min(0f, rb.velocity.x), rb.velocity.y);
            }
        }
        else
        {
            // player coming from the right → keep at x >= gateX + margin
            float limit = gateX + gateMargin;
            if (p.x < limit)
            {
                p.x = limit;
                t.position = p;
                if (rb) rb.velocity = new Vector2(Mathf.Max(0f, rb.velocity.x), rb.velocity.y);
            }
        }
    }

    private void StartMazeMiniGame()
    {
        // Stop & freeze player
        if (sheepController) sheepController.enabled = false;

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
        IsUnlocked = true;   // <- lets soft gate stop interfering

        // Stop maze
        if (mazeKeyController) mazeKeyController.SetActive(false);
        if (mazeRoot)          mazeRoot.SetActive(false);

        // Teleport player back
        if (sheepController)
        {
            var targetPos = doorReturnSpawn ? doorReturnSpawn.position : savedPlayerPos;
            sheepController.transform.position = targetPos;
        }

        // Restore control safely next frame (avoids same-frame trigger fights)
        StartCoroutine(RestorePlayerControlNextFrame());

        // Swap door visuals
        if (closedDoor)       closedDoor.SetActive(false);
        if (openDoorRenderer) openDoorRenderer.gameObject.SetActive(true);

        // 🔧 Delay disable so coroutine can finish restoring control
        StartCoroutine(DisableAfterDelay());
    }

    private IEnumerator DisableAfterDelay()
    {
        yield return new WaitForSeconds(0.1f);
        gameObject.SetActive(false);
    }

    private IEnumerator RestorePlayerControlNextFrame()
    {
        yield return null; // wait one frame so teleports/other triggers settle

        if (sheepRb)
        {
            sheepRb.constraints = prevConstraints;
            sheepRb.velocity = Vector2.zero;
            sheepRb.angularVelocity = 0f;
            sheepRb.simulated = true;

            // ✅ ensure unfreeze if constraints got lost
            sheepRb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }

        if (sheepController)
        {
            try { sheepController.SetHidden(false); } catch { /* ok if method not present */ }
            sheepController.enabled = true;
        }

        // small depenetration in case we spawned inside anything
        BumpOutOfOverlaps();
        SnapSlightlyAboveGround();
    }

    // Push out if overlapping a solid collider
    private void BumpOutOfOverlaps()
    {
        if (!sheepController) return;
        var myCol = sheepController.GetComponent<Collider2D>();
        if (!myCol) return;

        var hits = Physics2D.OverlapCircleAll((Vector2)sheepController.transform.position, 0.4f, ~0);
        foreach (var h in hits)
        {
            if (h == myCol || h.isTrigger) continue;

            ColliderDistance2D d = myCol.Distance(h);
            if (d.isOverlapped)
                sheepController.transform.position += (Vector3)d.normal * (d.distance + 0.01f);
        }
        if (sheepRb) sheepRb.velocity = Vector2.zero;
    }

    // Lift a tiny bit so feet aren't stuck in ground tiles
    private void SnapSlightlyAboveGround()
    {
        if (!sheepController) return;

        Vector2 origin = sheepController.transform.position;
        RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.down, 0.5f, ~0);
        if (hit.collider && !hit.collider.isTrigger)
        {
            sheepController.transform.position = new Vector3(
                sheepController.transform.position.x,
                hit.point.y + 0.05f,
                sheepController.transform.position.z
            );
        }
    }

    private void OnDisable()
    {
        // Failsafe: restore control if lock gets disabled mid-maze
        if (!unlocked && sheepController)
        {
            if (mazeKeyController) mazeKeyController.SetActive(false);
            if (mazeRoot)          mazeRoot.SetActive(false);

            if (sheepRb)
            {
                sheepRb.constraints = prevConstraints;
                sheepRb.simulated = true;
            }
            try { sheepController.SetHidden(false); } catch { }
            sheepController.enabled = true;
        }
    }
}