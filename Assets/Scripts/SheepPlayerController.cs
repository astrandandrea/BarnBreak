using UnityEngine;

public class SheepPlayerController : MonoBehaviour
{
    Rigidbody2D rb;
    public float moveSpeed = 6f;
    public float jumpForce = 8f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.1f;
    public LayerMask groundLayer;

    bool facingRight = true;

    void Start()
    {
        // Hämta Rigidbody2D-komponenten
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // Rörelse vänster/höger (piltangenter eller A/D)
        float x = Input.GetAxisRaw("Horizontal");
        rb.velocity = new Vector2(x * moveSpeed, rb.velocity.y);

        // Hoppa (pil upp eller Space) om vi står på marken
        bool grounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        if ((Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.Space)) && grounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        }

        // Vänd sprite
        if (x > 0 && !facingRight) Flip();
        else if (x < 0 && facingRight) Flip();
    }

    void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    // Så du kan se mark-check i Scene view
    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}
