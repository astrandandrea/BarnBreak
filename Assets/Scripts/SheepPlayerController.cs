using UnityEngine;

public class SheepPlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float jumpForce = 12f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.08f;
    public LayerMask groundLayer;   // ENDAST mark

    Rigidbody2D rb;
    SpriteRenderer sr;
    bool facingRight = true;

    [Header("Jumps")]
    public int maxJumps = 2;        // 2 = dubbelhopp
    int jumpsLeft;

    public bool IsHidden { get; private set; }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        jumpsLeft = maxJumps;
    }

    void Update()
    {
        if (IsHidden) { rb.velocity = Vector2.zero; return; }

        // markkoll
        bool grounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        if (grounded) jumpsLeft = maxJumps;   // fyll på hopp när du är på marken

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
    }

    public void SetHidden(bool hidden)
    {
        IsHidden = hidden;
        if (sr) sr.enabled = !hidden;
        rb.velocity = Vector2.zero;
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
