using UnityEngine;

public class KillZone : MonoBehaviour
{
    public Transform respawnPoint; // sätts i Inspector

    private void OnTriggerEnter2D(Collider2D other)
    {
        var player = other.GetComponent<SheepPlayerController>();
        if (player != null)
        {
            // flytta spelaren tillbaka till respawn
            player.transform.position = respawnPoint.position;

            // nollställ hastigheten så den inte "flyger iväg"
            var rb = player.GetComponent<Rigidbody2D>();
            if (rb != null)
                rb.velocity = Vector2.zero;
        }
    }
}
