using UnityEngine;

public class SheepPlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpForce = 12f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.08f;
    public LayerMask groundLayer;

    [Header("Anim")]
    public float runThreshold = 2.0f;

    // SHADOW -------------------------
    [Header("Shadow")]
    public Transform shadow;                // dragga in din Shadow här
    public float shadowScaleMin = 0.8f;     // hur liten skuggan blir i luften
    public float shadowScaleMax = 1.0f;     // hur stor på mark
    float shadowGroundY;                    // låst Y för skuggan
    float shadowXOffset;                    // behåll start-offset i X
    SpriteRenderer shadowSR;                // valfritt: tona skuggan
    // ---------------------------------

    Rigidbody2D rb;
    SpriteRenderer sr;
    Animator anim;
    bool facingRight = true;

    [Header("Jumps")]
    public int maxJumps = 2;
    int jumpsLeft;

    public bool IsHidden { get; private set; }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponentInChildren<SpriteRenderer>();
        anim = GetComponentInChildren<Animator>();
        jumpsLeft = maxJumps;
        if (anim) anim.applyRootMotion = false;

        // SHADOW: spara startdata
        if (shadow)
        {
            shadowGroundY = shadow.position.y;               // lås denna
            shadowXOffset = shadow.position.x - transform.position.x;
            shadowSR = shadow.GetComponent<SpriteRenderer>();
        }

                // 🔹 Läs vilken dörr man kom ifrån
        string lastExit = PlayerPrefs.GetString("LastExitID", "");

        if (!string.IsNullOrEmpty(lastExit))
        {
            // Leta upp spawnpunkten i scenen som matchar ID:t
            LevelSpawnPoint[] spawns = FindObjectsOfType<LevelSpawnPoint>();
            foreach (var spawn in spawns)
            {
                if (spawn.spawnID == lastExit)
                {
                    transform.position = spawn.transform.position;
                    break;
                }
            }
        }
    }

    void Update()
    {
        if (IsHidden) { rb.velocity = Vector2.zero; SetAnimIdle(); return; }

        bool grounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        if (grounded) jumpsLeft = maxJumps;

        float x = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(x * moveSpeed, rb.velocity.y);

    if (Input.GetButtonDown("Jump") && jumpsLeft > 0)
    {
        rb.velocity = new Vector2(rb.velocity.x, 0f);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        jumpsLeft--;

        // ✅ Only play sound when an actual jump happens
        ChickenJump cj = GetComponent<ChickenJump>();
        if (cj != null)
        {
            cj.PlayJumpSound();
        }
    }


        if (x > 0 && !facingRight) Flip();
        else if (x < 0 && facingRight) Flip();

        float speedAbs = Mathf.Abs(rb.velocity.x);
        if (anim)
        {
            anim.SetFloat("Speed", speedAbs);
            int state = 0;
            if (speedAbs > 0.1f) state = 1;
            if (speedAbs >= runThreshold) state = 2;
            anim.SetInteger("State", state);

            bool inAir = !grounded && Mathf.Abs(rb.velocity.y) > 0.01f;
            anim.speed = inAir ? 0f : 1f;
        }
    }

    // SHADOW: lås skuggan efter fysik/animation
    void LateUpdate()
    {
        if (!shadow) return;

        // håll kvar på mark-Y och följ spelaren i X
        Vector3 p = shadow.position;
        p.x = transform.position.x + shadowXOffset;
        p.y = shadowGroundY;
        shadow.position = p;
        // p = 0;

        // valfritt: skala/tona skuggan beroende på höjd
        //float height = Mathf.Max(0f, transform.position.y - shadowGroundY);
        //float t = Mathf.InverseLerp(0f, 1.5f, height); // 1.5 = “max hopp-höjd” att mappa mot
        //float scale = Mathf.Lerp(shadowScaleMax, shadowScaleMin, t);
        //shadow.localScale = new Vector3(scale, scale, 1f);

        //if (shadowSR)
        //{
            //Color c = shadowSR.color;
            //c.a = Mathf.Lerp(1f, 0.6f, t); // lite svagare i luften
            //shadowSR.color = c;
        //}
    }
    // ---------------------------------

    void SetAnimIdle()
    {
        if (!anim) return;
        anim.SetFloat("Speed", 0f);
        anim.SetInteger("State", 0);
    }

    public void SetHidden(bool hidden)
    {
        IsHidden = hidden;
        if (sr) sr.enabled = !hidden;
        rb.velocity = Vector2.zero;
        SetAnimIdle();
    }

    void Flip()
    {
        facingRight = !facingRight;
        var s = transform.localScale; s.x *= -1f; transform.localScale = s;

        // spegla skuggan i X också om du vill
        if (shadow)
        {
            var ss = shadow.localScale;
            ss.x = Mathf.Abs(ss.x) * (facingRight ? 1f : -1f);
            shadow.localScale = ss;
        }
    }

    void OnDrawGizmosSelected()
    {
        if (!groundCheck) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
