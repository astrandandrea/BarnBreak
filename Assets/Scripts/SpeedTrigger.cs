using UnityEngine;

public class SpeedTrigger : MonoBehaviour
{
    [Header("Speed Settings")]
    public float newMoveSpeed = 14f;
    public float newChaseSpeed = 18f;
    public bool permanent = true; // om den ska vara kvar för resten av leveln

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Kolla om det är bonden
        FarmerGuard guard = other.GetComponent<FarmerGuard>();
        if (guard != null)
        {
            guard.moveSpeed = newMoveSpeed;
            guard.chaseSpeed = newChaseSpeed;

            Debug.Log($"🚜 Farmer speed boosted to {newMoveSpeed}/{newChaseSpeed}!");

            if (permanent)
            {
                // Förhindra att det triggas igen
                Destroy(gameObject);
            }
        }
    }
}
