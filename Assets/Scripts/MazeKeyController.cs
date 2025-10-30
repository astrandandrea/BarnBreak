using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MazeKeyController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public DoorUnlock doorUnlock;   // <-- NEW: assign in Inspector

    private Rigidbody2D rb;
    private Vector2 input;
    private bool isActive = false;
    private Vector3 startPos;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        startPos = transform.position;
    }

    void Update()
    {
        if (!isActive)
        {
            rb.velocity = Vector2.zero;
            return;
        }

        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        input = new Vector2(x, y).normalized;
    }

    void FixedUpdate()
    {
        if (!isActive) return;
        rb.velocity = input * moveSpeed;
    }

    public void SetActive(bool value)
    {
        isActive = value;
        if (!isActive)
        {
            rb.velocity = Vector2.zero;
        }
    }

    public void ResetToStart()
    {
        transform.position = startPos;
        rb.velocity = Vector2.zero;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActive) return;

        if (other.CompareTag("MazeGoal"))
        {
            // tell the main game we’re done
            if (doorUnlock != null)
            {
                doorUnlock.FinishUnlock();
            }
        }
    }
}
