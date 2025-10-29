using UnityEngine;
using UnityEngine.SceneManagement;

public class FarmerGuard : MonoBehaviour
{
    [Header("Refs")]
    public Transform player;                 // Kycklingens transform
    public SheepPlayerController sheep;      // För att läsa IsHidden
    public Transform visionVisual;           // Röda synrutan

    [Header("Patrol")]
    public Transform wpA;
    public Transform wpB;
    public float moveSpeed = 2.0f;
    public float waitAtEnds = 0.4f;

    [Header("Chase Settings")]
    public float chaseSpeed = 3.5f;

    [Header("Vision")]
    public float viewDistance = 6f;          // Avstånd för röda rutan
    public float viewHeight = 2.2f;
    public float nearRadius = 1.2f;          // Direkt “touch” upptäckt
    public LayerMask obstacleMask;
    public float visionYOffset = 0f;

    [Header("Effects")]
    public Color calmColor = new Color(0f, 1f, 0f, 0.18f);
    public Color spottedColor = new Color(1f, 0f, 0f, 0.28f);

    Rigidbody2D rb;
    Transform currentTarget;
    float waitTimer = 0f;

    bool isChasing = false;
    bool isAwareOfPlayer = false;
    Transform chaseTarget;

    Vector2 facing = Vector2.right;
    SpriteRenderer body;

    float startY; // Lås Y-position

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb) rb.bodyType = RigidbodyType2D.Kinematic;
        currentTarget = wpB;
        body = GetComponent<SpriteRenderer>();

        startY = transform.position.y; // Spara start-Y
    }

    void Update()
    {
        bool canSeePlayer = DetectPlayer(); // används bara för “dödssyn”

        // --- Om kycklingen inte är gömd ---
        if (!sheep.IsHidden)
        {
            isAwareOfPlayer = true;
            chaseTarget = player;
            isChasing = true;
        }
        else
        {
            // Kycklingen gömmer sig → bonden tappar bort henne
            isAwareOfPlayer = false;
            isChasing = false;
            currentTarget = (facing.x < 0f) ? wpA : wpB;
        }

        // --- Döda kycklingen endast när den är inom synfält ---
        if (canSeePlayer && !sheep.IsHidden)
        {
            RestartLevel();
            return;
        }

        UpdateVisionVisual(canSeePlayer);
    }

    void FixedUpdate()
    {
        // Flytta bonden (körs i fysik-takt)
        if (isChasing && isAwareOfPlayer)
            ChasePlayer();
        else
            Patrol();
    }

    void Patrol()
    {
        if (wpA == null || wpB == null) return;

        Vector3 to = currentTarget.position - transform.position;

        // Är vi framme vid waypoint?
        if (to.magnitude < 0.05f)
        {
            waitTimer += Time.fixedDeltaTime;
            if (waitTimer >= waitAtEnds)
            {
                currentTarget = (currentTarget == wpA) ? wpB : wpA;
                waitTimer = 0f;
            }
            return;
        }

        Vector3 dir = to.normalized;
        rb.MovePosition(rb.position + (Vector2)dir * moveSpeed * Time.fixedDeltaTime);

        // Uppdatera facing
        if (Mathf.Abs(dir.x) > 0.0001f)
            facing = new Vector2(Mathf.Sign(dir.x), 0f);

        if (body != null)
            body.flipX = (facing.x < 0f);

        // ✅ Lås Y så han inte sjunker
        Vector3 p = transform.position;
        p.y = startY;
        transform.position = p;
    }

    void ChasePlayer()
    {
        if (chaseTarget == null) return;

        Vector3 dir = (chaseTarget.position - transform.position).normalized;
        rb.MovePosition(rb.position + (Vector2)dir * chaseSpeed * Time.fixedDeltaTime);

        if (Mathf.Abs(dir.x) > 0.001f)
            facing = new Vector2(Mathf.Sign(dir.x), 0f);

        if (body != null)
            body.flipX = (facing.x < 0f);

        // ✅ Lås Y så han inte sjunker
        Vector3 p = transform.position;
        p.y = startY;
        transform.position = p;
    }

    bool DetectPlayer()
    {
        if (!player || sheep == null) return false;
        if (sheep.IsHidden) return false;

        // A) För nära = upptäckt direkt
        float dist = Vector2.Distance(player.position, transform.position);
        if (dist <= nearRadius) return true;

        // B) Kontrollera om inom röda rutan (framför bonden)
        float dirSign = Mathf.Sign(facing.x == 0 ? 1f : facing.x);
        Vector2 center = (Vector2)transform.position + new Vector2(dirSign * (viewDistance * 0.5f), visionYOffset);
        Vector2 half = new Vector2(viewDistance * 0.5f, viewHeight * 0.5f);

        bool inRect =
            Mathf.Abs(player.position.y - center.y) <= half.y &&
            Mathf.Abs(player.position.x - center.x) <= half.x;

        if (!inRect) return false;

        // C) Line of sight – inget hinder mellan
        RaycastHit2D hit = Physics2D.Linecast(transform.position, player.position, obstacleMask);
        if (hit.collider != null)
            return false;

        return true;
    }

    void RestartLevel()
    {
        Scene scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.name);
    }

    void UpdateVisionVisual(bool spotted)
    {
        if (!visionVisual) return;

        float dirSign = Mathf.Sign((facing.x == 0f) ? 1f : facing.x);

        // Placera rutan på rätt sida om bonden
        Vector3 pos = new Vector3(dirSign * (viewDistance * 0.5f), visionYOffset, 0f);
        visionVisual.localPosition = pos;

        // Håll skalan alltid positiv (pivot ska ej flytta rutan)
        visionVisual.localScale = new Vector3(viewDistance, viewHeight, 1f);

        // Rotera rutan istället för att flippa den
        visionVisual.localRotation = Quaternion.Euler(0f, dirSign < 0 ? 180f : 0f, 0f);

        var sr = visionVisual.GetComponent<SpriteRenderer>();
        if (sr != null)
            sr.color = spotted ? spottedColor : calmColor;
    }

    void OnDrawGizmosSelected()
    {
        float dirSign = Mathf.Sign(facing.x == 0 ? 1f : facing.x);
        Vector2 center = (Vector2)transform.position + new Vector2(dirSign * (viewDistance * 0.5f), visionYOffset);
        Vector2 half = new Vector2(viewDistance * 0.5f, viewHeight * 0.5f);

        Gizmos.color = Color.red * 0.6f;
        Gizmos.DrawWireCube(center, half * 2f);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, nearRadius);
    }
}
