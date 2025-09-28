using UnityEngine;
using UnityEngine.SceneManagement;

public class FarmerGuard : MonoBehaviour
{
    [Header("Refs")]
    public Transform player;                 // Spelarens transform
    public SheepPlayerController sheep;      // För IsHidden
    public Transform visionVisual;           // Barn-objektet som visar synfältet (sätt i Inspector)

    [Header("Patrol")]
    public Transform wpA;
    public Transform wpB;
    public float moveSpeed = 2.0f;
    public float waitAtEnds = 0.4f;

    [Header("Vision")]
    public float viewDistance = 6f;          // Avstånd framför
    public float viewHeight = 2.2f;          // Höjd på synfält
    public float nearRadius = 1.2f;          // Fail-safe radie: för nära = upptäckt
    public LayerMask obstacleMask;           // Ground/Environment etc
    public float visionYOffset = 0f;         // Justera upp/ner i Inspector

    [Header("Effects")]
    public Color calmColor = new Color(0f, 1f, 0f, 0.18f);
    public Color spottedColor = new Color(1f, 0f, 0f, 0.28f);

    Rigidbody2D rb;
    Transform currentTarget;
    float waitTimer = 0f;

    // Håller reda på vilket håll bonden "tittar". Starta åt höger.
    Vector2 facing = Vector2.right;

    // SpriteRenderer på samma objekt som denna komponent (för flipX)
    SpriteRenderer body;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb) rb.bodyType = RigidbodyType2D.Kinematic; // vi flyttar med Transform

        // VIKTIGT: tilldela fältet, inte skapa en lokal variabel
        currentTarget = wpB;

        // Hämta sprite-renderern för att kunna flippa visuellt
        body = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        Patrol();

        bool detected = DetectPlayer();
        if (detected)
        {
            RestartLevel();
            return;
        }

        UpdateVisionVisual(detected);
    }

    void Patrol()
    {
        if (wpA == null || wpB == null) return;

        Vector3 to = currentTarget.position - transform.position;

        // Är vi framme vid wp?
        if (to.magnitude < 0.05f)
        {
            waitTimer += Time.deltaTime;
            if (waitTimer >= waitAtEnds)
            {
                currentTarget = (currentTarget == wpA) ? wpB : wpA;
                waitTimer = 0f;
            }
            return;
        }

        // Gå mot målet
        Vector3 dir = to.normalized;
        transform.position += dir * moveSpeed * Time.deltaTime;

        // Uppdatera facing vid rörelse längs X
        if (Mathf.Abs(dir.x) > 0.0001f)
            facing = new Vector2(Mathf.Sign(dir.x), 0f);

        // Flippa spriten så att bonden "vänder sig"
        if (body != null)
            body.flipX = (facing.x < 0f);
    }

    bool DetectPlayer()
    {
        if (!player || sheep == null) return false;
        if (sheep.IsHidden) return false;

        // A) Fail-safe: för nära
        float dist = Vector2.Distance(player.position, transform.position);
        if (dist <= nearRadius) return true;

        // B) Synfält framför bonden (använd bondens facing, inte world right)
        Vector2 fwd = (facing.sqrMagnitude > 0f) ? facing.normalized : Vector2.right;
        Vector2 center = (Vector2)transform.position + fwd * (viewDistance * 0.5f);
        Vector2 half = new Vector2(viewDistance * 0.5f, viewHeight * 0.5f);

        bool inRect =
            Mathf.Abs(player.position.y - center.y) <= half.y &&
            Mathf.Abs(player.position.x - center.x) <= half.x;

        if (!inRect) return false;

        // C) Line of sight
        RaycastHit2D hit = Physics2D.Linecast(transform.position, player.position, obstacleMask);
        if (hit.collider != null) return false;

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

        // Placera rutan framför bonden (halva längden bort), och justera höjd
        float dirSign = Mathf.Sign((facing.x == 0f) ? 1f : facing.x);
        visionVisual.localPosition = new Vector3(dirSign * (viewDistance * 0.5f), visionYOffset, 0f);

        // Skala så att den matchar viewDistance x viewHeight
        Vector3 targetScale = new Vector3(viewDistance * dirSign, viewHeight, 1f);
        visionVisual.localScale = targetScale;

        // Färg vid upptäckt/ej upptäckt
        var sr = visionVisual.GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = spotted ? spottedColor : calmColor;
    }

    void OnDrawGizmosSelected()
    {
        // Rita gizmos baserat på facing
        Vector2 fwd = (facing.sqrMagnitude > 0f) ? facing.normalized : Vector2.right;
        Vector2 center = (Vector2)transform.position + fwd * (viewDistance * 0.5f);
        Vector2 half = new Vector2(viewDistance * 0.5f, viewHeight * 0.5f);

        Gizmos.color = Color.red * 0.6f;
        Gizmos.DrawWireCube(center, half * 2f);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, nearRadius);
    }
}
