using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
[DisallowMultipleComponent]
public class SheepPlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;      // toppfart i sidled
    public float jumpForce = 12f;     // hopp-impuls

    [Header("Ground Check")]
    public Transform groundCheck;     // ett barnobjekt under fötterna
    public float groundCheckRadius = 0.08f;
    public LayerMask groundLayer;     // mark (inte väggar/hus)

    [Header("Jumps")]
    public int maxJumps = 2;          // 1 = enkelhopp, 2 = dubbelhopp
    int jumpsLeft;

    // Components
    Rigidbody2D rb;
    SpriteRenderer sr;
    Animator anim;

    // State
    bool facingRight = true;
    public bool IsHidden { get; private set; }

    void Awake()
    {
        rb   = GetComponent<Rigidbody2D>();
        sr   = GetComponent<SpriteRenderer>();    // finns ofta på visual-barn; om så, dra upp den hit via Inspector eller hämta via GetComponentInChildren
        anim = GetComponentInChildren<Animator>(); // kycklingens Animator sitter på barnet → InChildren funkar bra

        jumpsLeft = maxJumps;
    }

    void Update()
    {
        // Låst när vi är gömda
        if (IsHidden)
        {
            rb.velocity = Vector2.zero;
            if (anim) anim.SetFloat("Speed", 0f);
            return;
        }

        // --- Markkoll ---
        bool grounded = false;
        if (groundCheck)
            grounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (grounded) jumpsLeft = maxJumps;

        // --- Rörelse i sidled ---
        float x = Input.GetAxisRaw("Horizontal");          // -1,0,1
        rb.velocity = new Vector2(x * moveSpeed, rb.velocity.y);

        // --- Hopp ---
        if (Input.GetButtonDown("Jump") && jumpsLeft > 0)
        {
            Jump();
        }

        // --- Vänd sprite ---
        if (x > 0 && !facingRight) Flip();
        else if (x < 0 && facingRight) Flip();

        // --- Animation (0..1 beroende på fart) ---
        if (anim)
        {
            float speed01 = Mathf.Abs(rb.velocity.x) / Mathf.Max(0.001f, moveSpeed);
            anim.SetFloat("Speed", speed01);   // styr Idle/Walk/Run i Animator
            // Har du en "Grounded"-bool i Animator kan du avkommentera nästa rad:
            // anim.SetBool("Grounded", grounded);
        }
    }

    void Jump()
    {
        // gör hopp höjd-konsistent
        rb.velocity = new Vector2(rb.velocity.x, 0f);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        jumpsLeft--;
    }

    public void SetHidden(bool hidden)
    {
        IsHidden = hidden;

        // Om din visuella kyckling är ett barnobjekt, kan du slå av/på den i stället:
        // drag in referens till "visual"-objekt om du vill styra det specifikt.
        // Här döljer vi SpriteRenderer om den sitter på samma GO:
        if (sr) sr.enabled = !hidden;

        rb.velocity = Vector2.zero;
    }

    void Flip()
    {
        facingRight = !facingRight;
        var s = transform.localScale;
        s.x *= -1f;
        transform.localScale = s;
    }

    void OnDrawGizmosSelected()
    {
        if (!groundCheck) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
