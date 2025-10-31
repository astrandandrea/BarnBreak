using UnityEngine;

public class ChickenJump : MonoBehaviour
{
    private AudioSource jumpSound;

    void Awake()
    {
        jumpSound = GetComponent<AudioSource>();
    }

    // This method will be called from SheepPlayerController when a real jump happens
    public void PlayJumpSound()
    {
        if (jumpSound != null)
        {
            jumpSound.Play();
        }
    }
}
