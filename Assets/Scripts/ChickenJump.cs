using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChickenJump : MonoBehaviour
{
    public float jumpForce = 5f;
    private Rigidbody2D rb;
    private AudioSource jumpSound;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        jumpSound = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Jump();
        }
    }

    void Jump()
    {
        // Apply upward force
        rb.velocity = new Vector2(rb.velocity.x, jumpForce);

        // Play jump sound
        if (jumpSound != null)
        {
            jumpSound.Play();
        }
    }
}
