using UnityEngine;
using UnityEngine.SceneManagement;

public class FarmerGuard : MonoBehaviour
{
    [Header("Refs")]
    public Transform player;                    // spelaren (transform)
    public SheepPlayerController sheep;         // för IsHidden
    public SpriteRenderer visionVisual;         // barnet vi färgar/skalor för "synfält"

    [Header("Patrol")]
    public Transform[] waypoints;               // [0] och [1]
    public float moveSpeed = 2.0f;
    public float waitAtEnds = 0.4f;

    [Header("Vision (rect in front)")]
    public float viewDistance = 6f;             // hur långt framför
    public float viewHeight   = 2.2f;           // hur högt "fält"
    public float nearRadius   = 1.2f;           // failsafe: för nära = upptäckt
    public LayerMask obstacleMask;              // Ground/Environment etc

    [Header("Effects")]
    public Color calmColor   = new Color(0f, 1f, 0f, 0.18f);
    public Color spottedColor= new Color(1f, 0f, 0f, 0.28f);

    Rigidbody2D rb;
    int targetIndex = 0;
    float waitTimer = 0f;
    Vector3 dir = Vector3.right;               // nuvarande gångriktning

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (rb) rb.isKinematic = true;         // vi flyttar med Transform
    }

    void Update()
    {
        // 1) Patrull
        Patrol();

        // 2) Detektering
        bool detected = DetectPlayer();

        // 3) Reagera
        if (detected)
        {
            RestartLevel();
        }

        // 4) Uppdatera synfältsvisual
        UpdateVisionVisual(detected);
    }

    void Patrol()
    {
        if (waypoints == null || waypoints.Length < 2) return;

        Transform target = waypoints[targetIndex];
        Vector3 to = target.position - transform.position;
        Vector2 step = Vector2.zero;

        if (to.magnitude < 0.05f)
        {
            // växla mål efter liten väntan
            waitTimer += Time.deltaTime;
            if (waitTimer >= waitAtEnds)
            {
                targetIndex = 1 - targetIndex; // 0 <-> 1
                waitTimer = 0f;
            }
            return;
        }

        dir = to.normalized;
        // flytta (ingen fysik-knuff, vi går kinematiskt)
        transform.position += (Vector3)(dir * moveSpeed * Time.deltaTime);

        // vänd sprite (antar höger = positiv X)
        if (dir.x != 0f)
        {
            float sx = Mathf.Sign(dir.x);
            var s = transform.localScale;
            s.x = Mathf.Abs(s.x) * sx;
            transform.localScale = s;
        }
    }

    bool DetectPlayer()
    {
        if (!player || sheep == null) return false;
        if (sheep.IsHidden) return false; // gömd = osynlig för bonden

        // A) Fail-safe: för nära bonden => upptäckt direkt
        float dist = Vector2.Distance(player.position, transform.position);
        if (dist <= nearRadius) return true;

        // B) Rektangulärt "synfält" framför bonden
        // Bestäm framåt-riktning (höger om scale.x >= 0, annars vänster)
        Vector2 fwd = (transform.localScale.x >= 0f) ? Vector2.right : Vector2.left;

        // Mittpunkt för rektangeln ligger framför bonden
        Vector2 center = (Vector2)transform.position + fwd * (viewDistance * 0.5f);

        // Halv-extents
        Vector2 half = new Vector2(viewDistance * 0.5f, viewHeight * 0.5f);

        // Kolla om spelarens punkt ligger i rutan (snabb check)
        bool inRect = Mathf.Abs(player.position.y - center.y) <= half.y
                      && Mathf.Abs(player.position.x - center.x) <= half.x;
        if (!inRect) return false;

        // C) Line of sight: får vi en fri stråle utan hinder?
        RaycastHit2D hit = Physics2D.Linecast(transform.position, player.position, obstacleMask);
        if (hit.collider != null)
        {
            // något blockerar
            return false;
        }

        return true;
    }

    void RestartLevel()
    {
 
       SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        
    }

    void UpdateVisionVisual(bool spotted)
    {
        if (!visionVisual) return;

        // Skala rektangeln så den matchar synfältet
        // Antag att din sprite är 1x1 i world units → skala X till viewDistance, Y till viewHeight
        visionVisual.transform.localScale = new Vector3(viewDistance, viewHeight, 1f);

        // Positionera framför bonden
        Vector3 fwd = (transform.localScale.x >= 0f) ? Vector3.right : Vector3.left;
        visionVisual.transform.localPosition = fwd * (viewDistance * 0.5f);

        // Färg beroende på state
        visionVisual.color = spotted ? spottedColor : calmColor;

        // Spegla så “rektangeln” alltid pekar samma håll som bonden
        var vs = visionVisual.transform.localScale;
        vs.x = Mathf.Abs(vs.x) * (transform.localScale.x >= 0 ? 1 : 1); // skalan är redan speglad via localPosition
        visionVisual.transform.localScale = vs;
    }

    void OnDrawGizmosSelected()
    {
        // Editor-visual för rutan
        Vector3 pos = Application.isPlaying ? transform.position : transform.position;
        Vector2 fwd = (transform.localScale.x >= 0f) ? Vector2.right : Vector2.left;
        Vector2 center = (Vector2)pos + fwd * (viewDistance * 0.5f);
        Vector2 half = new Vector2(viewDistance * 0.5f, viewHeight * 0.5f);

        Gizmos.color = Color.red * 0.6f;
        Gizmos.DrawWireCube(center, half * 2f);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(pos, nearRadius);
    }
}
