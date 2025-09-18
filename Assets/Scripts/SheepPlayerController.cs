using UnityEngine;

public class SheepPlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpForce = 12f;

    [Header("Ground Check")]
    public Transform groundCheck;            // liten punkt under fötterna (child till Sheep)
    public float groundCheckRadius = 0.08f;
    public LayerMask groundLayer;            // BARA mark-lagret

    [Header("Jumps")]
    public int maxJumps = 2;                 // 2 = dubbelhopp
    int jumpsLeft;

    // --- Components ---
    Rigidbody2D rb;
    bool facingRight = true;

    // --- Visual/Animation (kycklingprefab som child) ---
    Animator anim;           // sitter på kycklingens child-objekt
    Transform visual;        // kycklingens transform (för flip/enable)

    // --- Hide state, används av HideSpot ---
    public bool IsHidden { get; private set; }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // Hämta kycklingens Animator från child (prefabben du lagt i Sheep)
        anim = GetComponentInChildren<Animator>();
        if (anim) visual = anim.transform;

        // Om spriten råkar titta åt vänster som default, kan du starta så här:
        // facingRight = false;  // avkommentera om du behöver börja "inte höger"

        jumpsLeft = maxJumps;
    }

    void Update()
    {
        // Lås allt när gömd (ingen rörelse)
        if (IsHidden)
        {
            rb.velocity = Vector2.zero;
            if (anim) { anim.SetFloat("Speed", 0f); anim.SetInteger("State", 0); }
            return;
        }

        // 1) Markkoll
        bool grounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        if (grounded) jumpsLeft = maxJumps;

        // 2) Sidled
        float x = Input.GetAxisRaw("Horizontal");      // -1, 0, 1
        rb.velocity = new Vector2(x * moveSpeed, rb.velocity.y);

        // 3) Hopp
        if (Input.GetButtonDown("Jump") && jumpsLeft > 0)
        {
            rb.velocity = new Vector2(rb.velocity.x, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            jumpsLeft--;
        }

        // 4) Vänd endast visuella barnet
        if (x > 0 && !facingRight) Flip();
        else if (x < 0 && facingRight) Flip();

        // 5) Animation-parametrar (matcha med din controller)
        if (anim)
        {
            // Speed styr Idle/Walk/Run
            anim.SetFloat("Speed", Mathf.Abs(rb.velocity.x));

            // Enkelt state-schema: 0=Idle, 1=Gå/Löp, 2=I luften
            int state = 0;
            if (!grounded) state = 2;
            else if (Mathf.Abs(rb.velocity.x) > 0.1f) state = 1;
            anim.SetInteger("State", state);

            // Om din controller råkar lyssna på dessa, nollställ dem:
            // anim.SetBool("Attack", false);
            // anim.SetBool("Action", false);
        }
    }

    public void SetHidden(bool hidden)
    {
        IsHidden = hidden;

        // Viktigt: stäng AV/PÅ hela kyckling-barnet (den har flera sprites via Sorting Group)
        if (visual) visual.gameObject.SetActive(!hidden);

        rb.velocity = Vector2.zero;
    }

    void Flip()
    {
        facingRight = !facingRight;

        if (visual)
        {
            var s = visual.localScale;
            s.x = Mathf.Abs(s.x) * (facingRight ? 1f : -1f);
            visual.localScale = s;
        }
        else
        {
            // Fallback om inget visual hittas
            var s = transform.localScale;
            s.x = Mathf.Abs(s.x) * (facingRight ? 1f : -1f);
            transform.localScale = s;
        }
    }

    void OnDrawGizmosSelected()
    {
        if (!groundCheck) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
