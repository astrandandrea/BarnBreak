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
    public float runThreshold = 2.0f;          // när vi vill byta till Run (om du använder Run-klippet)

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
    }

    void Update()
    {
        if (IsHidden) { rb.velocity = Vector2.zero; SetAnimIdle(); return; }

        // mark
        bool grounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        if (grounded) jumpsLeft = maxJumps;

        // sidled
        float x = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(x * moveSpeed, rb.velocity.y);

        // hopp
        if (Input.GetButtonDown("Jump") && jumpsLeft > 0)
        {
            rb.velocity = new Vector2(rb.velocity.x, 0f);
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            jumpsLeft--;
        }

        // vänd sprite
        if (x > 0 && !facingRight) Flip();
        else if (x < 0 && facingRight) Flip();

        // --- ANIM PARAMS ---
        float speedAbs = Mathf.Abs(rb.velocity.x);
        if (anim)
        {
            anim.SetFloat("Speed", speedAbs); // driver Ready/Walk

            int state = 0;
            if (speedAbs > 0.1f) state = 1;
            if (speedAbs >= runThreshold) state = 2;
            anim.SetInteger("State", state);

            // 🔥 NYTT: Pausa animationen när vi hoppar
            bool inAir = !grounded && Mathf.Abs(rb.velocity.y) > 0.01f;
            anim.speed = inAir ? 0f : 1f;
        }
    }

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
    }

    void OnDrawGizmosSelected()
    {
        if (!groundCheck) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
